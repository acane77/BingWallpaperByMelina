using System.Windows;
using BingWallpaperMelina.Helpers;
using BingWallpaperMelina.ViewModels;
using Wpf.Ui.Controls;

namespace BingWallpaperMelina;

public partial class MainWindow : FluentWindow
{
    private readonly MainViewModel _viewModel;
    private bool _allowClose;
    private bool _initialized;

    public MainWindow(MainViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
        Loaded += MainWindow_Loaded;
        Deactivated += MainWindow_Deactivated;
        Closing += MainWindow_Closing;
    }

    public void RequestExit()
    {
        _allowClose = true;
        Close();
    }

    public void ShowAtBottomRight()
    {
        Rect workArea = SystemParameters.WorkArea;
        Left = workArea.Right - Width - 12;
        Top = workArea.Bottom - Height - 12;
        Show();
        Activate();
        Focus();
    }

    public void ToggleFromTray()
    {
        if (IsVisible)
        {
            Hide();
            return;
        }

        ShowAtBottomRight();
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        await _viewModel.InitializeAsync();
    }

    private void MainWindow_Deactivated(object? sender, EventArgs e)
    {
        if (DialogGuard.IsOpen || !_viewModel.HideAppOnBlur)
        {
            return;
        }

        Hide();
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_allowClose)
        {
            return;
        }

        e.Cancel = true;
        Hide();
    }
}
