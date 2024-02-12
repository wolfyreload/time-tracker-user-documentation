using Microsoft.Extensions.DependencyInjection;
using Serilog;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model;
using TaskTracker.Business.Trackers;
using TaskTracker.Database;

namespace TaskTracker.Business;

public class WatcherService : IDisposable
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly CancellationTokenSource _cancelationToken;

    public WatcherService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
        _cancelationToken = new CancellationTokenSource();
    }

    public void Start()
    {
        Task.Run(() =>
        {
            while (!_cancelationToken.Token.IsCancellationRequested)
            {
                try
                {
                    Log.Information(
                        "Removing any captured entries that have less time captured that the minimum time allowed"
                    );
                    CaptureHelper.RemoveCapturesTooShort();

                    Log.Information("Starting window monitor");
                    using var scope = _scopeFactory.CreateScope();
                    var idleTracker = scope.ServiceProvider.GetService<IIdleTracker>()!;
                    var windowTracker = scope.ServiceProvider.GetService<IWindowTracker>()!;
                    monitorWindowChanges(idleTracker, windowTracker);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "window monitor service failed to start");
                    Thread.Sleep(30 * 1000);
                }
            }
        });
    }

    public void Dispose()
    {
        Log.Information("Stopping window monitor");
        _cancelationToken.Cancel();
    }

    private void monitorWindowChanges(IIdleTracker idleTracker, IWindowTracker windowTracker)
    {
        WindowInformationModel? oldWindowInformation = null;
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
            captureID = captureIdleTime(captureID, ref wasIdle, oldWindowInformation);
            return captureID;
        }

        wasIdle = false;

        if (oldWindowInformation != null)
        {
            captureID = captureWindowInfo(captureID, oldWindowInformation);
            Log.Debug($"Captured ID: {captureID} Updated {oldWindowInformation.ApplicationPath}");
        }

        var newWindowInformation = windowTracker.GetWindowInformation();
        if (!Equals(newWindowInformation, oldWindowInformation))
        {
            Log.Debug($"New application focus detected: {newWindowInformation.ApplicationPath}");

            captureID = captureNewWindowInfo(newWindowInformation);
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
        WindowInformationModel? oldWindowInformation
    )
    {
        if (!wasIdle)
        {
            captureID = 0;
        }

        captureID = captureIdleTime(captureID, oldWindowInformation);
        Log.Debug($"Captured ID: {captureID} Updated IDLE time");
        Thread.Sleep(GlobalConfigurationSettings.ScreenPollIntervalInSeconds * 1000);
        wasIdle = true;
        return captureID;
    }

    private long captureWindowInfo(long captureID, WindowInformationModel? oldWindowInformation)
    {
        using var scope = _scopeFactory.CreateScope();
        using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        var endTime = DateTime.Now;
        if (oldWindowInformation == null)
            return captureID;
        var captureModel = new TimeCaptureModel()
        {
            TimeCaptureID = captureID,
            StartTime = getMaxLastEndTimeForToday(dbContext),
            EndTime = endTime,
            WindowInformation = oldWindowInformation
        };

        captureID = CaptureHelper.CaptureTime(dbContext, captureModel);
        return captureID;
    }

    private long captureNewWindowInfo(WindowInformationModel newWindowInformation)
    {
        using var scope = _scopeFactory.CreateScope();
        using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        var endTime = DateTime.Now;

        var captureModel = new TimeCaptureModel()
        {
            TimeCaptureID = 0,
            StartTime = getMaxLastEndTimeForToday(dbContext),
            EndTime = endTime,
            WindowInformation = newWindowInformation
        };

        var captureID = CaptureHelper.CaptureTime(dbContext, captureModel);
        return captureID;
    }

    private long captureIdleTime(long captureID, WindowInformationModel? oldWindowInformation)
    {
        using var scope = _scopeFactory.CreateScope();
        using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        var endTime = DateTime.Now;
        if (oldWindowInformation == null)
        {
            oldWindowInformation = new WindowInformationModel()
            {
                Screenshot = null,
                ApplicationPath = "IDLE",
                WindowTitle = "IDLE"
            };
        }
        else
        {
            oldWindowInformation.WindowTitle += " (IDLE)";
        }

        var captureModel = new TimeCaptureModel()
        {
            TimeCaptureID = captureID,
            StartTime = getMaxLastEndTimeForToday(dbContext),
            EndTime = endTime,
            WindowInformation = oldWindowInformation
        };

        captureID = CaptureHelper.CaptureTime(dbContext, captureModel);
        return captureID;
    }

    private bool capturePowerOffOrSleepActivityTime(ref long captureId)
    {
        using var scope = _scopeFactory.CreateScope();
        using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        var endTime = DateTime.Now;
        var startTime = getMaxLastEndTimeForToday(dbContext);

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

    private static DateTime getMaxLastEndTimeForToday(TrackerDBContext dbContext)
    {
        var lastCapturedValue = dbContext.TimeCapture
            .OrderByDescending(t => t.TimeCaptureID)
            .FirstOrDefault();
        return lastCapturedValue == null ? DateTime.Now : lastCapturedValue.EndTime;
    }
}
