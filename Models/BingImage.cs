using CommunityToolkit.Mvvm.ComponentModel;

namespace BingWallpaperMelina.Models;

public sealed partial class BingImage : ObservableObject
{
    public string StartDate { get; init; } = string.Empty;

    public string Title { get; init; } = string.Empty;

    public string Copyright { get; init; } = string.Empty;

    public string CopyrightLink { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public string ImageUrl { get; init; } = string.Empty;

    public string ThumbnailUrl { get; init; } = string.Empty;

    public string Hash { get; init; } = string.Empty;

    [ObservableProperty]
    private string? _localPath;

    [ObservableProperty]
    private System.Windows.Media.ImageSource? _preview;

    public string DisplayDate
    {
        get
        {
            if (DateTime.TryParseExact(StartDate, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out DateTime date))
            {
                return date.ToString("D", System.Globalization.CultureInfo.CurrentCulture);
            }

            return StartDate;
        }
    }

    public string SearchQuery => string.IsNullOrWhiteSpace(Title) ? Copyright : Title;

    public void RefreshDisplayDate() => OnPropertyChanged(nameof(DisplayDate));
}
