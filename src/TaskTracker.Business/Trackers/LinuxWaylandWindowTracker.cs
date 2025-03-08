using System.Diagnostics;
using Serilog;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model;

namespace TaskTracker.Business.Trackers;

public class LinuxWaylandWindowTracker : IWindowTracker
{
    private string getWindowTitle()
    {
        string? output = null;
        try
        {
            var executable = "./kdotool";
            var arguments = "getactivewindow getwindowname";
            output = TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
            Log.Debug($"Detected Window Title: {output}");
        }
        catch (Exception e)
        {
            Log.Error(e, "Error capturing screen title");
        }
        return output ?? "UNKNOWN";
    }

    private string getApplicationPath()
    {
        string? fullPath = null;
        try
        {
            var executable = "./kdotool";
            var arguments = "getactivewindow getwindowpid";
            var output = TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
            var processID = int.Parse(output);
            var process = Process.GetProcessById(processID);
            fullPath = process.MainModule?.FileName;
            Log.Debug($"Detected Application path: {fullPath}");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error capturing application path");
        }

        return fullPath ?? "UNKNOWN";
    }

    private byte[] getScreenshot()
    {
        try
        {
            var tempFilePath = $"{GlobalConfigurationSettings.UserDataPath}/temp.jpeg";
            var executable = "/usr/bin/spectacle";
            var arguments =
                $"--activewindow --background --output {tempFilePath} --new-instance --nonotify";
            TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
            var tempFile = new FileInfo(tempFilePath);

            if (!tempFile.Exists)
                return null!;

            var fileBytes = File.ReadAllBytes(tempFilePath);
            tempFile.Delete();
            return fileBytes;
        }
        catch (Exception e)
        {
            Log.Error(e, "Error capturing screenshot");
            return null!;
        }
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
