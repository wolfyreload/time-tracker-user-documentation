using System.Globalization;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using TaskTracker.Business;
using TaskTracker.Database;

var path = new FileInfo(Assembly.GetEntryAssembly()?.Location!).DirectoryName;
Directory.SetCurrentDirectory(path!);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TrackerDBContext>(options => options.UseSqlite("Data Source=time-tracker.db"));
builder.Services.AddScoped<CaptureViewService>();
builder.Services.AddSingleton<Watcher>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

builder.Services.AddSpaStaticFiles(configuration =>
{
    configuration.RootPath = "ClientApp";
});

GlobalConfigurationSettings.ScreenPollIntervalInSeconds = int.Parse(builder.Configuration["ScreenPollIntervalInSeconds"]);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
var dbContext = services.GetService<TrackerDBContext>()!;
dbContext.Database.Migrate();

var watcherService = app.Services.GetService<Watcher>()!;
watcherService.Start();

app.UseCors(x => x.AllowAnyHeader()
    .AllowAnyMethod()
    .WithOrigins("http://localhost:4200"));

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");


app.UseSpa(spa =>
{
    spa.Options.SourcePath = "ClientApp";
});
app.Run();