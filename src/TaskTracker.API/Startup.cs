using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using Serilog;
using TaskTracker.API.Middleware;
using TaskTracker.Business;
using TaskTracker.Business.Trackers;
using TaskTracker.Database;

namespace TaskTracker.API;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container.
    public void ConfigureServices(IServiceCollection services)
    {
        GlobalConfigurationSettings.ScreenPollIntervalInSeconds = int.Parse(
            Configuration["ScreenPollIntervalInSeconds"]
        );
        GlobalConfigurationSettings.IdleTimeThresholdSeconds = int.Parse(
            Configuration["IdleTimeThresholdSeconds"]
        );
        GlobalConfigurationSettings.NoActivityThresholdInSeconds = int.Parse(
            Configuration["NoActivityThresholdInSeconds"]
        );
        GlobalConfigurationSettings.ConnectionString = "Data Source=time-tracker.db";

        services.AddDbContext<TrackerDBContext>(
            options => options.UseSqlite(GlobalConfigurationSettings.ConnectionString)
        );

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            services.AddScoped<IIdleTracker, LinuxIdleTracker>();
            services.AddScoped<IWindowTracker, LinuxWindowTracker>();
        }
        else
        {
            services.AddScoped<IIdleTracker, WindowsIdleTracker>();
            services.AddScoped<IWindowTracker, WindowsWindowTracker>();
        }

        services.AddScoped<CaptureTimeService>();
        services.AddScoped<CaptureTimeBulkService>();
        services.AddScoped<CaptureViewService>();
        services.AddScoped<TimeExporterService>();
        services.AddSingleton<WatcherService>();

        services.AddMvc(options =>
        {
            options.EnableEndpointRouting = false;
        });

        // Register the Swagger services
        services.AddSwaggerDocument(options =>
        {
            options.Title = "Task Tracker API";
            options.Version = "v1";
            options.OperationProcessors.Add(new CustomNSwagOperationProcessor());
        });

        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
        });

        services.AddSpaStaticFiles(configuration =>
        {
            configuration.RootPath = "ClientApp";
        });
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            // Register the Swagger generator and the Swagger UI middlewares
            app.UseOpenApi();
            app.UseSwaggerUi3();

            app.UseCors(
                x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200")
            );
        }

        using var scope = app.ApplicationServices.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        Log.Information("Migrate database to latest version");
        dbContext.Database.Migrate();
        Log.Information("Database migration complete");

        var watcherService = app.ApplicationServices.GetService<WatcherService>()!;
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
                        DateTime.UtcNow
                            .AddHours(cacheTime)
                            .ToString("R", CultureInfo.InvariantCulture)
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

        app.UseMvc();

        app.UseSpa(spa =>
        {
            spa.Options.SourcePath = "ClientApp";
        });
    }
}
