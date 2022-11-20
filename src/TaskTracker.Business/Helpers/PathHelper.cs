using Serilog;

namespace TaskTracker.Business.Helpers;

public static class PathHelper
{
    public static string GetLocalUserAppDataPath()
    {
        var localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData
        );
        var timeTrackerFolder = Path.Combine(localAppData, "TimeTracker");
        var directory = new DirectoryInfo(timeTrackerFolder);
        if (directory.Exists)
            return timeTrackerFolder;
        Log.Information($"Creating application directory '{timeTrackerFolder}'");
        directory.Create();
        return timeTrackerFolder;
    }
}
