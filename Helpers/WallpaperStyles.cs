namespace BingWallpaperMelina.Helpers;

public static class WallpaperStyles
{
    public static readonly string[] All = ["Fill", "Fit", "Stretch", "Tile", "Center", "Span"];

    public static readonly Dictionary<string, string> RegistryValues = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Fill"] = "10",
        ["Fit"] = "6",
        ["Stretch"] = "2",
        ["Tile"] = "0",
        ["Center"] = "0",
        ["Span"] = "22"
    };

    public static string Normalize(string? style)
    {
        if (!string.IsNullOrWhiteSpace(style) && RegistryValues.ContainsKey(style))
        {
            return All.First(item => item.Equals(style, StringComparison.OrdinalIgnoreCase));
        }

        return "Stretch";
    }
}
