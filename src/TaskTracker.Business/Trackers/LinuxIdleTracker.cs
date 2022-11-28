using Serilog;
using TaskTracker.Business.Helpers;

namespace TaskTracker.Business.Trackers;

public class LinuxIdleTracker : IIdleTracker
{
    private int getIdleTimeSeconds()
    {
        try
        {
            var executable = "xprintidle";
            var arguments = "";
            var output = TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
            Log.Debug($"xprintidle output: {output}");
            var idleTimeSeconds = int.Parse(output) / 1000;
            return idleTimeSeconds;
        }
        catch (Exception e)
        {
            Log.Error(e, "Error capturing idle time");
            return 0;
        }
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
