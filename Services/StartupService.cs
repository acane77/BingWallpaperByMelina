using BingWallpaperMelina.Helpers;
using Microsoft.Win32;

namespace BingWallpaperMelina.Services;

public sealed class StartupService
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "BingWallpaperMelina";
    private readonly LocalizationService _localization;

    public StartupService(LocalizationService localization)
    {
        _localization = localization;
    }

    public bool IsEnabled()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
        string? value = key?.GetValue(ValueName) as string;
        return !string.IsNullOrWhiteSpace(value);
    }

    public void SetEnabled(bool enabled)
    {
        using RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true)
            ?? Registry.CurrentUser.CreateSubKey(RunKeyPath)
            ?? throw new InvalidOperationException(_localization["StartupWriteFailed"]);

        if (!enabled)
        {
            key.DeleteValue(ValueName, throwOnMissingValue: false);
            return;
        }

        string? exePath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(exePath))
        {
            throw new InvalidOperationException(_localization["StartupPathFailed"]);
        }

        key.SetValue(ValueName, $"\"{exePath}\" {LaunchSource.StartupArgument}");
    }

    public void SyncStartupCommand()
    {
        try
        {
            if (IsEnabled())
            {
                SetEnabled(true);
            }
        }
        catch
        {
            // Keep the app running even if the existing startup entry cannot be rewritten.
        }
    }
}
