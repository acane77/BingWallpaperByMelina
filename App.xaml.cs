using System.Drawing;
using System.Windows;
using System.Windows.Resources;
using BingWallpaperMelina.Helpers;
using BingWallpaperMelina.Services;
using BingWallpaperMelina.ViewModels;
using Forms = System.Windows.Forms;

namespace BingWallpaperMelina;

public partial class App : Application
{
    private const string MutexName = "BingWallpaperMelina.SingleInstance";
    private Mutex? _mutex;
    private Forms.NotifyIcon? _trayIcon;
    private Forms.ToolStripMenuItem? _trayOpenItem;
    private Forms.ToolStripMenuItem? _trayExitItem;
    private MainWindow? _mainWindow;
    private LocalizationService? _localization;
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
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        LocalizationService localization = new();
        SettingsService settingsService = new();
        BingImageService bingImageService = new(localization);
        WallpaperService wallpaperService = new(localization);
        StartupService startupService = new(localization);
        startupService.SyncStartupCommand();
        MainViewModel viewModel = new(settingsService, bingImageService, wallpaperService, startupService, localization);

        _localization = localization;
        _localization.LanguageChanged += Localization_LanguageChanged;
        _mainWindow = new MainWindow(viewModel);
        MainWindow = _mainWindow;
        CreateTrayIcon();

        if (LaunchSource.ShouldShowWindowOnStartup(e.Args))
        {
            _mainWindow.ShowAtBottomRight();
        }

        _ = _mainWindow.InitializeAsync();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_localization is not null)
        {
            _localization.LanguageChanged -= Localization_LanguageChanged;
        }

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
            Text = _localization?["AppName"] ?? "Melina Bing Wallpaper",
            Visible = true,
            Icon = LoadTrayIcon()
        };

        Forms.ContextMenuStrip menu = new();
        _trayOpenItem = new Forms.ToolStripMenuItem(_localization?["TrayOpen"] ?? "Open", null, (_, _) => _mainWindow?.ShowAtBottomRight());
        _trayExitItem = new Forms.ToolStripMenuItem(_localization?["TrayExit"] ?? "Exit", null, (_, _) => ExitFromTray());
        menu.Items.Add(_trayOpenItem);
        menu.Items.Add(_trayExitItem);
        _trayIcon.ContextMenuStrip = menu;
        _trayIcon.MouseClick += TrayIcon_MouseClick;
    }

    private void Localization_LanguageChanged(object? sender, EventArgs e)
    {
        if (_trayIcon is not null)
        {
            _trayIcon.Text = _localization?["AppName"] ?? "Melina Bing Wallpaper";
        }

        if (_trayOpenItem is not null)
        {
            _trayOpenItem.Text = _localization?["TrayOpen"] ?? "Open";
        }

        if (_trayExitItem is not null)
        {
            _trayExitItem.Text = _localization?["TrayExit"] ?? "Exit";
        }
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
