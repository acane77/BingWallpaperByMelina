using CommunityToolkit.Mvvm.ComponentModel;

namespace BingWallpaperMelina.Models;

public sealed partial class LanguageOption : ObservableObject
{
    public LanguageOption(AppLanguage language, string displayName)
    {
        Language = language;
        _displayName = displayName;
    }

    public AppLanguage Language { get; }

    [ObservableProperty]
    private string _displayName;

    public override string ToString() => DisplayName;
}
