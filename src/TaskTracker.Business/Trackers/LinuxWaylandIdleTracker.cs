using Serilog;
using TaskTracker.Business.Helpers;

namespace TaskTracker.Business.Trackers;

public class LinuxWaylandIdleTracker : IIdleTracker
{
    private int getIdleTimeSeconds()
    {
        // TODO: Implement idle tracking in KDE Wayland
        return 0;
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
