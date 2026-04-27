using Serilog;

namespace TaskTracker.Business.Helpers;

public static class TerminalHelper
{
    public static string RunTerminalAndGetOutput(string executable, string arguments)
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
            RedirectStandardOutput = true,
        };
        process.Start();
        Log.Debug($"Running terminal command: {executable} {arguments}");
        var output = process.StandardOutput.ReadToEnd().Trim();
        process.WaitForExit();
        return output;
    }
}
