using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Model;
using TaskTracker.Database;

namespace TaskTracker.Business;

public class Watcher
{
    private readonly IServiceScopeFactory _scopeFactory;

    public Watcher(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }
    public void Start()
    {
        Task.Run(monitorWindowChanges);
    }

    private void monitorWindowChanges()
    {
        Log.Information("Starting window monitor");
        var startTime = DateTime.Now;
        var oldWindowInformation = WindowsWindowTracker.GetWindowInformation();
        long captureID = 0;
        var wasIdle = false;
        while (true)
        {
            var isUserIdle = IdleTracker.IsUserIdle();
            using var scope = _scopeFactory.CreateScope();
            using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
            if (isUserIdle)
            {
                if (!wasIdle)
                {
                    captureID = 0;
                    startTime = DateTime.Now;
                }
                captureID = captureIdleTime(captureID, startTime, dbContext);
                Log.Debug($"Captured ID: {captureID} Updated");
                oldWindowInformation = null;
                Thread.Sleep(GlobalConfigurationSettings.ScreenPollIntervalInSeconds * 1000);
                wasIdle = true;
                continue;
            }

            wasIdle = false;
            
            if (oldWindowInformation != null)
            {
                captureID = captureWindowInfo(captureID, startTime, oldWindowInformation, dbContext);
                Log.Debug($"Captured ID: {captureID} Updated");
            }

            var newWindowInformation = WindowsWindowTracker.GetWindowInformation();
            if (!Equals(newWindowInformation, oldWindowInformation))
            {
                if (newWindowInformation != null)
                    Log.Debug($"New application focus detected: {newWindowInformation.ApplicationPath}");

                startTime = DateTime.Now;
                captureID = 0;
                captureID = captureWindowInfo(captureID, startTime, newWindowInformation, dbContext);
                Log.Debug($"New Captured ID: {captureID}");
            }
            else
            {
                if (oldWindowInformation != null)
                    Log.Debug($"Application focus hasn't changed: {oldWindowInformation.ApplicationPath}");
            }

            Thread.Sleep(GlobalConfigurationSettings.ScreenPollIntervalInSeconds * 1000);
            oldWindowInformation = newWindowInformation;
        }
    }

    private static long captureWindowInfo(long captureID, DateTime startTime,
        WindowInformationModel? oldWindowInformation, TrackerDBContext dbContext)
    {
        var endTime = DateTime.Now;
        if (oldWindowInformation == null) return captureID;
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

    private static long captureIdleTime(long captureID, DateTime startTime, TrackerDBContext dbContext)
    {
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
}