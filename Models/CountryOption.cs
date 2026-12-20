namespace BingWallpaperMelina.Models;

public sealed class CountryOption
{
    public CountryOption(string code, string displayName)
    {
        Code = code;
        DisplayName = displayName;
    }

    public string Code { get; }

    public string DisplayName { get; }

    public override string ToString() => DisplayName;
}
