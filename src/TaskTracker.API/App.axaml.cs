using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using TaskTracker.Business.Helpers;

namespace TaskTracker.API;

public partial class App : Application
{
    private CaptureWindow? _captureWindow;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        base.OnFrameworkInitializationCompleted();
    }

    private void menuOpenUIClick(object? sender, EventArgs e)
    {
        // Linux WebView has a known caret/focus bug; use the system browser instead.
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            UrlHelper.OpenUrl("http://127.0.0.1:8093");
            return;
        }

        if (_captureWindow is { IsVisible: true })
        {
            _captureWindow.Activate();
            return;
        }

        _captureWindow = new CaptureWindow();
        _captureWindow.Closed += (_, _) => _captureWindow = null;
        _captureWindow.Show();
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
