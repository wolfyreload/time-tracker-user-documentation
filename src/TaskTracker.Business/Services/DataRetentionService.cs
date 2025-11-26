using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using TaskTracker.Business;
using TaskTracker.Business.Models;
using TaskTracker.Database;

namespace TaskTracker.Business.Services;

public class DataRetentionService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private Timer? _timer;

    public DataRetentionService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        Log.Information("Data Retention Service starting");

        // Run cleanup immediately on startup
        await DoCleanupAsync();

        // Schedule cleanup every hour
        _timer = new Timer(
            async _ => await DoCleanupAsync(),
            null,
            TimeSpan.FromMinutes(60), // Initial delay of 60 minutes
            TimeSpan.FromMinutes(60)
        ); // Repeat every 60 minutes

        return;
    }

    private async Task DoCleanupAsync()
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>();

            // Use different cutoff dates for database and screenshots
            var dbCutoffDate = DateTime.Now.AddDays(-RetentionConfig.DatabaseRetentionDays);
            var screenshotCutoffDate = DateTime.Now.AddDays(
                -RetentionConfig.ScreenshotRetentionDays
            );

            // Delete old time entries
            if (RetentionConfig.DeleteTimeEntries)
            {
                DeleteOldTimeEntries(dbContext!, dbCutoffDate);
            }

            // Delete old screenshots
            if (RetentionConfig.DeleteScreenshots)
            {
                DeleteOldScreenshots(screenshotCutoffDate);
            }

            await dbContext!.SaveChangesAsync();

            Log.Information(
                "Completed cleanup. Database entries older than {DbCutoffDate}, Screenshots older than {ScreenshotCutoffDate}",
                dbCutoffDate,
                screenshotCutoffDate
            );
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error during data cleanup");
        }
    }

    private void DeleteOldTimeEntries(TrackerDBContext dbContext, DateTime cutoffDate)
    {
        var oldEntries = dbContext.TimeCapture.Where(tc => tc.StartTime < cutoffDate).ToList();

        Log.Information(
            "Deleting {Count} time entries older than {CutoffDate}",
            oldEntries.Count,
            cutoffDate
        );

        dbContext.TimeCapture.RemoveRange(oldEntries);

        // Clean up orphaned records after deleting time entries
        CleanupOrphanedRecords(dbContext, cutoffDate);
    }

    private static void CleanupOrphanedRecords(TrackerDBContext dbContext, DateTime cutoffDate)
    {
        // Clean up TaskDescriptions that are not linked to any TimeCapture entries and are older than cutoff date
        var orphanedTaskDescriptions = dbContext
            .TaskDescription.Where(td =>
                td.DateAdded < cutoffDate
                && !dbContext.TimeCapture.Any(tc => tc.DescriptionID == td.DescriptionID)
                && !dbContext.AutoCaptureTemplate.Any(act => act.DescriptionID == td.DescriptionID)
            )
            .ToList();

        if (orphanedTaskDescriptions.Any())
        {
            Log.Information(
                "Deleting {Count} orphaned task descriptions older than {CutoffDate}",
                orphanedTaskDescriptions.Count,
                cutoffDate
            );
            dbContext.TaskDescription.RemoveRange(orphanedTaskDescriptions);
        }

        // Clean up TicketNumbers that are not linked to any TimeCapture entries and are older than cutoff date
        var orphanedTicketNumbers = dbContext
            .TicketNumber.Where(tn =>
                tn.DateAdded < cutoffDate
                && !dbContext.TimeCapture.Any(tc => tc.TicketNumberID == tn.TicketNumberID)
                && !dbContext.AutoCaptureTemplate.Any(act =>
                    act.TicketNumberID == tn.TicketNumberID
                )
            )
            .ToList();

        if (orphanedTicketNumbers.Any())
        {
            Log.Information(
                "Deleting {Count} orphaned ticket numbers older than {CutoffDate}",
                orphanedTicketNumbers.Count,
                cutoffDate
            );
            dbContext.TicketNumber.RemoveRange(orphanedTicketNumbers);
        }

        // Clean up Activities that are not linked to any TimeCapture entries and are older than cutoff date
        var orphanedActivities = dbContext
            .Activity.Where(a =>
                a.DateAdded < cutoffDate
                && !dbContext.TimeCapture.Any(tc => tc.ActivityID == a.ActivityID)
                && !dbContext.AutoCaptureTemplate.Any(act => act.ActivityID == a.ActivityID)
            )
            .ToList();

        if (orphanedActivities.Any())
        {
            Log.Information(
                "Deleting {Count} orphaned activities older than {CutoffDate}",
                orphanedActivities.Count,
                cutoffDate
            );
            dbContext.Activity.RemoveRange(orphanedActivities);
        }

        // Clean up Projects that don't have any Activities and are older than cutoff date
        var orphanedProjects = dbContext
            .Project.Where(p =>
                p.DateAdded < cutoffDate && !dbContext.Activity.Any(a => a.ProjectID == p.ProjectID)
            )
            .ToList();

        if (orphanedProjects.Any())
        {
            Log.Information(
                "Deleting {Count} orphaned projects older than {CutoffDate}",
                orphanedProjects.Count,
                cutoffDate
            );
            dbContext.Project.RemoveRange(orphanedProjects);
        }

        // Clean up Clients that don't have any Projects and are older than cutoff date
        var orphanedClients = dbContext
            .Client.Where(c =>
                c.DateAdded < cutoffDate && !dbContext.Project.Any(p => p.ClientID == c.ClientID)
            )
            .ToList();

        if (orphanedClients.Any())
        {
            Log.Information(
                "Deleting {Count} orphaned clients older than {CutoffDate}",
                orphanedClients.Count,
                cutoffDate
            );
            dbContext.Client.RemoveRange(orphanedClients);
        }
    }

    private static void DeleteOldScreenshots(DateTime cutoffDate)
    {
        var screenshotPath = GlobalConfigurationSettings.UserDataPath + "/Screenshots";
        var directories = Directory.GetDirectories(screenshotPath);

        foreach (var dir in directories)
        {
            if (
                DateTime.TryParseExact(
                    Path.GetFileName(dir),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var dirDate
                )
            )
            {
                if (dirDate < cutoffDate)
                {
                    Directory.Delete(dir, true);
                    Log.Information("Deleted screenshot directory: {Dir}", dir);
                }
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _timer?.Change(Timeout.Infinite, 0);
        return Task.CompletedTask;
    }
}
