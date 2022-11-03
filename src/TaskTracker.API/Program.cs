using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using Serilog;
using TaskTracker.API.Middleware;
using TaskTracker.Business;
using TaskTracker.Business.Trackers;
using TaskTracker.Database;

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

Log.Information("Starting Task Tracker");

var builder = WebApplication.CreateBuilder(args);

GlobalConfigurationSettings.ScreenPollIntervalInSeconds = int.Parse(
    builder.Configuration["ScreenPollIntervalInSeconds"]
);
GlobalConfigurationSettings.IdleTimeThresholdSeconds = int.Parse(
    builder.Configuration["IdleTimeThresholdSeconds"]
);
GlobalConfigurationSettings.NoActivityThresholdInSeconds = int.Parse(
    builder.Configuration["NoActivityThresholdInSeconds"]
);
GlobalConfigurationSettings.ConnectionString = "Data Source=time-tracker.db";

builder.Services.AddDbContext<TrackerDBContext>(
    options => options.UseSqlite(GlobalConfigurationSettings.ConnectionString)
);

if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
{
    builder.Services.AddScoped<IIdleTracker, LinuxIdleTracker>();
    builder.Services.AddScoped<IWindowTracker, LinuxWindowTracker>();
}
else
{
    builder.Services.AddScoped<IIdleTracker, WindowsIdleTracker>();
    builder.Services.AddScoped<IWindowTracker, WindowsWindowTracker>();
}

builder.Services.AddScoped<CaptureTimeService>();
builder.Services.AddScoped<CaptureViewService>();
builder.Services.AddScoped<TimeExporterService>();
builder.Services.AddSingleton<WatcherService>();

builder.Services.AddControllers();

// Register the Swagger services
builder.Services.AddSwaggerDocument(options =>
{
    options.Title = "Task Tracker API";
    options.Version = "v1";
    options.OperationProcessors.Add(new CustomNSwagOperationProcessor());
});

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

builder.Services.AddSpaStaticFiles(configuration =>
{
    configuration.RootPath = "ClientApp";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Register the Swagger generator and the Swagger UI middlewares
    app.UseOpenApi();
    app.UseSwaggerUi3();

    app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200"));
}

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
var dbContext = services.GetService<TrackerDBContext>()!;
Log.Information("Migrate database to latest version");
dbContext.Database.Migrate();
Log.Information("Database migration complete");

var watcherService = app.Services.GetService<WatcherService>()!;
watcherService.Start();

app.UseResponseCompression();

app.UseDefaultFiles();

// Shorten static file cache
app.UseSpaStaticFiles(
    new StaticFileOptions
    {
        OnPrepareResponse = ctx =>
        {
            // Cache static files for 3 hours
            const int cacheTime = 3;
            ctx.Context.Response.Headers.Add(
                "Cache-Control",
                "max-age=" + (cacheTime * 60 * 60).ToString()
            );
            ctx.Context.Response.Headers.Add(
                "Expires",
                DateTime.UtcNow.AddHours(cacheTime).ToString("R", CultureInfo.InvariantCulture)
            );
        }
    }
);

// Turn off caching for index.html and endpoint calls
app.Use(
    async (httpContext, next) =>
    {
        httpContext.Response.Headers[HeaderNames.CacheControl] = "no-cache";
        await next();
    }
);

app.MapControllerRoute(name: "default", pattern: "{controller}/{action=Index}/{id?}");

app.UseSpa(spa =>
{
    spa.Options.SourcePath = "ClientApp";
});
app.Run();
