namespace TaskTracker.Business.Model.GlobalConfiguration;

public class GlobalConfigurationEditModel
{
    public int ScreenPollIntervalInMinutes { get; set; }
    public int NoActivityThresholdInMinutes { get; set; }
    public int IdleTimeThresholdMinutes { get; set; }
    public bool IsAutoStartEnabled { get; set; }
    public int RoundUpMinutes { get; set; }
    public int RoundByMinutes { get; set; }
    public string Theme { get; set; } = "System";
}
