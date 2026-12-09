using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Threading;
using TaskTracker.Business;

namespace TaskTracker.API;

public partial class CaptureWindow : Window
{
    private const string CaptureUrl = "http://127.0.0.1:8093/capture";
    private const int MaxNavigationRetries = 5;
    private int _navigationRetryCount;

    public CaptureWindow()
    {
        InitializeComponent();
    }

    private void WebView_EnvironmentRequested(
        object? sender,
        WebViewEnvironmentRequestedEventArgs e
    )
    {
        // WebView2 defaults to a data folder next to the exe, which is read-only under Program Files
        if (
            e is WindowsWebView2EnvironmentRequestedEventArgs webView2Args
            && GlobalConfigurationSettings.UserDataPath != null
        )
        {
            webView2Args.UserDataFolder = Path.Combine(
                GlobalConfigurationSettings.UserDataPath,
                "WebView2"
            );
        }
    }

    private void WebView_NavigationCompleted(object? sender, WebViewNavigationCompletedEventArgs e)
    {
        if (e.IsSuccess)
        {
            _navigationRetryCount = 0;
            return;
        }

        if (_navigationRetryCount >= MaxNavigationRetries)
        {
            return;
        }

        _navigationRetryCount++;
        var delay = TimeSpan.FromMilliseconds(500 * _navigationRetryCount);
        DispatcherTimer.RunOnce(() => WebView.Navigate(new Uri(CaptureUrl)), delay);
    }
}
