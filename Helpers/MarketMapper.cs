using System.Globalization;
using BingWallpaperMelina.Models;

namespace BingWallpaperMelina.Helpers;

public static class MarketMapper
{
    private static readonly Dictionary<string, string> Markets = new(StringComparer.OrdinalIgnoreCase)
    {
        ["CN"] = "zh-CN",
        ["TW"] = "zh-TW",
        ["HK"] = "zh-HK",
        ["US"] = "en-US",
        ["GB"] = "en-GB",
        ["UK"] = "en-GB",
        ["JP"] = "ja-JP",
        ["KR"] = "ko-KR",
        ["DE"] = "de-DE",
        ["FR"] = "fr-FR",
        ["CA"] = "en-CA",
        ["AU"] = "en-AU",
        ["IN"] = "en-IN",
        ["BR"] = "pt-BR",
        ["IT"] = "it-IT",
        ["ES"] = "es-ES",
        ["RU"] = "ru-RU",
        ["NL"] = "nl-NL",
        ["SE"] = "sv-SE",
        ["NO"] = "nb-NO",
        ["DK"] = "da-DK",
        ["FI"] = "fi-FI",
        ["PL"] = "pl-PL",
        ["TR"] = "tr-TR",
        ["MX"] = "es-MX",
        ["NZ"] = "en-NZ",
        ["ZA"] = "en-ZA",
        ["SG"] = "en-SG",
        ["MY"] = "en-MY",
        ["ID"] = "id-ID",
        ["TH"] = "th-TH",
        ["VN"] = "vi-VN",
        ["PH"] = "en-PH",
        ["AT"] = "de-AT",
        ["CH"] = "de-CH",
        ["BE"] = "nl-BE",
        ["IE"] = "en-IE",
        ["PT"] = "pt-PT"
    };

    public static readonly string[] CountryCodes =
    [
        "CN", "HK", "TW", "US", "GB", "JP", "KR", "DE", "FR", "CA", "AU", "IN", "BR", "IT", "ES",
        "RU", "NL", "SE", "NO", "DK", "FI", "PL", "TR", "MX", "NZ", "ZA", "SG", "MY", "ID", "TH",
        "VN", "PH", "AT", "CH", "BE", "IE", "PT"
    ];

    public static IReadOnlyList<CountryOption> CreateCountryOptions(Func<string, string> localize)
    {
        return CountryCodes.Select(code => new CountryOption(code, localize($"Country_{code}"))).ToList();
    }

    public static string DefaultCountryCode()
    {
        try
        {
            return NormalizeCountryCode(RegionInfo.CurrentRegion.TwoLetterISORegionName);
        }
        catch
        {
            return "CN";
        }
    }

    public static string NormalizeCountryCode(string? countryCode)
    {
        string value = (countryCode ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(value) || value.Equals("default", StringComparison.OrdinalIgnoreCase))
        {
            return ResolveSupportedCode(RegionInfo.CurrentRegion.TwoLetterISORegionName);
        }

        if (value.Contains('-', StringComparison.Ordinal))
        {
            string region = value.Split('-')[^1];
            return ResolveSupportedCode(region);
        }

        if (value.Equals("UK", StringComparison.OrdinalIgnoreCase))
        {
            return "GB";
        }

        return ResolveSupportedCode(value);
    }

    public static string ToMarket(string? countryCode)
    {
        string value = NormalizeCountryCode(countryCode);
        if (Markets.TryGetValue(value, out string? market))
        {
            return market;
        }

        return "zh-CN";
    }

    private static string ResolveSupportedCode(string? countryCode)
    {
        string value = (countryCode ?? string.Empty).Trim().ToUpperInvariant();
        if (CountryCodes.Any(code => code.Equals(value, StringComparison.OrdinalIgnoreCase)))
        {
            return value;
        }

        return "CN";
    }
}
