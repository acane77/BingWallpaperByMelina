using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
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
    private readonly LocalizationService _localization;
    private readonly AppSettings _settings;
    private bool _suppressPersist;
    private bool _refreshingCollections;

    public MainViewModel(
        SettingsService settingsService,
        BingImageService bingImageService,
        WallpaperService wallpaperService,
        StartupService startupService,
        LocalizationService localization)
    {
        _settingsService = settingsService;
        _bingImageService = bingImageService;
        _wallpaperService = wallpaperService;
        _startupService = startupService;
        _localization = localization;
        _settings = settingsService.Load();
        Strings = new LocStrings(_localization);

        _suppressPersist = true;
        Language = LocalizationService.Parse(_settings.Language);
        _localization.Apply(Language);
        AutoRefresh = _settings.AutoRefresh;
        RefreshIntervalMinutes = _settings.RefreshIntervalMinutes;
        WallpaperStyle = _settings.WallpaperStyle;
        CountryCode = MarketMapper.NormalizeCountryCode(_settings.CountryCode);
        StartWithWindows = _startupService.IsEnabled();
        HideAppOnBlur = _settings.HideAppOnBlur;
        SwitchWallpaperOnPreview = _settings.SwitchWallpaperOnPreview;
        SelectedPage = "Home";
        StatusText = _localization["Ready"];
        RefreshLocalizedCollections();
        _suppressPersist = false;
    }

    public LocStrings Strings { get; }

    public ObservableCollection<BingImage> Archive { get; } = [];

    public ObservableCollection<StyleOption> WallpaperStyleOptions { get; } = [];

    public ObservableCollection<CountryOption> CountryOptions { get; } = [];

    public ObservableCollection<LanguageOption> LanguageOptions { get; } = [];

    [ObservableProperty]
    private string _selectedPage = "Home";

    [ObservableProperty]
    private BingImage? _currentImage;

    [ObservableProperty]
    private BingImage? _selectedArchiveImage;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusText = string.Empty;

    [ObservableProperty]
    private bool _autoRefresh;

    [ObservableProperty]
    private bool _startWithWindows;

    [ObservableProperty]
    private bool _hideAppOnBlur;

    [ObservableProperty]
    private bool _switchWallpaperOnPreview;

    [ObservableProperty]
    private int _refreshIntervalMinutes;

    [ObservableProperty]
    private string _wallpaperStyle = "Stretch";

    [ObservableProperty]
    private string _countryCode = "CN";

    [ObservableProperty]
    private AppLanguage _language = AppLanguage.System;

    [ObservableProperty]
    private int _homeIndex;

    public string HomeDateText => CurrentImage is null
        ? _localization["DailyImage"]
        : $"{_localization["DailyImage"]} · {CurrentImage.DisplayDate}";

    public string HomeIndexText => Archive.Count == 0
        ? _localization.Format("HomeIndex", 1, 1)
        : _localization.Format("HomeIndex", HomeIndex + 1, Archive.Count);

    public string UiFontFamily => _localization.ResolvedLanguage switch
    {
        "zh-Hans" => "Microsoft YaHei UI, Microsoft YaHei",
        "ja" => "Yu Gothic UI, Meiryo UI, Meiryo",
        _ => "Segoe UI"
    };

    public string AppVersionText => _localization.Format("Version", GetAppVersion());

    public string LicenseText { get; } = LoadLicenseText();

    public bool CanShowPreviousImage => HomeIndex > 0;

    public bool CanShowNextImage => HomeIndex < Archive.Count - 1;

    public bool IsHomePage => SelectedPage == "Home";

    public bool IsLibraryPage => SelectedPage == "Library";

    public bool IsSettingsPage => SelectedPage == "Settings";

    public async Task InitializeAsync()
    {
        bool shouldRefresh = ShouldFetchOnStartup();
        await RefreshImagesAsync(forceNetwork: shouldRefresh, allowAutoApply: shouldRefresh);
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
        int index = Archive.IndexOf(image);
        if (index >= 0)
        {
            HomeIndex = index;
            CurrentImage = image;
            NotifyHomeNavigationChanged();
            OnPropertyChanged(nameof(HomeDateText));
            OnPropertyChanged(nameof(HomeIndexText));
        }

        try
        {
            IsBusy = true;
            StatusText = _localization["LoadingImage"];
            await _bingImageService.EnsureDownloadedAsync(image);
            StatusText = image.Title;
            await TryApplyPreviewWallpaperAsync(image);
        }
        catch (Exception ex)
        {
            StatusText = _localization.Format("LoadFailed", ex.Message);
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

    partial void OnHideAppOnBlurChanged(bool value) => PersistSettings();

    partial void OnSwitchWallpaperOnPreviewChanged(bool value) => PersistSettings();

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
            StatusText = value ? _localization["StartupOn"] : _localization["StartupOff"];
        }
        catch (Exception ex)
        {
            _suppressPersist = true;
            StartWithWindows = _startupService.IsEnabled();
            _suppressPersist = false;
            StatusText = _localization.Format("StartupFailed", ex.Message);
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

    partial void OnLanguageChanged(AppLanguage value)
    {
        _localization.Apply(value);
        if (_refreshingCollections)
        {
            return;
        }

        RefreshLocalizedCollections();
        foreach (BingImage image in Archive)
        {
            image.RefreshDisplayDate();
        }

        OnPropertyChanged(nameof(HomeDateText));
        OnPropertyChanged(nameof(HomeIndexText));
        OnPropertyChanged(nameof(UiFontFamily));
        OnPropertyChanged(nameof(AppVersionText));
        if (!IsBusy)
        {
            StatusText = _localization["Ready"];
        }

        PersistSettings();
    }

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

    private void RefreshLocalizedCollections()
    {
        bool previousSuppress = _suppressPersist;
        string wallpaperStyle = WallpaperStyle;
        string countryCode = CountryCode;
        AppLanguage language = Language;
        _suppressPersist = true;
        _refreshingCollections = true;

        Strings.Refresh();
        RefreshLanguageOptions();
        RefreshWallpaperStyleOptions();
        RefreshCountryOptions();

        WallpaperStyle = wallpaperStyle;
        CountryCode = countryCode;
        Language = language;
        OnPropertyChanged(nameof(WallpaperStyle));
        OnPropertyChanged(nameof(CountryCode));
        OnPropertyChanged(nameof(Language));
        _refreshingCollections = false;
        _suppressPersist = previousSuppress;
    }

    private void RefreshLanguageOptions()
    {
        if (LanguageOptions.Count == 0)
        {
            LanguageOptions.Add(new LanguageOption(AppLanguage.System, _localization["FollowSystem"]));
            LanguageOptions.Add(new LanguageOption(AppLanguage.En, "English"));
            LanguageOptions.Add(new LanguageOption(AppLanguage.ZhHans, "简体中文"));
            LanguageOptions.Add(new LanguageOption(AppLanguage.Ja, "日本語"));
            return;
        }

        LanguageOptions[0].DisplayName = _localization["FollowSystem"];
    }

    private void RefreshWallpaperStyleOptions()
    {
        if (WallpaperStyleOptions.Count == 0)
        {
            foreach (string style in WallpaperStyles.All)
            {
                WallpaperStyleOptions.Add(new StyleOption(style, _localization[$"Style{style}"]));
            }

            return;
        }

        foreach (StyleOption option in WallpaperStyleOptions)
        {
            option.DisplayName = _localization[$"Style{option.Value}"];
        }
    }

    private void RefreshCountryOptions()
    {
        IReadOnlyList<CountryOption> options = MarketMapper.CreateCountryOptions(key => _localization[key]);
        if (CountryOptions.Count == 0)
        {
            foreach (CountryOption option in options)
            {
                CountryOptions.Add(option);
            }

            return;
        }

        for (int i = 0; i < CountryOptions.Count && i < options.Count; i++)
        {
            CountryOptions[i].DisplayName = options[i].DisplayName;
        }
    }

    private async Task RefreshImagesAsync(bool forceNetwork, bool allowAutoApply = true)
    {
        try
        {
            IsBusy = true;
            StatusText = forceNetwork ? _localization["Fetching"] : _localization["LoadingCache"];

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
                StatusText = _localization["NoImages"];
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

            bool wallpaperFromApp = _wallpaperService.IsCurrentWallpaperFromApp(
                _bingImageService.CacheDirectory,
                _settings.LastAppliedWallpaperPath,
                _settings.LastAppliedUtc);

            if (allowAutoApply && wallpaperFromApp)
            {
                bool applied = await ApplyImageAsync(CurrentImage);
                StatusText = applied
                    ? _localization["AutoSwitched"]
                    : StatusText;
            }
            else if (!wallpaperFromApp)
            {
                StatusText = _localization["UpdatedNoApply"];
            }
            else
            {
                StatusText = CurrentImage.Title;
            }

            OnPropertyChanged(nameof(HomeDateText));
            OnPropertyChanged(nameof(HomeIndexText));
            NotifyHomeNavigationChanged();
        }
        catch (Exception ex)
        {
            StatusText = _localization.Format("RefreshFailed", ex.Message);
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
            StatusText = _localization["LoadingImage"];
            await _bingImageService.EnsureDownloadedAsync(CurrentImage);
            StatusText = CurrentImage.Title;
            await TryApplyPreviewWallpaperAsync(CurrentImage);
        }
        catch (Exception ex)
        {
            StatusText = _localization.Format("LoadFailed", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task TryApplyPreviewWallpaperAsync(BingImage image)
    {
        if (!SwitchWallpaperOnPreview)
        {
            return;
        }

        if (!_wallpaperService.IsCurrentWallpaperFromApp(
                _bingImageService.CacheDirectory,
                _settings.LastAppliedWallpaperPath,
                _settings.LastAppliedUtc))
        {
            return;
        }

        await ApplyImageAsync(image);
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
            StatusText = _localization["Applying"];
            await _bingImageService.EnsureDownloadedAsync(image);
            string wallpaperPath = _bingImageService.CreateWallpaperCopy(image);
            _wallpaperService.Apply(wallpaperPath, WallpaperStyle);
            _settings.LastAppliedWallpaperPath = wallpaperPath;
            _settings.LastAppliedUtc = DateTime.UtcNow;
            PersistSettings();
            StatusText = _localization["Applied"];
            return true;
        }
        catch (Exception ex)
        {
            StatusText = _localization.Format("ApplyFailed", ex.Message);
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
            StatusText = _localization["PreparingSave"];
            await _bingImageService.EnsureDownloadedAsync(image);

            Microsoft.Win32.SaveFileDialog dialog = new()
            {
                Title = _localization["SaveDialogTitle"],
                Filter = _localization["SaveDialogFilter"],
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
                    StatusText = _localization["SaveCanceled"];
                    return;
                }

                _bingImageService.SaveToFile(image, dialog.FileName);
                StatusText = _localization.Format("SavedTo", dialog.FileName);
            }
        }
        catch (Exception ex)
        {
            StatusText = _localization.Format("SaveFailed", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static string GetAppVersion()
    {
        Version? version = Assembly.GetExecutingAssembly().GetName().Version;
        return version is null ? "1.0.0" : $"{version.Major}.{version.Minor}.{version.Build}";
    }

    private static string LoadLicenseText()
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        string? resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(name => name.EndsWith("LICENSE", StringComparison.OrdinalIgnoreCase));
        if (resourceName is null)
        {
            return "MIT License";
        }

        using Stream? stream = assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            return "MIT License";
        }

        using StreamReader reader = new(stream);
        return reader.ReadToEnd().Trim();
    }

    private void PersistSettings()
    {
        if (_suppressPersist)
        {
            return;
        }

        _settings.Language = Language.ToString();
        _settings.AutoRefresh = AutoRefresh;
        _settings.StartWithWindows = StartWithWindows;
        _settings.HideAppOnBlur = HideAppOnBlur;
        _settings.SwitchWallpaperOnPreview = SwitchWallpaperOnPreview;
        _settings.RefreshIntervalMinutes = RefreshIntervalMinutes;
        _settings.WallpaperStyle = WallpaperStyles.Normalize(WallpaperStyle);
        _settings.CountryCode = MarketMapper.NormalizeCountryCode(CountryCode);
        _settingsService.Save(_settings);
    }
}

public sealed class LocStrings : INotifyPropertyChanged
{
    private readonly LocalizationService _localization;

    public LocStrings(LocalizationService localization)
    {
        _localization = localization;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string this[string key] => _localization[key];

    public void Refresh() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
}
