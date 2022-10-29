using System.Runtime.InteropServices;
using Serilog;

namespace TaskTracker.Business;

public static class IdleTracker
{
    [DllImport("User32.dll")]
    private static extern bool 
        GetLastInputInfo(ref LASTINPUTINFO plii);

    private struct LASTINPUTINFO 
    {
        public uint cbSize;

        public uint dwTime;
    }

    public static bool IsUserIdle()
    {
        var lastInPut = new LASTINPUTINFO();
        lastInPut.cbSize = (uint)Marshal.SizeOf(lastInPut);
        GetLastInputInfo(ref lastInPut);
        var idleTimeSeconds = ((uint)Environment.TickCount - lastInPut.dwTime)/1000;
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


