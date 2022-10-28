using System.Reflection;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Business;
using TaskTracker.Database;

var path = new FileInfo(Assembly.GetEntryAssembly()?.Location!).DirectoryName;
Directory.SetCurrentDirectory(path!);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TrackerDBContext>(options => options.UseSqlite("Data Source=time-tracker.db"));
builder.Services.AddSingleton<Watcher>();

var app = builder.Build();

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
var dbContext = services.GetService<TrackerDBContext>()!;
dbContext.Database.Migrate();

var watcherService = app.Services.GetService<Watcher>()!;
watcherService.Start();

app.MapGet("/", () => "Hello World!");




app.Run();