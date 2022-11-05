using Dapper;
using Microsoft.Data.Sqlite;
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
            var dbApplication = GetDBApplication(dbContext, captureModel);
            var dbWindow = GetDBWindow(dbContext, captureModel);
            var screenshotPath = getScreenshotPath(captureModel);
            var dbDescription =
                dbContext.TaskDescription.FirstOrDefault(
                    t => t.Hash == HashHelper.GetStringHash("")
                )
                ?? new TaskDescriptionDatabaseModel()
                {
                    TaskDescription = "",
                    Hash = HashHelper.GetStringHash("")
                };
            var dbTicketNumber =
                dbContext.TicketNumber.FirstOrDefault(t => t.TicketNumber == "")
                ?? new TicketNumberDatabaseModel() { TicketNumber = "", };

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

    private static ApplicationInformationDatabaseModel GetDBApplication(
        TrackerDBContext dbContext,
        TimeCaptureModel captureModel
    )
    {
        var applicationPath = captureModel.WindowInformation.ApplicationPath;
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

    private static WindowInformationDatabaseModel GetDBWindow(
        TrackerDBContext dbContext,
        TimeCaptureModel captureModel
    )
    {
        var windowTitle = captureModel.WindowInformation.WindowTitle;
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

    private static string? getScreenshotPath(TimeCaptureModel captureModel)
    {
        if (captureModel.WindowInformation.Screenshot == null)
            return null;
        var screenshotPath =
            $"Screenshots/{DateTime.Now.ToString("yyyy-MM-dd")}/{DateTime.Now.ToString("HH-mm-ss")}.jpeg";
        var directoryInfo = new FileInfo(screenshotPath).Directory!;
        if (!directoryInfo.Exists)
        {
            directoryInfo.Create();
        }
        File.WriteAllBytes(screenshotPath, captureModel.WindowInformation.Screenshot);
        return screenshotPath;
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
