using System.Runtime.InteropServices;

namespace TaskTracker.Business.Helpers;

public static class AutoStartHelper
{
    public static void SetAutoStart(bool isAutoStartEnabled)
    {
        var startDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            var shortcutFileContent =
                $@"
[Desktop Entry]
Type=Application
Exec={Directory.GetCurrentDirectory()}/TimeTrackerService
Hidden=false
NoDisplay=false
X-GNOME-Autostart-enabled=true
Name=Time Tracker Service
Comment=
            ";
            var shortcutFilePath = Path.Combine(
                startDirectory,
                $"{Environment.GetEnvironmentVariable("HOME")}/.config/autostart/time-tracker.desktop"
            );
            var fileInfo = new FileInfo(shortcutFilePath);
            switch (isAutoStartEnabled)
            {
                case true:
                    File.WriteAllText(shortcutFilePath, shortcutFileContent);
                    break;
                case false when fileInfo.Exists:
                    fileInfo.Delete();
                    break;
            }
        }
    }
}
