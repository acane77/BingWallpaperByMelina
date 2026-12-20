using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using BingWallpaperMelina.Helpers;
using Microsoft.Win32;

namespace BingWallpaperMelina.Services;

public sealed class WallpaperService
{
    private readonly LocalizationService _localization;

    public WallpaperService(LocalizationService localization)
    {
        _localization = localization;
    }

    private const int SpiSetDeskWallpaper = 20;
    private const int SpiGetDeskWallpaper = 0x0073;
    private const int SpifUpdateIniFile = 0x01;
    private const int SpifSendChange = 0x02;

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int SystemParametersInfo(int uAction, int uParam, StringBuilder lpvParam, int fuWinIni);

    public void Apply(string imagePath, string style)
    {
        string normalized = WallpaperStyles.Normalize(style);
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", writable: true)
            ?? throw new InvalidOperationException(_localization["WallpaperRegistryFailed"]);

        key.SetValue("WallpaperStyle", WallpaperStyles.RegistryValues[normalized]);
        key.SetValue("TileWallpaper", normalized.Equals("Tile", StringComparison.OrdinalIgnoreCase) ? "1" : "0");

        int result = SystemParametersInfo(SpiSetDeskWallpaper, 0, imagePath, SpifUpdateIniFile | SpifSendChange);
        if (result == 0)
        {
            throw new InvalidOperationException(_localization["WallpaperApplyFailed"]);
        }
    }

    public string? GetCurrentWallpaperPath()
    {
        StringBuilder buffer = new(1024);
        if (SystemParametersInfo(SpiGetDeskWallpaper, buffer.Capacity, buffer, 0) != 0)
        {
            string path = buffer.ToString();
            if (!string.IsNullOrWhiteSpace(path))
            {
                return path;
            }
        }

        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop");
        return key?.GetValue("WallPaper") as string;
    }

    public bool IsCurrentWallpaperFromApp(string cacheDirectory, string? lastAppliedPath, DateTime? lastAppliedUtc)
    {
        string? currentPath = GetCurrentWallpaperPath();
        if (string.IsNullOrWhiteSpace(currentPath))
        {
            return false;
        }

        if (IsUnderDirectory(currentPath, cacheDirectory))
        {
            return true;
        }

        if (!string.IsNullOrWhiteSpace(lastAppliedPath) && PathsEqual(currentPath, lastAppliedPath))
        {
            return true;
        }

        return IsWindowsTranscodedCopyOfOurs(currentPath, lastAppliedPath, lastAppliedUtc);
    }

    private static bool IsWindowsTranscodedCopyOfOurs(string currentPath, string? lastAppliedPath, DateTime? lastAppliedUtc)
    {
        if (string.IsNullOrWhiteSpace(lastAppliedPath) || lastAppliedUtc is null || !File.Exists(lastAppliedPath))
        {
            return false;
        }

        string fileName = Path.GetFileName(currentPath);
        bool looksTranscoded = fileName.Equals("TranscodedWallpaper", StringComparison.OrdinalIgnoreCase)
            || currentPath.Contains(@"\Microsoft\Windows\Themes\", StringComparison.OrdinalIgnoreCase);
        if (!looksTranscoded || !File.Exists(currentPath))
        {
            return false;
        }

        DateTime transcodedWriteUtc = File.GetLastWriteTimeUtc(currentPath);
        TimeSpan delta = transcodedWriteUtc - lastAppliedUtc.Value;
        return delta >= TimeSpan.FromMinutes(-2) && delta <= TimeSpan.FromMinutes(10);
    }

    private static bool IsUnderDirectory(string path, string directory)
    {
        try
        {
            string fullPath = Path.GetFullPath(path);
            string fullDirectory = Path.GetFullPath(directory)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            return fullPath.StartsWith(fullDirectory, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private static bool PathsEqual(string left, string right)
    {
        try
        {
            return string.Equals(Path.GetFullPath(left), Path.GetFullPath(right), StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        }
    }
}
