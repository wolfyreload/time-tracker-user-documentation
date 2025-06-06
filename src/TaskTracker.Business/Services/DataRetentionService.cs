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
    }

    private void DeleteOldScreenshots(DateTime cutoffDate)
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
