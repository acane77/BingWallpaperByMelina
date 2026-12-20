namespace BingWallpaperMelina.Helpers;

public static class DialogGuard
{
    public static int OpenCount { get; private set; }

    public static bool IsOpen => OpenCount > 0;

    public static IDisposable Enter()
    {
        OpenCount++;
        return new Releaser();
    }

    private sealed class Releaser : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            OpenCount = Math.Max(0, OpenCount - 1);
        }
    }
}
