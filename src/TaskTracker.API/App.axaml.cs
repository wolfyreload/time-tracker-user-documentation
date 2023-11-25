using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using TaskTracker.Business.Helpers;

namespace TaskTracker.API;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void menuOpenUIClick(object? sender, EventArgs e)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            TerminalHelper.RunTerminalAndGetOutput("open", "http://localhost:8093");
        }
        else
        {
            TerminalHelper.RunTerminalAndGetOutput("explorer", "http://localhost:8093");
        }
    }

    private void menuExitClick(object? sender, EventArgs e)
    {
        var lifetime = Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        lifetime?.Shutdown();
    }
}