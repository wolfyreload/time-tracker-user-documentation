namespace TaskTracker.Business.Model.HourglassIntegration;

public class HourglassIntegrationEditModel
{
    public bool EnableIntegration { get; set; }
    public string HourglassUrl { get; set; } = string.Empty;
    public string HourglassApiKey { get; set; } = string.Empty;
}
