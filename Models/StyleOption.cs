using CommunityToolkit.Mvvm.ComponentModel;

namespace BingWallpaperMelina.Models;

public sealed partial class StyleOption : ObservableObject
{
    public StyleOption(string value, string displayName)
    {
        Value = value;
        _displayName = displayName;
    }

    public string Value { get; }

    [ObservableProperty]
    private string _displayName;

    public override string ToString() => DisplayName;
}
