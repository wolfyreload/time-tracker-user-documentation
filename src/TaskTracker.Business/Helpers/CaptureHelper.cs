using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Business.Model;
using TaskTracker.Database;
using TaskTracker.Database.Model;

namespace TaskTracker.Business.Helpers;

public static class CaptureHelper
{
    public static long CaptureTime(TrackerDBContext dbContext, TimeCaptureModel captureModel)
    {
        var dbCaptureModel = dbContext.TimeCapture.FirstOrDefault(
            c => c.TimeCaptureID == captureModel.TimeCaptureID
        );
        if (dbCaptureModel == null)
        {
            removeSensitiveCaptureInformation(dbContext, captureModel);

            var dbApplication = getDBApplication(
                dbContext,
                captureModel.WindowInformation.ApplicationPath
            );
            var dbWindow = getDBWindow(dbContext, captureModel.WindowInformation.WindowTitle);
            var screenshotPath = getScreenshotPath(captureModel);
            var dbDescription = GetDBTaskDescription(dbContext, "");
            var dbTicketNumber = GetDBTicketNumber(dbContext, "");

            dbCaptureModel = new TimeCaptureDatabaseModel()
            {
                StartTime = captureModel.StartTime,
                EndTime = captureModel.EndTime,
                WindowInformationNavigation = dbWindow,
                ApplicationInformationNavigation = dbApplication,
                ScreenshotPath = screenshotPath,
                DescriptionNavigation = dbDescription,
                TicketNumberNavigation = dbTicketNumber
            };
            dbContext.TimeCapture.Add(dbCaptureModel);
        }
        else
        {
            dbCaptureModel.EndTime = captureModel.EndTime;
        }

        dbContext.SaveChanges();
        return dbCaptureModel.TimeCaptureID;
    }

    private static void removeSensitiveCaptureInformation(
        TrackerDBContext dbContext,
        TimeCaptureModel captureModel
    )
    {
        var applicationPath = captureModel.WindowInformation.ApplicationPath;
        var windowTitle = captureModel.WindowInformation.WindowTitle;
        var dbExclusionList = dbContext.Exclusion.ToArray();
        var dbExclude = dbExclusionList.FirstOrDefault(
            e =>
                applicationPath.Contains(
                    e.ApplicationNameLike,
                    StringComparison.InvariantCultureIgnoreCase
                )
                && windowTitle.Contains(
                    e.WindowNameLike,
                    StringComparison.InvariantCultureIgnoreCase
                )
        );
        if (dbExclude == null)
            return;

        if (dbExclude.IsHideScreenshot)
            captureModel.WindowInformation.Screenshot = null;
        if (dbExclude.IsHideApplicationName)
            captureModel.WindowInformation.ApplicationPath = "HIDDEN";
        if (dbExclude.IsHideWindowName)
            captureModel.WindowInformation.WindowTitle = "HIDDEN";
    }

    private static ApplicationInformationDatabaseModel getDBApplication(
        TrackerDBContext dbContext,
        string applicationPath
    )
    {
        var fileName = new FileInfo(applicationPath).Name;
        var applicationHash = HashHelper.GetStringHash(applicationPath);

        var dbApplication = dbContext.ApplicationInformation.FirstOrDefault(
            a => a.Hash == applicationHash
        );
        if (dbApplication != null)
            return dbApplication;
        dbApplication = new ApplicationInformationDatabaseModel()
        {
            Hash = applicationHash,
            ApplicationName = fileName,
            ApplicationPath = applicationPath
        };
        dbContext.ApplicationInformation.Add(dbApplication);

        return dbApplication;
    }

    private static WindowInformationDatabaseModel getDBWindow(
        TrackerDBContext dbContext,
        string windowTitle
    )
    {
        var titleHash = HashHelper.GetStringHash(windowTitle);

        var dbWindow = dbContext.WindowInformation.FirstOrDefault(a => a.Hash == titleHash);
        if (dbWindow != null)
            return dbWindow;
        dbWindow = new WindowInformationDatabaseModel()
        {
            Hash = titleHash,
            WindowName = windowTitle
        };
        dbContext.WindowInformation.Add(dbWindow);

        return dbWindow;
    }

    public static ClientDatabaseModel GetDBClient(TrackerDBContext dbContext, string clientName)
    {
        var dbClient = dbContext.Client
            .Include(p => p.ProjectNavigationList)
            .ThenInclude(p => p.ActivityNavigationList)
            .FirstOrDefault(c => c.ClientName == clientName);
        if (dbClient != null)
            return dbClient;
        dbClient = new ClientDatabaseModel() { ClientName = clientName };
        dbContext.Client.Add(dbClient);
        return dbClient;
    }

    public static ProjectDatabaseModel GetDBProject(
        TrackerDBContext dbContext,
        ClientDatabaseModel dbClient,
        string projectName
    )
    {
        var dbProject = dbClient.ProjectNavigationList.FirstOrDefault(
            p => p.ProjectName == projectName && p.ClientNavigation == dbClient
        );
        if (dbProject != null)
            return dbProject;
        dbProject = new ProjectDatabaseModel()
        {
            ProjectName = projectName,
            ClientNavigation = dbClient
        };
        dbClient.ProjectNavigationList.Add(dbProject);
        return dbProject;
    }

    public static ActivityDatabaseModel GetDBActivity(
        TrackerDBContext dbContext,
        ClientDatabaseModel dbClient,
        ProjectDatabaseModel dbProject,
        string activityName
    )
    {
        var dbActivity = dbProject.ActivityNavigationList.FirstOrDefault(
            a =>
                a.ActivityName == activityName
                && a.ProjectNavigation == dbProject
                && a.ProjectNavigation.ClientNavigation == dbClient
        );
        if (dbActivity != null)
            return dbActivity;
        dbActivity = new ActivityDatabaseModel()
        {
            ActivityName = activityName,
            ProjectNavigation = dbProject
        };
        dbContext.Activity.Add(dbActivity);
        return dbActivity;
    }

    public static TicketNumberDatabaseModel GetDBTicketNumber(
        TrackerDBContext dbContext,
        string ticketNumber
    )
    {
        var dbTicketNumber = dbContext.TicketNumber.FirstOrDefault(
            t => t.TicketNumber == ticketNumber
        );

        if (dbTicketNumber != null)
            return dbTicketNumber;
        dbTicketNumber = new TicketNumberDatabaseModel() { TicketNumber = ticketNumber };
        dbContext.TicketNumber.Add(dbTicketNumber);

        return dbTicketNumber;
    }

    public static TaskDescriptionDatabaseModel GetDBTaskDescription(
        TrackerDBContext dbContext,
        string taskDescription
    )
    {
        var taskDescriptionHash = HashHelper.GetStringHash(taskDescription);
        var dbTaskDescription = dbContext.TaskDescription.FirstOrDefault(
            t => t.Hash == taskDescriptionHash
        );

        if (dbTaskDescription != null)
            return dbTaskDescription;
        dbTaskDescription = new TaskDescriptionDatabaseModel()
        {
            TaskDescription = taskDescription,
            Hash = taskDescriptionHash,
        };
        dbContext.TaskDescription.Add(dbTaskDescription);

        return dbTaskDescription;
    }

    private static string? getScreenshotPath(TimeCaptureModel captureModel)
    {
        if (captureModel.WindowInformation.Screenshot == null)
            return null;
        var shortScreenshotPath =
            $"Screenshots/{DateTime.Now.ToString("yyyy-MM-dd")}/{DateTime.Now.ToString("HH-mm-ss")}.jpeg";
        var fullScreenshotPath =
            $"{GlobalConfigurationSettings.UserDataPath}/{shortScreenshotPath}";
        var directoryInfo = new FileInfo(fullScreenshotPath).Directory!;
        if (!directoryInfo.Exists)
        {
            directoryInfo.Create();
        }
        File.WriteAllBytes(fullScreenshotPath, captureModel.WindowInformation.Screenshot);
        return shortScreenshotPath;
    }

    public static void RemoveCapturesTooShort()
    {
        var query =
            $@"
                DELETE FROM TimeCapture
                WHERE (JulianDay(EndTime) - JulianDay(StartTime)) * 24 * 60 * 60  < {GlobalConfigurationSettings.ScreenPollIntervalInSeconds}
            ";
        var conn = new SqliteConnection(GlobalConfigurationSettings.ConnectionString);
        conn.Execute(query);
    }
}
