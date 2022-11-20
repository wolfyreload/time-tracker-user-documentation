using Serilog;

namespace TaskTracker.Business.Helpers;

public static class PathHelper
{
    public static void SetCurrentPathToLocalUserAppData()
    {
        var localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData
        );
        var timeTrackerFolder = Path.Combine(localAppData, "TimeTracker");
        var directory = new DirectoryInfo(timeTrackerFolder);
        if (!directory.Exists)
        {
            Log.Information($"Creating application directory '{timeTrackerFolder}'");
            directory.Create();
        }
        Log.Information($"Setting current application folder to: {timeTrackerFolder}");
        Directory.SetCurrentDirectory(timeTrackerFolder);
    }
}
