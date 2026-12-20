using System.Collections.ObjectModel;
using System.Diagnostics;
using BingWallpaperMelina.Helpers;
using BingWallpaperMelina.Models;
using BingWallpaperMelina.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BingWallpaperMelina.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    private readonly SettingsService _settingsService;
    private readonly BingImageService _bingImageService;
    private readonly WallpaperService _wallpaperService;
    private readonly StartupService _startupService;
    private readonly AppSettings _settings;
    private bool _suppressPersist;

    public MainViewModel(
        SettingsService settingsService,
        BingImageService bingImageService,
        WallpaperService wallpaperService,
        StartupService startupService)
    {
        _settingsService = settingsService;
        _bingImageService = bingImageService;
        _wallpaperService = wallpaperService;
        _startupService = startupService;
        _settings = settingsService.Load();

        _suppressPersist = true;
        AutoRefresh = _settings.AutoRefresh;
        RefreshIntervalMinutes = _settings.RefreshIntervalMinutes;
        WallpaperStyle = _settings.WallpaperStyle;
        CountryCode = MarketMapper.NormalizeCountryCode(_settings.CountryCode);
        StartWithWindows = _startupService.IsEnabled();
        SelectedPage = "Home";
        _suppressPersist = false;
    }

    public ObservableCollection<BingImage> Archive { get; } = [];

    public IReadOnlyList<string> WallpaperStyleOptions { get; } = WallpaperStyles.All;

    public IReadOnlyList<CountryOption> CountryOptions { get; } = MarketMapper.CountryOptions;

    [ObservableProperty]
    private string _selectedPage = "Home";

    [ObservableProperty]
    private BingImage? _currentImage;

    [ObservableProperty]
    private BingImage? _selectedArchiveImage;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusText = "准备就绪";

    [ObservableProperty]
    private bool _autoRefresh;

    [ObservableProperty]
    private bool _startWithWindows;

    [ObservableProperty]
    private int _refreshIntervalMinutes;

    [ObservableProperty]
    private string _wallpaperStyle = "Stretch";

    [ObservableProperty]
    private string _countryCode = "CN";

    [ObservableProperty]
    private int _homeIndex;

    public string HomeDateText => CurrentImage is null ? "每日图片" : $"每日图片 · {CurrentImage.DisplayDate}";

    public string HomeIndexText => Archive.Count == 0
        ? "第 1 个，共 1 个"
        : $"第 {HomeIndex + 1} 个，共 {Archive.Count} 个";

    public bool CanShowPreviousImage => HomeIndex > 0;

    public bool CanShowNextImage => HomeIndex < Archive.Count - 1;

    public bool IsHomePage => SelectedPage == "Home";

    public bool IsLibraryPage => SelectedPage == "Library";

    public bool IsSettingsPage => SelectedPage == "Settings";

    public async Task InitializeAsync()
    {
        await RefreshImagesAsync(forceNetwork: ShouldFetchOnStartup());
    }

    public bool ShouldFetchOnStartup()
    {
        if (!AutoRefresh)
        {
            return false;
        }

        if (_settings.LastRefreshUtc is null)
        {
            return true;
        }

        TimeSpan elapsed = DateTime.UtcNow - _settings.LastRefreshUtc.Value;
        return elapsed.TotalMinutes >= RefreshIntervalMinutes;
    }

    [RelayCommand]
    private void ShowHome() => SelectedPage = "Home";

    [RelayCommand]
    private void ShowLibrary() => SelectedPage = "Library";

    [RelayCommand]
    private void ShowSettings() => SelectedPage = "Settings";

    [RelayCommand]
    private async Task RefreshNowAsync()
    {
        await RefreshImagesAsync(forceNetwork: true);
    }

    [RelayCommand]
    private async Task ApplyCurrentAsync()
    {
        if (CurrentImage is null)
        {
            return;
        }

        await ApplyImageAsync(CurrentImage);
    }

    [RelayCommand]
    private async Task ApplySelectedAsync()
    {
        BingImage? image = SelectedArchiveImage ?? CurrentImage;
        if (image is null)
        {
            return;
        }

        await ApplyImageAsync(image);
    }

    [RelayCommand]
    private async Task SaveCurrentAsync()
    {
        if (CurrentImage is null)
        {
            return;
        }

        await SaveImageAsync(CurrentImage);
    }

    [RelayCommand]
    private async Task SaveSelectedAsync()
    {
        BingImage? image = SelectedArchiveImage ?? CurrentImage;
        if (image is null)
        {
            return;
        }

        await SaveImageAsync(image);
    }

    [RelayCommand]
    private void SearchCurrent()
    {
        BingImage? image = SelectedPage == "Library" ? SelectedArchiveImage ?? CurrentImage : CurrentImage;
        if (image is null)
        {
            return;
        }

        string query = Uri.EscapeDataString(image.SearchQuery);
        Process.Start(new ProcessStartInfo
        {
            FileName = $"https://www.bing.com/search?q={query}",
            UseShellExecute = true
        });
    }

    [RelayCommand(CanExecute = nameof(CanShowPreviousImage))]
    private async Task ShowPreviousImageAsync()
    {
        await ShowHomeImageAsync(HomeIndex - 1);
    }

    [RelayCommand(CanExecute = nameof(CanShowNextImage))]
    private async Task ShowNextImageAsync()
    {
        await ShowHomeImageAsync(HomeIndex + 1);
    }

    [RelayCommand]
    private async Task SelectArchiveImageAsync(BingImage? image)
    {
        if (image is null)
        {
            return;
        }

        SelectedArchiveImage = image;
        try
        {
            IsBusy = true;
            StatusText = "正在加载图片...";
            await _bingImageService.EnsureDownloadedAsync(image);
            StatusText = image.Title;
        }
        catch (Exception ex)
        {
            StatusText = $"加载失败：{ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    partial void OnSelectedPageChanged(string value)
    {
        OnPropertyChanged(nameof(IsHomePage));
        OnPropertyChanged(nameof(IsLibraryPage));
        OnPropertyChanged(nameof(IsSettingsPage));
    }

    partial void OnAutoRefreshChanged(bool value) => PersistSettings();

    partial void OnStartWithWindowsChanged(bool value)
    {
        if (_suppressPersist)
        {
            return;
        }

        try
        {
            _startupService.SetEnabled(value);
            PersistSettings();
            StatusText = value ? "已开启跟随系统启动。" : "已关闭跟随系统启动。";
        }
        catch (Exception ex)
        {
            _suppressPersist = true;
            StartWithWindows = _startupService.IsEnabled();
            _suppressPersist = false;
            StatusText = $"设置开机启动失败：{ex.Message}";
        }
    }

    partial void OnRefreshIntervalMinutesChanged(int value)
    {
        int clamped = Math.Clamp(value, 1, 1439);
        if (clamped != value)
        {
            RefreshIntervalMinutes = clamped;
            return;
        }

        PersistSettings();
    }

    partial void OnWallpaperStyleChanged(string value) => PersistSettings();

    partial void OnCountryCodeChanged(string value)
    {
        string normalized = MarketMapper.NormalizeCountryCode(value);
        if (!string.Equals(normalized, value, StringComparison.OrdinalIgnoreCase))
        {
            CountryCode = normalized;
            return;
        }

        PersistSettings();
        if (!_suppressPersist)
        {
            _ = RefreshImagesAsync(forceNetwork: true);
        }
    }

    private async Task RefreshImagesAsync(bool forceNetwork)
    {
        try
        {
            IsBusy = true;
            StatusText = forceNetwork ? "正在获取 Bing 每日图片..." : "正在加载已缓存图片...";

            IReadOnlyList<BingImage> images;
            if (forceNetwork || Archive.Count == 0)
            {
                images = await _bingImageService.FetchArchiveAsync(CountryCode);
            }
            else
            {
                images = Archive.ToList();
            }

            Archive.Clear();
            foreach (BingImage image in images)
            {
                Archive.Add(image);
            }

            if (Archive.Count == 0)
            {
                StatusText = "没有获取到图片。";
                return;
            }

            HomeIndex = 0;
            CurrentImage = Archive[0];
            SelectedArchiveImage = Archive[0];
            NotifyHomeNavigationChanged();
            await _bingImageService.EnsureDownloadedAsync(CurrentImage);

            foreach (BingImage image in Archive)
            {
                _ = LoadThumbnailSafeAsync(image);
            }

            if (forceNetwork)
            {
                _settings.LastRefreshUtc = DateTime.UtcNow;
                PersistSettings();
            }

            if (_wallpaperService.IsCurrentWallpaperFromApp(
                    _bingImageService.CacheDirectory,
                    _settings.LastAppliedWallpaperPath,
                    _settings.LastAppliedUtc))
            {
                bool applied = await ApplyImageAsync(CurrentImage);
                StatusText = applied
                    ? "检测到当前壁纸来自本应用，已自动切换。"
                    : StatusText;
            }
            else
            {
                StatusText = "图片已更新。当前桌面壁纸不是本应用设置的，未自动更改。";
            }

            OnPropertyChanged(nameof(HomeDateText));
            OnPropertyChanged(nameof(HomeIndexText));
            NotifyHomeNavigationChanged();
        }
        catch (Exception ex)
        {
            StatusText = $"刷新失败：{ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ShowHomeImageAsync(int index)
    {
        if (index < 0 || index >= Archive.Count)
        {
            return;
        }

        HomeIndex = index;
        CurrentImage = Archive[index];
        SelectedArchiveImage = CurrentImage;
        NotifyHomeNavigationChanged();
        OnPropertyChanged(nameof(HomeDateText));
        OnPropertyChanged(nameof(HomeIndexText));

        try
        {
            IsBusy = true;
            StatusText = "正在加载图片...";
            await _bingImageService.EnsureDownloadedAsync(CurrentImage);
            StatusText = CurrentImage.Title;
        }
        catch (Exception ex)
        {
            StatusText = $"加载失败：{ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void NotifyHomeNavigationChanged()
    {
        OnPropertyChanged(nameof(CanShowPreviousImage));
        OnPropertyChanged(nameof(CanShowNextImage));
        ShowPreviousImageCommand.NotifyCanExecuteChanged();
        ShowNextImageCommand.NotifyCanExecuteChanged();
    }

    private async Task LoadThumbnailSafeAsync(BingImage image)
    {
        try
        {
            await _bingImageService.EnsureThumbnailAsync(image);
        }
        catch
        {
            // Thumbnail failure should not block the rest of the gallery.
        }
    }

    private async Task<bool> ApplyImageAsync(BingImage image)
    {
        try
        {
            IsBusy = true;
            StatusText = "正在设置壁纸...";
            await _bingImageService.EnsureDownloadedAsync(image);
            string wallpaperPath = _bingImageService.CreateWallpaperCopy(image);
            _wallpaperService.Apply(wallpaperPath, WallpaperStyle);
            _settings.LastAppliedWallpaperPath = wallpaperPath;
            _settings.LastAppliedUtc = DateTime.UtcNow;
            PersistSettings();
            StatusText = "壁纸已更新。";
            return true;
        }
        catch (Exception ex)
        {
            StatusText = $"设置壁纸失败：{ex.Message}";
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SaveImageAsync(BingImage image)
    {
        try
        {
            IsBusy = true;
            StatusText = "正在准备保存...";
            await _bingImageService.EnsureDownloadedAsync(image);

            Microsoft.Win32.SaveFileDialog dialog = new()
            {
                Title = "保存图片到本地",
                Filter = "JPEG 图片 (*.jpg)|*.jpg|所有文件 (*.*)|*.*",
                FileName = _bingImageService.SuggestFileName(image),
                AddExtension = true,
                DefaultExt = ".jpg",
                OverwritePrompt = true
            };

            using (DialogGuard.Enter())
            {
                bool? result = dialog.ShowDialog();
                if (result != true || string.IsNullOrWhiteSpace(dialog.FileName))
                {
                    StatusText = "已取消保存。";
                    return;
                }

                _bingImageService.SaveToFile(image, dialog.FileName);
                StatusText = $"已保存到 {dialog.FileName}";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"保存失败：{ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void PersistSettings()
    {
        if (_suppressPersist)
        {
            return;
        }

        _settings.AutoRefresh = AutoRefresh;
        _settings.StartWithWindows = StartWithWindows;
        _settings.RefreshIntervalMinutes = RefreshIntervalMinutes;
        _settings.WallpaperStyle = WallpaperStyles.Normalize(WallpaperStyle);
        _settings.CountryCode = MarketMapper.NormalizeCountryCode(CountryCode);
        _settingsService.Save(_settings);
    }
}
