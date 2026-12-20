using CommunityToolkit.Mvvm.ComponentModel;

namespace BingWallpaperMelina.Models;

public sealed partial class CountryOption : ObservableObject
{
    public CountryOption(string code, string displayName)
    {
        Code = code;
        _displayName = displayName;
    }

    public string Code { get; }

    [ObservableProperty]
    private string _displayName;

    public override string ToString() => DisplayName;
}
