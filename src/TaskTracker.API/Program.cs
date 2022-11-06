using System.Reflection;
using Microsoft.AspNetCore;
using Serilog;
using TaskTracker.Business;

namespace TaskTracker.API;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var path = new FileInfo(Assembly.GetEntryAssembly()?.Location!).DirectoryName;
        Directory.SetCurrentDirectory(path!);

        Log.Logger = new LoggerConfiguration().MinimumLevel
            .Debug()
            .WriteTo.Console()
            .WriteTo.File(
                "logs/log.txt",
                outputTemplate: "{Timestamp:HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
                rollingInterval: RollingInterval.Day
            )
            .CreateLogger();

        var betaEndDate = new DateTime(2023, 01, 05);
        if (DateTime.Now >= betaEndDate)
        {
            Log.Error(
                $"Beta version has expired on {betaEndDate:yyyy-MM-dd} application will now exit"
            );
            return;
        }
        Log.Warning($"This beta edition will expired on {betaEndDate:yyyy-MM-dd}");

        GlobalConfigurationSettings.Load("Data Source=time-tracker.db");

        Log.Information("Starting Task Tracker");
        var build = CreateWebHostBuilder(args).Build();
        build.Run();
    }

    private static IWebHostBuilder CreateWebHostBuilder(string[] args)
    {
        return WebHost.CreateDefaultBuilder(args).UseStartup<Startup>();
    }
}
