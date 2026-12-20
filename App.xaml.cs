using System.Drawing;
using System.Windows;
using System.Windows.Resources;
using BingWallpaperMelina.Services;
using BingWallpaperMelina.ViewModels;
using Forms = System.Windows.Forms;

namespace BingWallpaperMelina;

public partial class App : Application
{
    private const string MutexName = "BingWallpaperMelina.SingleInstance";
    private Mutex? _mutex;
    private Forms.NotifyIcon? _trayIcon;
    private MainWindow? _mainWindow;
    private bool _ownsMutex;

    protected override void OnStartup(StartupEventArgs e)
    {
        _mutex = new Mutex(true, MutexName, out bool createdNew);
        _ownsMutex = createdNew;
        if (!createdNew)
        {
            Shutdown();
            return;
        }

        base.OnStartup(e);

        SettingsService settingsService = new();
        BingImageService bingImageService = new();
        WallpaperService wallpaperService = new();
        StartupService startupService = new();
        MainViewModel viewModel = new(settingsService, bingImageService, wallpaperService, startupService);

        _mainWindow = new MainWindow(viewModel);
        MainWindow = _mainWindow;
        CreateTrayIcon();
        _mainWindow.ShowAtBottomRight();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_trayIcon is not null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _trayIcon = null;
        }

        if (_ownsMutex)
        {
            _mutex?.ReleaseMutex();
        }

        _mutex?.Dispose();
        base.OnExit(e);
    }

    private void CreateTrayIcon()
    {
        _trayIcon = new Forms.NotifyIcon
        {
            Text = "Melina Bing Wallpaper",
            Visible = true,
            Icon = LoadTrayIcon()
        };

        Forms.ContextMenuStrip menu = new();
        menu.Items.Add("打开", null, (_, _) => _mainWindow?.ShowAtBottomRight());
        menu.Items.Add("退出", null, (_, _) => ExitFromTray());
        _trayIcon.ContextMenuStrip = menu;
        _trayIcon.MouseClick += TrayIcon_MouseClick;
    }

    private void TrayIcon_MouseClick(object? sender, Forms.MouseEventArgs e)
    {
        if (e.Button == Forms.MouseButtons.Left)
        {
            _mainWindow?.ToggleFromTray();
        }
    }

    private void ExitFromTray()
    {
        _mainWindow?.RequestExit();
        Shutdown();
    }

    private static Icon LoadTrayIcon()
    {
        StreamResourceInfo? resource = GetResourceStream(new Uri("pack://application:,,,/Assets/wallpaper.ico"));
        if (resource?.Stream is not null)
        {
            return new Icon(resource.Stream);
        }

        return SystemIcons.Application;
    }
}
