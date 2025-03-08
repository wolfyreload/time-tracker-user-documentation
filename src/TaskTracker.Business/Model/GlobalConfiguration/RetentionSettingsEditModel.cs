namespace TaskTracker.Business.Model.GlobalConfiguration;

public class RetentionSettingsEditModel
{
    public int DatabaseRetentionDays { get; set; }
    public int ScreenshotRetentionDays { get; set; }
    public bool DeleteScreenshots { get; set; }
    public bool DeleteTimeEntries { get; set; }
}
