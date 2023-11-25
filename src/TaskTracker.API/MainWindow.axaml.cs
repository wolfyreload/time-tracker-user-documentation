using Avalonia.Controls;

namespace TaskTracker.API;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public override void Show()
    {
        base.Hide();
    }
}