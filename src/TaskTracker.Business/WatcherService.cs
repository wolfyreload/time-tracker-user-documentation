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
        WindowInformationModel? oldWindowInformation = null;
        while (true)
        {
            var newWindowInformation = WindowsWindowTracker.GetWindowInformation();
            if (oldWindowInformation != null && !Equals(newWindowInformation, oldWindowInformation))
            {
                Log.Debug($"New window title: {newWindowInformation.WindowTitle}");
                var endTime = DateTime.Now;

                using var scope = _scopeFactory.CreateScope();
                using var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;

                var captureModel = new TimeCaptureModel() { StartTime = startTime, EndTime = endTime, WindowInformation = oldWindowInformation };

                CaptureHelper.CaptureTime(dbContext, captureModel);

                startTime = DateTime.Now;
            }

            Thread.Sleep(GlobalConfigurationSettings.ScreenPollIntervalInSeconds * 1000);
            oldWindowInformation = newWindowInformation;
        }
    }
}