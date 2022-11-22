using System.Diagnostics;
using Serilog;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model;

namespace TaskTracker.Business.Trackers;

public class LinuxWindowTracker : IWindowTracker
{
    private string getWindowTitle()
    {
        var executable = "/usr/bin/xdotool";
        var arguments = "getwindowfocus getwindowname";
        var output = TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
        Log.Debug($"Detected Window Title: {output}");
        return output;
    }

    private string getApplicationPath()
    {
        string? fullPath = null;
        try
        {
            var executable = "/usr/bin/xdotool";
            var arguments = "getwindowfocus getwindowpid";
            var output = TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
            var processID = int.Parse(output);
            var process = Process.GetProcessById(processID);
            fullPath = process.MainModule?.FileName;
            Log.Debug($"Detected Application path: {fullPath}");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to get application path");
        }

        return fullPath ?? "UNKNOWN";
    }

    private byte[] getScreenshot()
    {
        var tempFilePath = $"{GlobalConfigurationSettings.UserDataPath}/temp.jpeg";
        var executable = "scrot";
        var arguments = $"-F {tempFilePath} --quality 40 --overwrite --focused --border";
        TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
        var fileBytes = File.ReadAllBytes(tempFilePath);
        var tempFile = new FileInfo(tempFilePath);
        if (tempFile.Exists)
        {
            tempFile.Delete();
        }

        return fileBytes;
    }

    public WindowInformationModel GetWindowInformation()
    {
        var model = new WindowInformationModel()
        {
            ApplicationPath = getApplicationPath(),
            WindowTitle = getWindowTitle(),
            Screenshot = getScreenshot()
        };

        return model;
    }
}
