using System.Diagnostics;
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

        return output;
    }

    private string getApplicationPath()
    {
        var executable = "/usr/bin/xdotool";
        var arguments = "getwindowfocus getwindowpid";
        var output = TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
        var processID = int.Parse(output);
        var process = Process.GetProcessById(processID);
        var fullPath = process.MainModule?.FileName;

        return fullPath ?? "UNKNOWN";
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
