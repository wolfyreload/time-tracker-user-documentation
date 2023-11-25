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
        UrlHelper.OpenUrl("http://127.0.0.1:8093");
    }
    
    private void menuHelpClick(object? sender, EventArgs e)
    {
        UrlHelper.OpenUrl("https://wolfyreload.github.io/time-tracker-user-documentation/");
    }

    private void menuExitClick(object? sender, EventArgs e)
    {
        var lifetime = Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        lifetime?.Shutdown();
    }
}