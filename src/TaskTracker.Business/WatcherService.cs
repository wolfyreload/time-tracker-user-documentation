using Microsoft.Extensions.DependencyInjection;
using Serilog;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model;
using TaskTracker.Business.Trackers;
using TaskTracker.Database;

namespace TaskTracker.Business;

public class WatcherService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public WatcherService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public void Start()
    {
        Task.Run(() =>
        {
            using var scope = _scopeFactory.CreateScope();
            var idleTracker = scope.ServiceProvider.GetService<IIdleTracker>()!;
            var windowTracker = scope.ServiceProvider.GetService<IWindowTracker>()!;
            monitorWindowChanges(idleTracker, windowTracker);
        });
    }

    private void monitorWindowChanges(IIdleTracker idleTracker, IWindowTracker windowTracker)
    {
        Log.Information("Starting window monitor");

        var startTime = DateTime.Now;
        var oldWindowInformation = windowTracker.GetWindowInformation();
        long captureID = 0;
        var wasIdle = false;
        while (true)
        {
            try
            {
                captureID = monitorWindowChangesInternal(
                    idleTracker,
                    windowTracker,
                    captureID,
                    ref wasIdle,
                    ref startTime,
                    ref oldWindowInformation
                );
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception while monitoring changes");
                // wait 10 seconds before trying again
                Thread.Sleep(10 * 1000);
            }
        }

        // ReSharper disable once FunctionNeverReturns
    }

    private long monitorWindowChangesInternal(
        IIdleTracker idleTracker,
        IWindowTracker windowTracker,
        long captureID,
        ref bool wasIdle,
        ref DateTime startTime,
        ref WindowInformationModel? oldWindowInformation
    )
    {
        if (capturePowerOffOrSleepActivityTime(ref captureID))
        {
            oldWindowInformation = null;
            return captureID;
        }

        if (idleTracker.IsUserIdle())
        {
            captureID = captureIdleTime(
                captureID,
                ref wasIdle,
                ref startTime,
                out oldWindowInformation
            );
            oldWindowInformation = null;
            return captureID;
        }

        wasIdle = false;

        if (oldWindowInformation != null)
        {
            captureID = captureWindowInfo(captureID, startTime, oldWindowInformation);
            startTime = DateTime.Now;
            Log.Debug($"Captured ID: {captureID} Updated {oldWindowInformation.ApplicationPath}");
        }

        var newWindowInformation = windowTracker.GetWindowInformation();
        if (!Equals(newWindowInformation, oldWindowInformation))
        {
            Log.Debug($"New application focus detected: {newWindowInformation.ApplicationPath}");

            captureID = captureNewWindowInfo(newWindowInformation, ref startTime);
            Log.Debug($"New Captured ID: {captureID}");
        }
        else
        {
            Log.Debug($"Application focus hasn't changed: {oldWindowInformation.ApplicationPath}");
        }

        Thread.Sleep(GlobalConfigurationSettings.ScreenPollIntervalInSeconds * 1000);
        oldWindowInformation = newWindowInformation;
        return captureID;
    }
    
    private long captureIdleTime(
        long captureID,
        ref bool wasIdle,
        ref DateTime startTime,
        out WindowInformationModel? oldWindowInformation
    )
    {
        if (!wasIdle)
        {
            captureID = 0;
        }

        captureID = captureIdleTime(captureID, startTime);
        Log.Debug($"Captured ID: {captureID} Updated IDLE time");
        oldWindowInformation = null;
        Thread.Sleep(GlobalConfigurationSettings.ScreenPollIntervalInSeconds * 1000);
        wasIdle = true;
        return captureID;
    }

    private long captureWindowInfo(
        long captureID,
        DateTime startTime,
        WindowInformationModel? oldWindowInformation
    )
    {
        using var scope = _scopeFactory.CreateScope();
        using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        var endTime = DateTime.Now;
        if (oldWindowInformation == null)
            return captureID;
        var captureModel = new TimeCaptureModel()
        {
            TimeCaptureID = captureID,
            StartTime = startTime,
            EndTime = endTime,
            WindowInformation = oldWindowInformation
        };

        captureID = CaptureHelper.CaptureTime(dbContext, captureModel);
        return captureID;
    }
    
    private long captureNewWindowInfo(WindowInformationModel newWindowInformation, ref DateTime startTime)
    {
        using var scope = _scopeFactory.CreateScope();
        using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        startTime = DateTime.Now;
        var endTime = DateTime.Now;

        var captureModel = new TimeCaptureModel()
        {
            TimeCaptureID = 0,
            StartTime = startTime,
            EndTime = endTime,
            WindowInformation = newWindowInformation
        };

        var captureID = CaptureHelper.CaptureTime(dbContext, captureModel);
        return captureID;
    }


    private long captureIdleTime(long captureID, DateTime startTime)
    {
        using var scope = _scopeFactory.CreateScope();
        using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        var endTime = DateTime.Now;
        var captureModel = new TimeCaptureModel()
        {
            TimeCaptureID = captureID,
            StartTime = startTime,
            EndTime = endTime,
            WindowInformation = new WindowInformationModel()
            {
                Screenshot = null,
                ApplicationPath = "IDLE",
                WindowTitle = "IDLE"
            }
        };

        captureID = CaptureHelper.CaptureTime(dbContext, captureModel);
        return captureID;
    }

    private bool capturePowerOffOrSleepActivityTime(ref long captureId)
    {
        using var scope = _scopeFactory.CreateScope();
        using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        var endTime = DateTime.Now;
        var startTime = endTime.Date;

        startTime = getMaxLastEndTimeForToday(dbContext, startTime, endTime);

        var noActivitySeconds = (long)(endTime - startTime).TotalSeconds;
        var sleepTimeDetected =
            noActivitySeconds > GlobalConfigurationSettings.NoActivityThresholdInSeconds;

        if (!sleepTimeDetected)
            return false;

        Log.Debug($"No activity start time: {startTime}");
        Log.Debug($"No activity end time: {endTime}");

        var captureModel = new TimeCaptureModel()
        {
            TimeCaptureID = 0,
            StartTime = startTime,
            EndTime = endTime,
            WindowInformation = new WindowInformationModel()
            {
                Screenshot = null,
                ApplicationPath = "NO ACTIVITY",
                WindowTitle = "NO ACTIVITY"
            }
        };

        var noActivityCaptureID = CaptureHelper.CaptureTime(dbContext, captureModel);
        Log.Debug($"No Activity Captured ID: {noActivityCaptureID}");
        captureId = 0;

        return true;
    }

    private static DateTime getMaxLastEndTimeForToday(
        TrackerDBContext dbContext,
        DateTime startTime,
        DateTime endTime
    )
    {
        var itemsCapturedToday = dbContext.TimeCapture
            .Where(t => startTime <= t.StartTime && t.StartTime <= endTime)
            .Select(s => s.EndTime);

        if (!itemsCapturedToday.Any())
            return startTime;

        var maxEndTimeForToday = itemsCapturedToday.Max();
        return maxEndTimeForToday;
    }
}
