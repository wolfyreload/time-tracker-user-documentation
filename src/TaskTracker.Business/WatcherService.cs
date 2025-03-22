using Microsoft.Extensions.DependencyInjection;
using Serilog;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model;
using TaskTracker.Business.Trackers;
using TaskTracker.Database;
using TaskTracker.Database.Model;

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
        long captureID = 0;
        var wasIdle = false;
        while (true)
        {
            try
            {
                captureID = captureWindowPeriodically(
                    idleTracker,
                    windowTracker,
                    captureID,
                    ref wasIdle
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

    private long captureWindowPeriodically(
        IIdleTracker idleTracker,
        IWindowTracker windowTracker,
        long captureID,
        ref bool wasIdle
    )
    {
        if (capturePowerOffOrSleepActivityTime(ref captureID))
        {
            return captureID;
        }

        if (idleTracker.IsUserIdle())
        {
            captureID = captureIdleTime(captureID, ref wasIdle, null);
            return captureID;
        }

        wasIdle = false;

        // Always capture the current window information
        var windowInformation = windowTracker.GetWindowInformation();
        Log.Information($"Capturing current window title: '{windowInformation.WindowTitle}' and current application: '{windowInformation.ApplicationPath}'");
        
        captureID = captureCurrentWindowInfo(windowInformation);
        Log.Information($"Captured ID: {captureID}");

        // Sleep for one minute (60 seconds)
        Thread.Sleep(60 * 1000);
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

    private long captureCurrentWindowInfo(WindowInformationModel windowInformation)
    {
        using var scope = _scopeFactory.CreateScope();
        using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        var endTime = DateTime.Now;
        // Truncate seconds and milliseconds
        endTime = new DateTime(endTime.Year, endTime.Month, endTime.Day, endTime.Hour, endTime.Minute, 0);

        var captureModel = new TimeCaptureModel()
        {
            TimeCaptureID = 0,
            StartTime = getMaxLastEndTimeForToday(dbContext),
            EndTime = endTime,
            WindowInformation = windowInformation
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
        var lastCapturedValue = dbContext
            .TimeCapture.OrderByDescending(t => t.TimeCaptureID)
            .FirstOrDefault();
            
        // If no entries exist, create a dummy initial entry
        if (lastCapturedValue == null)
        {
            var now = DateTime.Now;
             // Truncate seconds and milliseconds
            now = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
            // Create dummy window and application entries
            var dummyWindow = new WindowInformationDatabaseModel
            {
                Hash = "initial",
                WindowName = "First Entry"
            };
            dbContext.WindowInformation.Add(dummyWindow);
            
            var dummyApp = new ApplicationInformationDatabaseModel
            {
                Hash = "initial",
                ApplicationName = "First Entry",
                ApplicationPath = "First Entry"
            };
            dbContext.ApplicationInformation.Add(dummyApp);
            
            // Create dummy task description and ticket
            var dummyDesc = new TaskDescriptionDatabaseModel
            {
                Hash = "initial",
                TaskDescription = "First Entry"
            };
            dbContext.TaskDescription.Add(dummyDesc);
            
            var dummyTicket = new TicketNumberDatabaseModel
            {
                TicketNumber = "First Entry"
            };
            dbContext.TicketNumber.Add(dummyTicket);
            
            // Save to get IDs
            dbContext.SaveChanges();
            
            // Create initial time capture entry
            var initialEntry = new TimeCaptureDatabaseModel
            {
                StartTime = now.AddMinutes(-1),
                EndTime = now,
                WindowInformationNavigation = dummyWindow,
                ApplicationInformationNavigation = dummyApp,
                DescriptionNavigation = dummyDesc,
                TicketNumberNavigation = dummyTicket
            };
            dbContext.TimeCapture.Add(initialEntry);
            dbContext.SaveChanges();
            
            return now;
        }
        
        return lastCapturedValue.EndTime;
    }
}
