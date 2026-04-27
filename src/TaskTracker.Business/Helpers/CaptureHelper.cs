using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Serilog;
using TaskTracker.Business.Model;
using TaskTracker.Database;
using TaskTracker.Database.Model;

namespace TaskTracker.Business.Helpers;

public static class CaptureHelper
{
    public static long CaptureTime(TrackerDBContext dbContext, TimeCaptureModel captureModel)
    {
        var dbCaptureModel = dbContext.TimeCapture.FirstOrDefault(c =>
            c.TimeCaptureID == captureModel.TimeCaptureID
        );

        if (dbCaptureModel == null)
        {
            removeSensitiveCaptureInformation(dbContext, captureModel);

            AutoCaptureTime(dbContext, captureModel);

            var dbApplication = getDBApplication(
                dbContext,
                captureModel.WindowInformation.ApplicationPath
            );
            var dbWindow = getDBWindow(dbContext, captureModel.WindowInformation.WindowTitle);
            var screenshotPath = getScreenshotPath(captureModel);

            TaskDescriptionDatabaseModel dbDescription;
            TicketNumberDatabaseModel dbTicketNumber;
            ActivityDatabaseModel? dbActivity;

            if (captureModel.ActivityID != null)
            {
                dbDescription = dbContext.TaskDescription.First(a =>
                    a.DescriptionID == captureModel.DescriptionID
                );
                dbTicketNumber = dbContext.TicketNumber.First(a =>
                    a.TicketNumberID == captureModel.TicketNumberID
                );
                dbActivity = dbContext.Activity.First(a => a.ActivityID == captureModel.ActivityID);
            }
            else
            {
                dbDescription = GetDBTaskDescription(dbContext, "");
                dbTicketNumber = GetDBTicketNumber(dbContext, "");
                dbActivity = null;
            }

            dbCaptureModel = new TimeCaptureDatabaseModel()
            {
                StartTime = captureModel.StartTime,
                EndTime = captureModel.EndTime,
                WindowInformationNavigation = dbWindow,
                ApplicationInformationNavigation = dbApplication,
                ScreenshotPath = screenshotPath,
                ActivityNavigation = dbActivity,
                TicketNumberNavigation = dbTicketNumber,
                DescriptionNavigation = dbDescription,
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
        var dbExclude = dbExclusionList.FirstOrDefault(e =>
        {
            // At least one field must be specified
            if (
                string.IsNullOrEmpty(e.ApplicationNameLike)
                && string.IsNullOrEmpty(e.WindowNameLike)
            )
                return false;

            // Check ApplicationNameLike if specified
            bool applicationMatches =
                string.IsNullOrEmpty(e.ApplicationNameLike)
                || applicationPath.Contains(
                    e.ApplicationNameLike,
                    StringComparison.InvariantCultureIgnoreCase
                );

            // Check WindowNameLike if specified
            bool windowMatches =
                string.IsNullOrEmpty(e.WindowNameLike)
                || windowTitle.Contains(
                    e.WindowNameLike,
                    StringComparison.InvariantCultureIgnoreCase
                );

            return applicationMatches && windowMatches;
        });
        if (dbExclude == null)
            return;

        if (dbExclude.IsHideScreenshot)
            captureModel.WindowInformation.Screenshot = null;
        if (dbExclude.IsHideApplicationName)
            captureModel.WindowInformation.ApplicationPath = "HIDDEN";
        if (dbExclude.IsHideWindowName)
            captureModel.WindowInformation.WindowTitle = "HIDDEN";
    }

    internal static void AutoCaptureTime(TrackerDBContext dbContext, TimeCaptureModel captureModel)
    {
        var autoCaptureList = dbContext.AutoCaptureTemplate.ToArray();
        var applicationPath = captureModel.WindowInformation.ApplicationPath;
        var windowTitle = captureModel.WindowInformation.WindowTitle;
        var dbAutoCapture = autoCaptureList.FirstOrDefault(e =>
        {
            // At least one field must be specified
            if (
                string.IsNullOrEmpty(e.ApplicationNameLike)
                && string.IsNullOrEmpty(e.WindowNameLike)
            )
                return false;

            // Check ApplicationNameLike if specified
            bool applicationMatches =
                string.IsNullOrEmpty(e.ApplicationNameLike)
                || applicationPath.Contains(
                    e.ApplicationNameLike,
                    StringComparison.InvariantCultureIgnoreCase
                );

            // Check WindowNameLike if specified
            bool windowMatches =
                string.IsNullOrEmpty(e.WindowNameLike)
                || windowTitle.Contains(
                    e.WindowNameLike,
                    StringComparison.InvariantCultureIgnoreCase
                );

            return applicationMatches && windowMatches;
        });

        if (dbAutoCapture != null)
        {
            captureModel.ActivityID = dbAutoCapture.ActivityID;
            captureModel.DescriptionID = dbAutoCapture.DescriptionID;
            captureModel.TicketNumberID = dbAutoCapture.TicketNumberID;
        }
    }

    private static ApplicationInformationDatabaseModel getDBApplication(
        TrackerDBContext dbContext,
        string applicationPath
    )
    {
        var fileName = new FileInfo(applicationPath).Name;
        var applicationHash = HashHelper.GetStringHash(applicationPath);

        var dbApplication = dbContext.ApplicationInformation.FirstOrDefault(a =>
            a.Hash == applicationHash
        );
        if (dbApplication != null)
            return dbApplication;
        dbApplication = new ApplicationInformationDatabaseModel()
        {
            Hash = applicationHash,
            ApplicationName = fileName,
            ApplicationPath = applicationPath,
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
            WindowName = windowTitle,
        };
        dbContext.WindowInformation.Add(dbWindow);

        return dbWindow;
    }

    public static ClientDatabaseModel GetDBClient(TrackerDBContext dbContext, string clientName)
    {
        var dbClient = dbContext
            .Client.Include(p => p.ProjectNavigationList)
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
        var dbProject = dbClient.ProjectNavigationList.FirstOrDefault(p =>
            p.ProjectName == projectName && p.ClientNavigation == dbClient
        );
        if (dbProject != null)
            return dbProject;
        dbProject = new ProjectDatabaseModel()
        {
            ProjectName = projectName,
            ClientNavigation = dbClient,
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
        var dbActivity = dbProject.ActivityNavigationList.FirstOrDefault(a =>
            a.ActivityName == activityName
            && a.ProjectNavigation == dbProject
            && a.ProjectNavigation.ClientNavigation == dbClient
        );
        if (dbActivity != null)
            return dbActivity;
        dbActivity = new ActivityDatabaseModel()
        {
            ActivityName = activityName,
            ProjectNavigation = dbProject,
        };
        dbContext.Activity.Add(dbActivity);
        return dbActivity;
    }

    public static TicketNumberDatabaseModel GetDBTicketNumber(
        TrackerDBContext dbContext,
        string ticketNumber
    )
    {
        var dbTicketNumber = dbContext.TicketNumber.FirstOrDefault(t =>
            t.TicketNumber == ticketNumber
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
        var dbTaskDescription = dbContext.TaskDescription.FirstOrDefault(t =>
            t.Hash == taskDescriptionHash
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
                WHERE (CAST((JulianDay(EndTime) - JulianDay(StartTime)) * 24 * 60 * 60 AS INTEGER)+1)  < {GlobalConfigurationSettings.ScreenPollIntervalInSeconds}
            ";
        var conn = new SqliteConnection(GlobalConfigurationSettings.ConnectionString);
        conn.Execute(query);
    }
}
