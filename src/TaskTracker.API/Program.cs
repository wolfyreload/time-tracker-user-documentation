using System.Reflection;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Microsoft.Extensions.Hosting;
using Serilog;
using TaskTracker.Business;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Models;

namespace TaskTracker.API;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        if (!SingleInstanceHelper.TryClaimInstance())
        {
            SingleInstanceHelper.ActivateRunningInstance();
            return;
        }

        if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == null)
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Production");

        var isProduction =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";

        var applicationDirectoryPath = AppContext.BaseDirectory;
        Directory.SetCurrentDirectory(applicationDirectoryPath!);

        // The argument keeps its old name because existing auto start shortcuts pass it to start silently
        App.IsShowCaptureWindowOnStartup =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production"
            && !args.Contains("--SkipLaunchBrowser");

        // We want to be able to install the application to program files on windows
        // So we need the data for the application to be stored in c:\Users\UserName\AppData\Local\TimeTracker on windows
        // and we'll be storing the data in /home/username/.local/share/TimeTracker on linux
        GlobalConfigurationSettings.UserDataPath = isProduction
            ? PathHelper.GetLocalUserAppDataPath()
            : applicationDirectoryPath;

        // We can only update the shortcut if autostart is enabled
        var isUpdateShortcut =
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production"
            && args.Contains("--UpdateAutoStartShortcut");

        // If the user wants the app to be portable
        // we'll store the data in the application directory
        var isPortable = args.Contains("--Portable");
        if (isPortable)
        {
            GlobalConfigurationSettings.UserDataPath = applicationDirectoryPath;

            // You cannot update the auto launch shortcut if you are running in portable mode
            isUpdateShortcut = false;
        }

        GlobalConfigurationSettings.BetaEndDate = new DateTime(2027, 03, 31, 23, 59, 59);
        GlobalConfigurationSettings.MacAddress = TelemetryHelper.GetDefaultMacAddress();
        GlobalConfigurationSettings.TimeZoneName = TelemetryHelper.GetTimeZoneName();

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .WriteTo.File(
                $"{GlobalConfigurationSettings.UserDataPath}/logs/log.txt",
                outputTemplate: "{Timestamp:HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                rollingInterval: RollingInterval.Day
            )
            .CreateLogger();

        var betaEndDate = GlobalConfigurationSettings.BetaEndDate;
        if (DateTime.Now >= GlobalConfigurationSettings.BetaEndDate)
        {
            Log.Error(
                $"Beta version has expired on {betaEndDate:yyyy-MM-dd hh:MM} application will now exit"
            );
        }
        else
        {
            Log.Warning($"This beta edition will expire on {betaEndDate:yyyy-MM-dd hh:MM}");
        }

        GlobalConfigurationSettings.Load(
            $"Data Source={GlobalConfigurationSettings.UserDataPath}/time-tracker.db"
        );
        RetentionConfig.LoadFromGlobalSettings();

        if (isUpdateShortcut && GlobalConfigurationSettings.IsAutoStartEnabled)
        {
            AutoStartHelper.SetAutoStart(true);
        }

        Log.Information("Starting Time Tracker");
        var host = CreateHostBuilder(args).Build();
        host.RunAsync();

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args, shutdownMode: ShutdownMode.OnExplicitShutdown);
    }

    private static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
            });
    }

    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont().LogToTrace();
    }
}
