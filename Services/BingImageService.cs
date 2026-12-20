using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows.Media.Imaging;
using BingWallpaperMelina.Helpers;
using BingWallpaperMelina.Models;

namespace BingWallpaperMelina.Services;

public sealed class BingImageService
{
    private static readonly HttpClient Http = CreateClient();
    private readonly LocalizationService _localization;
    private readonly string _cacheDirectory;

    public BingImageService(LocalizationService localization)
    {
        _localization = localization;
        _cacheDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BingWallpaperMelina",
            "images");
        Directory.CreateDirectory(_cacheDirectory);
    }

    public string CacheDirectory => _cacheDirectory;

    public async Task<IReadOnlyList<BingImage>> FetchArchiveAsync(string countryCode, int count = 8, CancellationToken cancellationToken = default)
    {
        string market = MarketMapper.ToMarket(countryCode);
        int n = Math.Clamp(count, 1, 8);
        string url = $"https://www.bing.com/HPImageArchive.aspx?format=js&idx=0&n={n}&mkt={Uri.EscapeDataString(market)}";

        using HttpResponseMessage response = await Http.GetAsync(url, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);

        List<BingImage> images = [];
        if (!document.RootElement.TryGetProperty("images", out JsonElement array) || array.ValueKind != JsonValueKind.Array)
        {
            return images;
        }

        Dictionary<string, HomepageMeta> homepage = await TryFetchHomepageMetaAsync(market, cancellationToken).ConfigureAwait(false);

        foreach (JsonElement item in array.EnumerateArray())
        {
            string startDate = ReadString(item, "startdate");
            string urlPath = ReadString(item, "url");
            string urlBase = ReadString(item, "urlbase");
            string copyright = ReadString(item, "copyright");
            string copyrightLink = ReadString(item, "copyrightlink");
            string title = ReadString(item, "title");
            string hash = ReadString(item, "hsh");

            homepage.TryGetValue(startDate, out HomepageMeta? meta);
            if (meta is not null)
            {
                if (!string.IsNullOrWhiteSpace(meta.Title))
                {
                    title = meta.Title;
                }

                if (!string.IsNullOrWhiteSpace(meta.Copyright))
                {
                    copyright = meta.Copyright;
                }
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                title = ExtractTitle(copyright);
            }

            string imageUrl = BuildImageUrl(urlPath, urlBase);
            string thumbnailUrl = BuildThumbnailUrl(urlBase, urlPath);
            string description = meta?.Description ?? string.Empty;

            images.Add(new BingImage
            {
                StartDate = startDate,
                Title = title,
                Copyright = copyright,
                CopyrightLink = Absolutize(copyrightLink),
                Description = description,
                ImageUrl = imageUrl,
                ThumbnailUrl = thumbnailUrl,
                Hash = string.IsNullOrWhiteSpace(hash) ? startDate : hash
            });
        }

        return images;
    }

    public async Task EnsureDownloadedAsync(BingImage image, CancellationToken cancellationToken = default)
    {
        string fileName = $"{image.StartDate}_{Sanitize(image.Hash)}_UHD.jpg";
        string path = Path.Combine(_cacheDirectory, fileName);
        if (!File.Exists(path) || new FileInfo(path).Length == 0)
        {
            await DownloadFileAsync(image.ImageUrl, path, cancellationToken).ConfigureAwait(false);
        }

        image.LocalPath = path;
        image.Preview = LoadBitmap(path);
    }

    public async Task EnsureThumbnailAsync(BingImage image, CancellationToken cancellationToken = default)
    {
        if (image.Preview is not null)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(image.LocalPath) && File.Exists(image.LocalPath))
        {
            image.Preview = LoadBitmap(image.LocalPath);
            return;
        }

        string fileName = $"{image.StartDate}_{Sanitize(image.Hash)}_thumb.jpg";
        string path = Path.Combine(_cacheDirectory, fileName);
        if (!File.Exists(path) || new FileInfo(path).Length == 0)
        {
            try
            {
                await DownloadFileAsync(image.ThumbnailUrl, path, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                await EnsureDownloadedAsync(image, cancellationToken).ConfigureAwait(false);
                return;
            }
        }

        image.Preview = LoadBitmap(path);
    }

    public string CreateWallpaperCopy(BingImage image)
    {
        if (string.IsNullOrWhiteSpace(image.LocalPath) || !File.Exists(image.LocalPath))
        {
            throw new InvalidOperationException(_localization["ImageNotDownloaded"]);
        }

        string wallpaperPath = Path.Combine(_cacheDirectory, $"wallpaper-{DateTime.Now:yyyyMMddHHmmssfff}.jpg");
        File.Copy(image.LocalPath, wallpaperPath, overwrite: true);
        CleanupOldWallpapers(wallpaperPath);
        return wallpaperPath;
    }

    public void SaveToFile(BingImage image, string destinationPath)
    {
        if (string.IsNullOrWhiteSpace(image.LocalPath) || !File.Exists(image.LocalPath))
        {
            throw new InvalidOperationException(_localization["ImageNotDownloaded"]);
        }

        string? directory = Path.GetDirectoryName(destinationPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.Copy(image.LocalPath, destinationPath, overwrite: true);
    }

    public string SuggestFileName(BingImage image)
    {
        string title = Sanitize(string.IsNullOrWhiteSpace(image.Title) ? "BingWallpaper" : image.Title);
        if (title.Length > 40)
        {
            title = title[..40];
        }

        return $"Bing_{image.StartDate}_{title}.jpg";
    }

    private async Task<Dictionary<string, HomepageMeta>> TryFetchHomepageMetaAsync(string market, CancellationToken cancellationToken)
    {
        Dictionary<string, HomepageMeta> result = new(StringComparer.Ordinal);
        try
        {
            string url = $"https://www.bing.com/?format=json&mkt={Uri.EscapeDataString(market)}";
            using HttpResponseMessage response = await Http.GetAsync(url, cancellationToken).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                return result;
            }

            await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
            CollectHomepageMeta(document.RootElement, result);
        }
        catch
        {
            // Homepage metadata is optional; archive data is enough to continue.
        }

        return result;
    }

    private static void CollectHomepageMeta(JsonElement root, Dictionary<string, HomepageMeta> result)
    {
        if (root.TryGetProperty("MediaContents", out JsonElement media) && media.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in media.EnumerateArray())
            {
                AddHomepageMeta(item, result);
            }
        }

        if (root.TryGetProperty("PreloadMediaContents", out JsonElement preload) && preload.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement item in preload.EnumerateArray())
            {
                AddHomepageMeta(item, result);
            }
        }
    }

    private static void AddHomepageMeta(JsonElement item, Dictionary<string, HomepageMeta> result)
    {
        string startDate = ReadString(item, "Ssd");
        if (string.IsNullOrWhiteSpace(startDate) || !item.TryGetProperty("ImageContent", out JsonElement content))
        {
            return;
        }

        result[startDate] = new HomepageMeta(
            ReadString(content, "Title"),
            ReadString(content, "Copyright"),
            ReadString(content, "Description"));
    }

    private static async Task DownloadFileAsync(string url, string path, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await Http.GetAsync(url, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        await using Stream input = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using FileStream output = File.Create(path);
        await input.CopyToAsync(output, cancellationToken).ConfigureAwait(false);
    }

    private static BitmapImage LoadBitmap(string path)
    {
        BitmapImage bitmap = new();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.UriSource = new Uri(path, UriKind.Absolute);
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    private void CleanupOldWallpapers(string keepPath)
    {
        foreach (string file in Directory.GetFiles(_cacheDirectory, "wallpaper-*.jpg"))
        {
            if (string.Equals(file, keepPath, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            try
            {
                File.Delete(file);
            }
            catch
            {
                // The current desktop wallpaper file can stay locked.
            }
        }
    }

    private static string BuildImageUrl(string urlPath, string urlBase)
    {
        if (!string.IsNullOrWhiteSpace(urlBase))
        {
            return Absolutize($"{urlBase}_UHD.jpg");
        }

        return Absolutize(urlPath.Replace("_1920x1080.jpg", "_UHD.jpg", StringComparison.OrdinalIgnoreCase));
    }

    private static string BuildThumbnailUrl(string urlBase, string urlPath)
    {
        if (!string.IsNullOrWhiteSpace(urlBase))
        {
            return Absolutize($"{urlBase}_400x240.jpg");
        }

        return Absolutize(urlPath);
    }

    private static string Absolutize(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            return path;
        }

        return "https://www.bing.com" + path;
    }

    private string ExtractTitle(string copyright)
    {
        if (string.IsNullOrWhiteSpace(copyright))
        {
            return _localization["FallbackTitle"];
        }

        int index = copyright.IndexOf(" (", StringComparison.Ordinal);
        return index > 0 ? copyright[..index] : copyright;
    }

    private static string ReadString(JsonElement element, string name)
    {
        return element.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? string.Empty
            : string.Empty;
    }

    private static string Sanitize(string value)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        string cleaned = new(value.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray());
        return string.IsNullOrWhiteSpace(cleaned) ? "image" : cleaned.Trim();
    }

    private static HttpClient CreateClient()
    {
        HttpClient client = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) BingWallpaperMelina/1.0");
        return client;
    }

    private sealed record HomepageMeta(string Title, string Copyright, string Description);
}
