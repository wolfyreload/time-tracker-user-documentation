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
            var tempFilePath = $"{GlobalConfigurationSettings.UserDataPath}/temp_{Guid.NewGuid()}.jpeg";
            var executable = "/usr/bin/spectacle";
            var arguments =
                $"--activewindow --background --output {tempFilePath} --new-instance --nonotify";
            TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
            var tempFile = new FileInfo(tempFilePath);

            if (!tempFile.Exists)
                return null!;

            // Compress the image using ImageMagick (make sure it's installed)
            var compressedFilePath = $"{GlobalConfigurationSettings.UserDataPath}/temp_compressed_{Guid.NewGuid()}.jpeg";
            var compressExecutable = "/usr/bin/convert";
            var compressArguments = $"{tempFilePath} -quality 50 {compressedFilePath}";
            TerminalHelper.RunTerminalAndGetOutput(compressExecutable, compressArguments);
            
            var compressedFile = new FileInfo(compressedFilePath);
            byte[] fileBytes;
            
            if (compressedFile.Exists)
            {
                fileBytes = File.ReadAllBytes(compressedFilePath);
                compressedFile.Delete();
            }
            else
            {
                fileBytes = File.ReadAllBytes(tempFilePath);
            }
            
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
