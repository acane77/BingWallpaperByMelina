using System.IO;
using System.Text.Json;
using BingWallpaperMelina.Helpers;
using BingWallpaperMelina.Models;

namespace BingWallpaperMelina.Services;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _settingsPath;

    public SettingsService()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        _settingsPath = Path.Combine(appData, "BingWallpaperMelina", "settings.json");
    }

    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(_settingsPath))
            {
                return CreateDefault();
            }

            string json = File.ReadAllText(_settingsPath);
            AppSettings settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? CreateDefault();
            Normalize(settings);
            return settings;
        }
        catch
        {
            return CreateDefault();
        }
    }

    public void Save(AppSettings settings)
    {
        Normalize(settings);
        string? directory = Path.GetDirectoryName(_settingsPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(settings, JsonOptions);
        File.WriteAllText(_settingsPath, json);
    }

    private static AppSettings CreateDefault()
    {
        AppSettings settings = new();
        Normalize(settings);
        return settings;
    }

    private static void Normalize(AppSettings settings)
    {
        settings.WallpaperStyle = WallpaperStyles.Normalize(settings.WallpaperStyle);
        settings.CountryCode = MarketMapper.NormalizeCountryCode(settings.CountryCode);
        settings.RefreshIntervalMinutes = Math.Clamp(settings.RefreshIntervalMinutes, 1, 1439);
        settings.Language = LocalizationService.Parse(settings.Language).ToString();
    }
}
