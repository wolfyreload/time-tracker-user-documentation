using System.Reflection;
using Microsoft.EntityFrameworkCore;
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

app.MapControllers();

app.Run();