using System.Diagnostics;
using System.Runtime.InteropServices;

namespace BingWallpaperMelina.Helpers;

public static class LaunchSource
{
    public const string StartupArgument = "--startup";

    public static bool ShouldShowWindowOnStartup(IEnumerable<string> args)
    {
        if (args.Any(arg => arg.Equals(StartupArgument, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        return IsParentExplorer();
    }

    private static bool IsParentExplorer()
    {
        try
        {
            int parentId = GetParentProcessId();
            if (parentId <= 0)
            {
                return false;
            }

            using Process parent = Process.GetProcessById(parentId);
            return parent.ProcessName.Equals("explorer", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private static int GetParentProcessId()
    {
        ProcessBasicInformation info = new();
        int status = NtQueryInformationProcess(
            Process.GetCurrentProcess().Handle,
            0,
            ref info,
            Marshal.SizeOf<ProcessBasicInformation>(),
            out _);
        return status == 0 ? info.InheritedFromUniqueProcessId.ToInt32() : 0;
    }

    [DllImport("ntdll.dll")]
    private static extern int NtQueryInformationProcess(
        IntPtr processHandle,
        int processInformationClass,
        ref ProcessBasicInformation processInformation,
        int processInformationLength,
        out int returnLength);

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessBasicInformation
    {
        public IntPtr Reserved1;
        public IntPtr PebBaseAddress;
        public IntPtr Reserved2_0;
        public IntPtr Reserved2_1;
        public IntPtr UniqueProcessId;
        public IntPtr InheritedFromUniqueProcessId;
    }
}
