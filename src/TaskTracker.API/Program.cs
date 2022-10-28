using TaskTracker.Business;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

Watcher.Start();




app.Run();