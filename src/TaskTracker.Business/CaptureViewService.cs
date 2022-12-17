using TaskTracker.Business.Model.CaptureView;
using TaskTracker.Database;

namespace TaskTracker.Business;

public class CaptureViewService
{
    private readonly TrackerDBContext _dbContext;

    public CaptureViewService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public CaptureViewListModel[] GetCaptureList(DateTime startDate)
    {
        var endDate = startDate.AddDays(1);
        var list = _dbContext.TimeCapture
            .Where(t => startDate <= t.StartTime && t.EndTime <= endDate)
            .Select(
                t =>
                    new CaptureViewListModel()
                    {
                        TimeCaptureID = t.TimeCaptureID,
                        StartTime = t.StartTime,
                        EndTime = t.EndTime,
                        TimeInMinutes = (t.EndTime - t.StartTime).TotalMinutes,
                        ApplicationName = t.ApplicationInformationNavigation.ApplicationPath,
                        WindowName = t.WindowInformationNavigation.WindowName,
                        ClientName = t.ActivityNavigation!
                            .ProjectNavigation
                            .ClientNavigation
                            .ClientName,
                        ProjectName = t.ActivityNavigation.ProjectNavigation.ProjectName,
                        ActivityName = t.ActivityNavigation.ActivityName,
                        TicketNumber = t.TicketNumberNavigation.TicketNumber,
                        Description = t.DescriptionNavigation.TaskDescription,
                    }
            )
            .AsEnumerable()
            .Where(t => t.TimeInMinutes >= 1.0)
            .ToList();

        foreach (var item in list)
        {
            item.StartTime = new DateTime(
                item.StartTime.Year,
                item.StartTime.Month,
                item.StartTime.Day,
                item.StartTime.Hour,
                item.StartTime.Minute,
                0
            );
            item.TimeInMinutes = Math.Round(item.TimeInMinutes);
            item.EndTime = item.StartTime.AddMinutes(item.TimeInMinutes);
        }

        return list.ToArray();
    }

    public ScreenshotModel? GetScreenshot(long timeCaptureID)
    {
        var dbCaptureTime = _dbContext.TimeCapture.FirstOrDefault(
            t => t.TimeCaptureID == timeCaptureID
        );

        if (dbCaptureTime?.ScreenshotPath == null)
        {
            return null;
        }

        var fileInfo = new FileInfo(
            $"{GlobalConfigurationSettings.UserDataPath}/{dbCaptureTime.ScreenshotPath}"
        );
        if (!fileInfo.Exists)
            return null;

        var model = new ScreenshotModel()
        {
            ScreenshotData = File.ReadAllBytes(fileInfo.FullName),
            ScreenshotName = dbCaptureTime.ScreenshotPath
        };

        return model;
    }

    public void DeleteScreenshot(long timeCaptureID)
    {
        var dbCaptureTime = _dbContext.TimeCapture.FirstOrDefault(
            t => t.TimeCaptureID == timeCaptureID
        );

        if (dbCaptureTime?.ScreenshotPath == null)
        {
            return;
        }

        var fileInfo = new FileInfo(
            $"{GlobalConfigurationSettings.UserDataPath}/{dbCaptureTime.ScreenshotPath}"
        );
        if (fileInfo.Exists)
            fileInfo.Delete();

        dbCaptureTime.ScreenshotPath = null;
        _dbContext.SaveChanges();
    }
}
