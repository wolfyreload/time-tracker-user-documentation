namespace TaskTracker.Business;

public static class GlobalConfigurationSettings
{
    public static int ScreenPollIntervalInSeconds { get; set; }
    public static int NoActivityThresholdInSeconds { get; set; }
    public static long IdleTimeThresholdSeconds { get; set; }
    public static string ConnectionString { get; set; } = null!;
}
