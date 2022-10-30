using System.Diagnostics;
using TaskTracker.Business.Model;

namespace TaskTracker.Business.Trackers;

public class LinuxWindowTracker : IWindowTracker
{

    private string getWindowTitle()
    {
        var executable = "/usr/bin/xdotool";
        var arguments = "getwindowfocus getwindowname";
        var output = runTerminalAndGetOutput(executable, arguments);

        return output;
    }
    
    private string getApplicationPath()
    {
        var executable = "/usr/bin/xdotool";
        var arguments = "getwindowfocus getwindowpid";
        var output = runTerminalAndGetOutput(executable, arguments);
        var processID  = int.Parse(output);
        var process = Process.GetProcessById(processID);
        var fullPath = process.MainModule?.FileName;

        return fullPath ?? "UNKNOWN";
    }

    private static string runTerminalAndGetOutput(string executable, string arguments)
    {
        var process = new System.Diagnostics.Process();
        process.StartInfo = new System.Diagnostics.ProcessStartInfo()
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden,
            FileName = executable,
            Arguments = arguments,
            RedirectStandardError = true,
            RedirectStandardOutput = true
        };
        process.Start();
        var output = process.StandardOutput.ReadToEnd().Trim();
        process.WaitForExit();
        return output;
    }

    public WindowInformationModel GetWindowInformation()
    {
        var model = new WindowInformationModel()
        {
            ApplicationPath = getApplicationPath(),
            WindowTitle = getWindowTitle(),
            Screenshot = null
        };

        return model;
    }
}
