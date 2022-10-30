using Serilog;

namespace TaskTracker.Business.Trackers;

public class LinuxIdleTracker : IIdleTracker
{
    private int getIdleTimeSeconds()
    {
        var executable = "xprintidle";
        var arguments = "";
        var output = runTerminalAndGetOutput(executable, arguments);
        var idleTimeSeconds  = int.Parse(output) / 1000;
        
        return idleTimeSeconds;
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
    
    public bool IsUserIdle()
    {
        var idleTimeSeconds = getIdleTimeSeconds();
        if (idleTimeSeconds > 0)
            Log.Debug($"User idle for {idleTimeSeconds} seconds");

        var userIsIdle = idleTimeSeconds > GlobalConfigurationSettings.IdleTimeThresholdSeconds;
        if (userIsIdle)
        {
            Log.Debug("User detected as idle");
        }
        return userIsIdle;
    }
}
