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

    public static IReadOnlyList<CountryOption> CountryOptions { get; } =
    [
        new("CN", "中国（CN）"),
        new("HK", "中国香港（HK）"),
        new("TW", "中国台湾（TW）"),
        new("US", "美国（US）"),
        new("GB", "英国（GB）"),
        new("JP", "日本（JP）"),
        new("KR", "韩国（KR）"),
        new("DE", "德国（DE）"),
        new("FR", "法国（FR）"),
        new("CA", "加拿大（CA）"),
        new("AU", "澳大利亚（AU）"),
        new("IN", "印度（IN）"),
        new("BR", "巴西（BR）"),
        new("IT", "意大利（IT）"),
        new("ES", "西班牙（ES）"),
        new("RU", "俄罗斯（RU）"),
        new("NL", "荷兰（NL）"),
        new("SE", "瑞典（SE）"),
        new("NO", "挪威（NO）"),
        new("DK", "丹麦（DK）"),
        new("FI", "芬兰（FI）"),
        new("PL", "波兰（PL）"),
        new("TR", "土耳其（TR）"),
        new("MX", "墨西哥（MX）"),
        new("NZ", "新西兰（NZ）"),
        new("ZA", "南非（ZA）"),
        new("SG", "新加坡（SG）"),
        new("MY", "马来西亚（MY）"),
        new("ID", "印度尼西亚（ID）"),
        new("TH", "泰国（TH）"),
        new("VN", "越南（VN）"),
        new("PH", "菲律宾（PH）"),
        new("AT", "奥地利（AT）"),
        new("CH", "瑞士（CH）"),
        new("BE", "比利时（BE）"),
        new("IE", "爱尔兰（IE）"),
        new("PT", "葡萄牙（PT）")
    ];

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
        if (CountryOptions.Any(option => option.Code.Equals(value, StringComparison.OrdinalIgnoreCase)))
        {
            return value;
        }

        return "CN";
    }
}
