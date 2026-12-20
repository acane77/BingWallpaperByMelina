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
        Deactivated += MainWindow_Deactivated;
        Closing += MainWindow_Closing;
    }

    public Task InitializeAsync()
    {
        if (_initialized)
        {
            return Task.CompletedTask;
        }

        _initialized = true;
        return _viewModel.InitializeAsync();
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
