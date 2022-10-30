using Serilog;
using TaskTracker.Business.Helpers;

namespace TaskTracker.Business.Trackers;

public class LinuxIdleTracker : IIdleTracker
{
    private int getIdleTimeSeconds()
    {
        var executable = "xprintidle";
        var arguments = "";
        var output = TerminalHelper.RunTerminalAndGetOutput(executable, arguments);
        var idleTimeSeconds = int.Parse(output) / 1000;

        return idleTimeSeconds;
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
