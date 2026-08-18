using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using Serilog;
using TaskTracker.API.Middleware;
using TaskTracker.Business;
using TaskTracker.Business.Helpers;
using TaskTracker.Business.Services;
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
        services.AddDbContext<TrackerDBContext>(options =>
            options.UseSqlite(GlobalConfigurationSettings.ConnectionString)
        );

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            var compositor = Environment.GetEnvironmentVariable("XDG_SESSION_TYPE");
            switch (compositor)
            {
                case "x11":
                    services.AddScoped<IIdleTracker, LinuxIdleTracker>();
                    services.AddScoped<IWindowTracker, LinuxWindowTracker>();
                    break;
                case "wayland":
                    services.AddScoped<IIdleTracker, LinuxWaylandIdleTracker>();
                    services.AddScoped<IWindowTracker, LinuxWaylandWindowTracker>();
                    break;
            }
        }
        else
        {
            services.AddScoped<IIdleTracker, WindowsIdleTracker>();
            services.AddScoped<IWindowTracker, WindowsWindowTracker>();
        }

        services.AddScoped<CaptureTimeService>();
        services.AddScoped<CaptureTimeBulkService>();
        services.AddScoped<CaptureViewService>();
        services.AddScoped<TimeSummaryService>();
        services.AddScoped<GlobalConfigurationService>();
        services.AddScoped<HourglassIntegrationService>();
        services.AddScoped<RetentionSettingsService>();
        services.AddScoped<ExclusionService>();
        services.AddSingleton<WatcherService>();
        services.AddScoped<AutoCaptureService>();

        services.AddHostedService<DataRetentionService>();

        services.AddMvc(options =>
        {
            options.EnableEndpointRouting = false;
            options.Filters.Add<TelemetryActionFilter>();
        });

        // Register the OpenAPI 3 services (required by ng-openapi-gen)
        services.AddOpenApiDocument(options =>
        {
            options.Title = "Time Tracker API";
            options.Version = "v1";
            options.OperationProcessors.Add(new CustomNSwagOperationProcessor());
        });

        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
        });

        services.AddSpaStaticFiles(configuration =>
        {
            configuration.RootPath = "ClientApp/dist/browser";
        });
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            // Register the Swagger generator and the Swagger UI middlewares
            app.UseOpenApi();
            app.UseSwaggerUi();

            app.UseCors(x =>
                x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200")
            );
        }

        using var scope = app.ApplicationServices.CreateScope();
        var dbContext = scope.ServiceProvider.GetService<TrackerDBContext>()!;
        Log.Information("Migrate database to latest version");
        dbContext.Database.Migrate();
        Log.Information("Database migration complete");

        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseMiddleware<BetaCheckMiddleware>();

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
                    // Use Append instead of Add to avoid ASP0019 warning
                    ctx.Context.Response.Headers.Append(
                        "Cache-Control",
                        "max-age=" + (cacheTime * 60 * 60).ToString()
                    );
                    ctx.Context.Response.Headers.Append(
                        "Expires",
                        DateTime
                            .UtcNow.AddHours(cacheTime)
                            .ToString("R", CultureInfo.InvariantCulture)
                    );
                },
            }
        );

        // Turn off caching for index.html and endpoint calls
        app.Use(
            async (httpContext, next) =>
            {
                // Use indexer instead of Add to avoid ASP0019 warning
                httpContext.Response.Headers[HeaderNames.CacheControl] = "no-cache";
                await next();
            }
        );

        app.UseMvc();

        app.UseSpa(spa =>
        {
            spa.Options.SourcePath = "ClientApp/dist/browser";
        });

        var watcherService = app.ApplicationServices.GetService<WatcherService>()!;
        watcherService.Start();
    }
}
