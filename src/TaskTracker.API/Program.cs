using TaskTracker.Business;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

Task.Run(() =>
{
    while (true)
    {
        var windowTitle = WindowsWindowTracker.GetTopWindowText();
        Console.WriteLine(windowTitle);
        var windowTitle2 = WindowsWindowTracker.GetTopWindowName();
        Console.WriteLine(windowTitle2);    
        Thread.Sleep(1000);
    }
    
});


app.Run();