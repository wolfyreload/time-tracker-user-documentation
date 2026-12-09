using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using TaskTracker.Business.Helpers;

namespace TaskTracker.API;

public partial class App : Application
{
    private CaptureWindow? _captureWindow;

    public static bool IsShowCaptureWindowOnStartup { get; set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        SingleInstanceHelper.ListenForActivation(() => Dispatcher.UIThread.Post(ShowCaptureWindow));
        if (IsShowCaptureWindowOnStartup)
        {
            Dispatcher.UIThread.Post(ShowCaptureWindow);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void menuOpenUIClick(object? sender, EventArgs e)
    {
        ShowCaptureWindow();
    }

    private void ShowCaptureWindow()
    {
        if (_captureWindow is { IsVisible: true })
        {
            _captureWindow.WindowState = WindowState.Maximized;
            _captureWindow.Activate();
            return;
        }

        _captureWindow = new CaptureWindow { WindowState = WindowState.Maximized };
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
