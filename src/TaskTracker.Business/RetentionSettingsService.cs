using TaskTracker.Business.Model.RetentionSettings;
using TaskTracker.Business.Models;
using TaskTracker.Database;

namespace TaskTracker.Business;

public class RetentionSettingsService
{
    private readonly TrackerDBContext _dbContext;

    public RetentionSettingsService(TrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public RetentionSettingsEditModel GetRetentionSettings()
    {
        return new RetentionSettingsEditModel
        {
            DatabaseRetentionDays = RetentionConfig.DatabaseRetentionDays,
            ScreenshotRetentionDays = RetentionConfig.ScreenshotRetentionDays,
            DeleteScreenshots = RetentionConfig.DeleteScreenshots,
            DeleteTimeEntries = RetentionConfig.DeleteTimeEntries,
        };
    }

    public void UpdateRetentionSettings(RetentionSettingsEditModel model)
    {
        RetentionConfig.DatabaseRetentionDays = model.DatabaseRetentionDays;
        RetentionConfig.ScreenshotRetentionDays = model.ScreenshotRetentionDays;
        RetentionConfig.DeleteScreenshots = model.DeleteScreenshots;
        RetentionConfig.DeleteTimeEntries = model.DeleteTimeEntries;
        RetentionConfig.SaveSettings(_dbContext);
    }
}
