using CommunityToolkit.Mvvm.ComponentModel;

namespace BingWallpaperMelina.Models;

public sealed partial class AppSettings : ObservableObject
{
    [ObservableProperty]
    private string _language = "System";

    [ObservableProperty]
    private bool _autoRefresh = true;

    [ObservableProperty]
    private bool _startWithWindows;

    [ObservableProperty]
    private bool _hideAppOnBlur;

    [ObservableProperty]
    private bool _switchWallpaperOnPreview;

    [ObservableProperty]
    private int _refreshIntervalMinutes = 30;

    [ObservableProperty]
    private string _wallpaperStyle = "Stretch";

    [ObservableProperty]
    private string _countryCode = string.Empty;

    [ObservableProperty]
    private DateTime? _lastRefreshUtc;

    [ObservableProperty]
    private string? _lastAppliedWallpaperPath;

    [ObservableProperty]
    private DateTime? _lastAppliedUtc;
}
