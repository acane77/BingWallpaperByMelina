using System.Globalization;
using System.Runtime.InteropServices;
using BingWallpaperMelina.Models;

namespace BingWallpaperMelina.Services;

public sealed class LocalizationService
{
    private static readonly CultureInfo StartupUiCulture = CultureInfo.CurrentUICulture;

    [DllImport("kernel32.dll")]
    private static extern ushort GetUserDefaultUILanguage();

    private static readonly Dictionary<string, Dictionary<string, string>> Resources = new()
    {
        ["en"] = new Dictionary<string, string>
        {
            ["AppName"] = "Melina Bing Wallpaper",
            ["Home"] = "Home",
            ["Library"] = "Library",
            ["Settings"] = "Settings",
            ["Themes"] = "Themes",
            ["DailyImage"] = "Daily image",
            ["HomeIndex"] = "{0} of {1}",
            ["PreviousImage"] = "Previous",
            ["NextImage"] = "Next",
            ["ApplyWallpaper"] = "Set as wallpaper",
            ["SaveLocal"] = "Save to disk",
            ["SearchWeb"] = "Search the web for details",
            ["General"] = "General",
            ["Language"] = "Language",
            ["LanguageHint"] = "Default follows the system language",
            ["FollowSystem"] = "Follow system",
            ["StartWithWindows"] = "Start with Windows",
            ["StartWithWindowsHint"] = "Open this app automatically after signing in",
            ["HideAppOnBlur"] = "Hide App on Blur",
            ["HideAppOnBlurHint"] = "Hide the window when it loses focus",
            ["DailyRefresh"] = "Daily image refresh",
            ["DailyRefreshHint"] = "Update images when the app opens. If the current wallpaper came from this app, it will switch automatically",
            ["RefreshInterval"] = "Refresh interval (minutes)",
            ["RefreshIntervalHint"] = "Checked only when the app opens",
            ["WallpaperStyle"] = "Wallpaper fit",
            ["WallpaperStyleHint"] = "Used when you set a wallpaper, or when this app's wallpaper is switched automatically",
            ["SwitchWallpaperOnPreview"] = "Switch wallpaper when previewing",
            ["SwitchWallpaperOnPreviewHint"] = "When the current wallpaper was set by this app, previewing an image on any page applies it immediately",
            ["Country"] = "Country or region",
            ["CountryHint"] = "Fetches daily images for the selected region",
            ["RefreshNow"] = "Refresh images now",
            ["About"] = "About",
            ["Version"] = "Version {0}",
            ["Disclaimer"] = "This is not the official Bing app. This app is not affiliated with Microsoft. Bing is a trademark of Microsoft Corporation. Images and related content belong to their respective copyright holders.",
            ["License"] = "MIT License",
            ["TrayOpen"] = "Open",
            ["TrayExit"] = "Exit",
            ["Ready"] = "Ready",
            ["LoadingImage"] = "Loading image...",
            ["LoadFailed"] = "Failed to load: {0}",
            ["StartupOn"] = "Start with Windows is on.",
            ["StartupOff"] = "Start with Windows is off.",
            ["StartupFailed"] = "Failed to change startup setting: {0}",
            ["Fetching"] = "Fetching Bing daily images...",
            ["LoadingCache"] = "Loading cached images...",
            ["NoImages"] = "No images were returned.",
            ["AutoSwitched"] = "Current wallpaper came from this app and was switched automatically.",
            ["UpdatedNoApply"] = "Images updated. The desktop wallpaper was not changed because it was not set by this app.",
            ["RefreshFailed"] = "Refresh failed: {0}",
            ["Applying"] = "Setting wallpaper...",
            ["Applied"] = "Wallpaper updated.",
            ["ApplyFailed"] = "Failed to set wallpaper: {0}",
            ["PreparingSave"] = "Preparing to save...",
            ["SaveCanceled"] = "Save canceled.",
            ["SavedTo"] = "Saved to {0}",
            ["SaveFailed"] = "Save failed: {0}",
            ["SaveDialogTitle"] = "Save image",
            ["SaveDialogFilter"] = "JPEG image (*.jpg)|*.jpg|All files (*.*)|*.*",
            ["StyleFill"] = "Fill",
            ["StyleFit"] = "Fit",
            ["StyleStretch"] = "Stretch",
            ["StyleTile"] = "Tile",
            ["StyleCenter"] = "Center",
            ["StyleSpan"] = "Span",
            ["Country_CN"] = "China (CN)",
            ["Country_HK"] = "Hong Kong (HK)",
            ["Country_TW"] = "Taiwan (TW)",
            ["Country_US"] = "United States (US)",
            ["Country_GB"] = "United Kingdom (GB)",
            ["Country_JP"] = "Japan (JP)",
            ["Country_KR"] = "South Korea (KR)",
            ["Country_DE"] = "Germany (DE)",
            ["Country_FR"] = "France (FR)",
            ["Country_CA"] = "Canada (CA)",
            ["Country_AU"] = "Australia (AU)",
            ["Country_IN"] = "India (IN)",
            ["Country_BR"] = "Brazil (BR)",
            ["Country_IT"] = "Italy (IT)",
            ["Country_ES"] = "Spain (ES)",
            ["Country_RU"] = "Russia (RU)",
            ["Country_NL"] = "Netherlands (NL)",
            ["Country_SE"] = "Sweden (SE)",
            ["Country_NO"] = "Norway (NO)",
            ["Country_DK"] = "Denmark (DK)",
            ["Country_FI"] = "Finland (FI)",
            ["Country_PL"] = "Poland (PL)",
            ["Country_TR"] = "Turkey (TR)",
            ["Country_MX"] = "Mexico (MX)",
            ["Country_NZ"] = "New Zealand (NZ)",
            ["Country_ZA"] = "South Africa (ZA)",
            ["Country_SG"] = "Singapore (SG)",
            ["Country_MY"] = "Malaysia (MY)",
            ["Country_ID"] = "Indonesia (ID)",
            ["Country_TH"] = "Thailand (TH)",
            ["Country_VN"] = "Vietnam (VN)",
            ["Country_PH"] = "Philippines (PH)",
            ["Country_AT"] = "Austria (AT)",
            ["Country_CH"] = "Switzerland (CH)",
            ["Country_BE"] = "Belgium (BE)",
            ["Country_IE"] = "Ireland (IE)",
            ["Country_PT"] = "Portugal (PT)",
            ["FallbackTitle"] = "Bing daily image",
            ["ImageNotDownloaded"] = "The image has not finished downloading.",
            ["WallpaperRegistryFailed"] = "Unable to open the desktop wallpaper registry key.",
            ["WallpaperApplyFailed"] = "Failed to set the desktop wallpaper.",
            ["StartupWriteFailed"] = "Unable to write the startup entry.",
            ["StartupPathFailed"] = "Unable to determine the application path."
        },
        ["zh-Hans"] = new Dictionary<string, string>
        {
            ["AppName"] = "Melina Bing Wallpaper",
            ["Home"] = "主页",
            ["Library"] = "库",
            ["Settings"] = "设置",
            ["Themes"] = "主题",
            ["DailyImage"] = "每日图片",
            ["HomeIndex"] = "第 {0} 个，共 {1} 个",
            ["PreviousImage"] = "上一张",
            ["NextImage"] = "下一张",
            ["ApplyWallpaper"] = "应用为壁纸",
            ["SaveLocal"] = "保存到本地",
            ["SearchWeb"] = "搜索网页以了解详细信息",
            ["General"] = "常规",
            ["Language"] = "语言",
            ["LanguageHint"] = "默认跟随系统语言",
            ["FollowSystem"] = "跟随系统",
            ["StartWithWindows"] = "跟随系统启动",
            ["StartWithWindowsHint"] = "登录 Windows 后自动打开本程序",
            ["HideAppOnBlur"] = "失焦时隐藏应用",
            ["HideAppOnBlurHint"] = "窗口失去焦点时自动隐藏",
            ["DailyRefresh"] = "每日图片刷新",
            ["DailyRefreshHint"] = "打开程序时更新图片。若当前壁纸来自本应用，会自动切换",
            ["RefreshInterval"] = "刷新间隔（分钟）",
            ["RefreshIntervalHint"] = "仅在打开程序时判断是否重新获取图片",
            ["WallpaperStyle"] = "壁纸缩放方式",
            ["WallpaperStyleHint"] = "手动应用，或刷新时自动切换本应用壁纸时生效",
            ["SwitchWallpaperOnPreview"] = "在预览图片时切换壁纸",
            ["SwitchWallpaperOnPreviewHint"] = "仅当当前壁纸由本应用设置时，在任意界面预览图片会立即切换桌面壁纸",
            ["Country"] = "国家或地区",
            ["CountryHint"] = "选择后会重新获取对应地区的每日图片",
            ["RefreshNow"] = "立即刷新图片",
            ["About"] = "关于",
            ["Version"] = "版本 {0}",
            ["Disclaimer"] = "本应用不是官方 Bing 应用。本应用与微软无关。Bing 是微软公司的商标。图片及相关内容的版权归各自权利人所有。",
            ["License"] = "MIT License",
            ["TrayOpen"] = "打开",
            ["TrayExit"] = "退出",
            ["Ready"] = "准备就绪",
            ["LoadingImage"] = "正在加载图片...",
            ["LoadFailed"] = "加载失败：{0}",
            ["StartupOn"] = "已开启跟随系统启动。",
            ["StartupOff"] = "已关闭跟随系统启动。",
            ["StartupFailed"] = "设置开机启动失败：{0}",
            ["Fetching"] = "正在获取 Bing 每日图片...",
            ["LoadingCache"] = "正在加载已缓存图片...",
            ["NoImages"] = "没有获取到图片。",
            ["AutoSwitched"] = "检测到当前壁纸来自本应用，已自动切换。",
            ["UpdatedNoApply"] = "图片已更新。当前桌面壁纸不是本应用设置的，未自动更改。",
            ["RefreshFailed"] = "刷新失败：{0}",
            ["Applying"] = "正在设置壁纸...",
            ["Applied"] = "壁纸已更新。",
            ["ApplyFailed"] = "设置壁纸失败：{0}",
            ["PreparingSave"] = "正在准备保存...",
            ["SaveCanceled"] = "已取消保存。",
            ["SavedTo"] = "已保存到 {0}",
            ["SaveFailed"] = "保存失败：{0}",
            ["SaveDialogTitle"] = "保存图片到本地",
            ["SaveDialogFilter"] = "JPEG 图片 (*.jpg)|*.jpg|所有文件 (*.*)|*.*",
            ["StyleFill"] = "填充",
            ["StyleFit"] = "适应",
            ["StyleStretch"] = "拉伸",
            ["StyleTile"] = "平铺",
            ["StyleCenter"] = "居中",
            ["StyleSpan"] = "跨区",
            ["Country_CN"] = "中国（CN）",
            ["Country_HK"] = "中国香港（HK）",
            ["Country_TW"] = "中国台湾（TW）",
            ["Country_US"] = "美国（US）",
            ["Country_GB"] = "英国（GB）",
            ["Country_JP"] = "日本（JP）",
            ["Country_KR"] = "韩国（KR）",
            ["Country_DE"] = "德国（DE）",
            ["Country_FR"] = "法国（FR）",
            ["Country_CA"] = "加拿大（CA）",
            ["Country_AU"] = "澳大利亚（AU）",
            ["Country_IN"] = "印度（IN）",
            ["Country_BR"] = "巴西（BR）",
            ["Country_IT"] = "意大利（IT）",
            ["Country_ES"] = "西班牙（ES）",
            ["Country_RU"] = "俄罗斯（RU）",
            ["Country_NL"] = "荷兰（NL）",
            ["Country_SE"] = "瑞典（SE）",
            ["Country_NO"] = "挪威（NO）",
            ["Country_DK"] = "丹麦（DK）",
            ["Country_FI"] = "芬兰（FI）",
            ["Country_PL"] = "波兰（PL）",
            ["Country_TR"] = "土耳其（TR）",
            ["Country_MX"] = "墨西哥（MX）",
            ["Country_NZ"] = "新西兰（NZ）",
            ["Country_ZA"] = "南非（ZA）",
            ["Country_SG"] = "新加坡（SG）",
            ["Country_MY"] = "马来西亚（MY）",
            ["Country_ID"] = "印度尼西亚（ID）",
            ["Country_TH"] = "泰国（TH）",
            ["Country_VN"] = "越南（VN）",
            ["Country_PH"] = "菲律宾（PH）",
            ["Country_AT"] = "奥地利（AT）",
            ["Country_CH"] = "瑞士（CH）",
            ["Country_BE"] = "比利时（BE）",
            ["Country_IE"] = "爱尔兰（IE）",
            ["Country_PT"] = "葡萄牙（PT）",
            ["FallbackTitle"] = "Bing 每日图片",
            ["ImageNotDownloaded"] = "图片尚未下载完成。",
            ["WallpaperRegistryFailed"] = "无法打开桌面壁纸注册表项。",
            ["WallpaperApplyFailed"] = "设置桌面壁纸失败。",
            ["StartupWriteFailed"] = "无法写入开机启动项。",
            ["StartupPathFailed"] = "无法确定程序路径。"
        },
        ["ja"] = new Dictionary<string, string>
        {
            ["AppName"] = "Melina Bing Wallpaper",
            ["Home"] = "ホーム",
            ["Library"] = "ライブラリ",
            ["Settings"] = "設定",
            ["Themes"] = "テーマ",
            ["DailyImage"] = "今日の画像",
            ["HomeIndex"] = "{0} / {1}",
            ["PreviousImage"] = "前へ",
            ["NextImage"] = "次へ",
            ["ApplyWallpaper"] = "壁紙に設定",
            ["SaveLocal"] = "保存",
            ["SearchWeb"] = "ウェブで詳細を検索",
            ["General"] = "一般",
            ["Language"] = "言語",
            ["LanguageHint"] = "既定ではシステム言語に従います",
            ["FollowSystem"] = "システムに従う",
            ["StartWithWindows"] = "Windows 起動時に開始",
            ["StartWithWindowsHint"] = "サインイン後にこのアプリを自動で開きます",
            ["HideAppOnBlur"] = "フォーカスを失ったら隠す",
            ["HideAppOnBlurHint"] = "ウィンドウがフォーカスを失ったときに隠します",
            ["DailyRefresh"] = "毎日の画像更新",
            ["DailyRefreshHint"] = "アプリ起動時に画像を更新します。現在の壁紙がこのアプリのものなら自動で切り替えます",
            ["RefreshInterval"] = "更新間隔（分）",
            ["RefreshIntervalHint"] = "アプリを開いたときだけ判定します",
            ["WallpaperStyle"] = "壁紙の表示方法",
            ["WallpaperStyleHint"] = "手動で設定したとき、またはこのアプリの壁紙を自動切替するときに使います",
            ["SwitchWallpaperOnPreview"] = "プレビュー時に壁紙を切り替える",
            ["SwitchWallpaperOnPreviewHint"] = "現在の壁紙がこのアプリで設定されたものである場合、どの画面でも画像をプレビューするとすぐに壁紙を切り替えます",
            ["Country"] = "国または地域",
            ["CountryHint"] = "選択した地域の今日の画像を取得します",
            ["RefreshNow"] = "今すぐ画像を更新",
            ["About"] = "このアプリについて",
            ["Version"] = "バージョン {0}",
            ["Disclaimer"] = "このアプリは公式の Bing アプリではありません。本アプリは Microsoft とは関係ありません。Bing は Microsoft Corporation の商標です。画像および関連コンテンツの著作権は各権利者に帰属します。",
            ["License"] = "MIT License",
            ["TrayOpen"] = "開く",
            ["TrayExit"] = "終了",
            ["Ready"] = "準備完了",
            ["LoadingImage"] = "画像を読み込み中...",
            ["LoadFailed"] = "読み込みに失敗しました: {0}",
            ["StartupOn"] = "Windows 起動時の開始をオンにしました。",
            ["StartupOff"] = "Windows 起動時の開始をオフにしました。",
            ["StartupFailed"] = "スタートアップ設定に失敗しました: {0}",
            ["Fetching"] = "Bing の今日の画像を取得中...",
            ["LoadingCache"] = "キャッシュした画像を読み込み中...",
            ["NoImages"] = "画像を取得できませんでした。",
            ["AutoSwitched"] = "現在の壁紙はこのアプリのものだったため、自動で切り替えました。",
            ["UpdatedNoApply"] = "画像を更新しました。デスクトップ壁紙はこのアプリが設定したものではないため変更していません。",
            ["RefreshFailed"] = "更新に失敗しました: {0}",
            ["Applying"] = "壁紙を設定中...",
            ["Applied"] = "壁紙を更新しました。",
            ["ApplyFailed"] = "壁紙の設定に失敗しました: {0}",
            ["PreparingSave"] = "保存の準備中...",
            ["SaveCanceled"] = "保存をキャンセルしました。",
            ["SavedTo"] = "{0} に保存しました",
            ["SaveFailed"] = "保存に失敗しました: {0}",
            ["SaveDialogTitle"] = "画像を保存",
            ["SaveDialogFilter"] = "JPEG 画像 (*.jpg)|*.jpg|すべてのファイル (*.*)|*.*",
            ["StyleFill"] = "フィル",
            ["StyleFit"] = "フィット",
            ["StyleStretch"] = "ストレッチ",
            ["StyleTile"] = "タイル",
            ["StyleCenter"] = "中央",
            ["StyleSpan"] = "スパン",
            ["Country_CN"] = "中国 (CN)",
            ["Country_HK"] = "香港 (HK)",
            ["Country_TW"] = "台湾 (TW)",
            ["Country_US"] = "アメリカ (US)",
            ["Country_GB"] = "イギリス (GB)",
            ["Country_JP"] = "日本 (JP)",
            ["Country_KR"] = "韓国 (KR)",
            ["Country_DE"] = "ドイツ (DE)",
            ["Country_FR"] = "フランス (FR)",
            ["Country_CA"] = "カナダ (CA)",
            ["Country_AU"] = "オーストラリア (AU)",
            ["Country_IN"] = "インド (IN)",
            ["Country_BR"] = "ブラジル (BR)",
            ["Country_IT"] = "イタリア (IT)",
            ["Country_ES"] = "スペイン (ES)",
            ["Country_RU"] = "ロシア (RU)",
            ["Country_NL"] = "オランダ (NL)",
            ["Country_SE"] = "スウェーデン (SE)",
            ["Country_NO"] = "ノルウェー (NO)",
            ["Country_DK"] = "デンマーク (DK)",
            ["Country_FI"] = "フィンランド (FI)",
            ["Country_PL"] = "ポーランド (PL)",
            ["Country_TR"] = "トルコ (TR)",
            ["Country_MX"] = "メキシコ (MX)",
            ["Country_NZ"] = "ニュージーランド (NZ)",
            ["Country_ZA"] = "南アフリカ (ZA)",
            ["Country_SG"] = "シンガポール (SG)",
            ["Country_MY"] = "マレーシア (MY)",
            ["Country_ID"] = "インドネシア (ID)",
            ["Country_TH"] = "タイ (TH)",
            ["Country_VN"] = "ベトナム (VN)",
            ["Country_PH"] = "フィリピン (PH)",
            ["Country_AT"] = "オーストリア (AT)",
            ["Country_CH"] = "スイス (CH)",
            ["Country_BE"] = "ベルギー (BE)",
            ["Country_IE"] = "アイルランド (IE)",
            ["Country_PT"] = "ポルトガル (PT)",
            ["FallbackTitle"] = "Bing の今日の画像",
            ["ImageNotDownloaded"] = "画像のダウンロードが完了していません。",
            ["WallpaperRegistryFailed"] = "デスクトップ壁紙のレジストリキーを開けません。",
            ["WallpaperApplyFailed"] = "デスクトップ壁紙の設定に失敗しました。",
            ["StartupWriteFailed"] = "スタートアップ項目を書き込めません。",
            ["StartupPathFailed"] = "アプリのパスを特定できません。"
        }
    };

    public AppLanguage SelectedLanguage { get; private set; } = AppLanguage.System;

    public string ResolvedLanguage { get; private set; } = "en";

    public CultureInfo Culture { get; private set; } = CultureInfo.GetCultureInfo("en-US");

    public event EventHandler? LanguageChanged;

    public string this[string key] => Get(key);

    public string Get(string key)
    {
        if (Resources[ResolvedLanguage].TryGetValue(key, out string? value))
        {
            return value;
        }

        return Resources["en"].TryGetValue(key, out string? fallback) ? fallback : key;
    }

    public string Format(string key, params object[] args) => string.Format(Culture, Get(key), args);

    public void Apply(AppLanguage language)
    {
        SelectedLanguage = language;
        ResolvedLanguage = Resolve(language);
        Culture = ResolvedLanguage switch
        {
            "zh-Hans" => CultureInfo.GetCultureInfo("zh-CN"),
            "ja" => CultureInfo.GetCultureInfo("ja-JP"),
            _ => CultureInfo.GetCultureInfo("en-US")
        };

        CultureInfo.CurrentCulture = Culture;
        CultureInfo.CurrentUICulture = Culture;
        CultureInfo.DefaultThreadCurrentCulture = Culture;
        CultureInfo.DefaultThreadCurrentUICulture = Culture;
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    public static AppLanguage Parse(string? value)
    {
        return Enum.TryParse(value, ignoreCase: true, out AppLanguage language)
            ? language
            : AppLanguage.System;
    }

    private static string Resolve(AppLanguage language)
    {
        if (language == AppLanguage.En)
        {
            return "en";
        }

        if (language == AppLanguage.ZhHans)
        {
            return "zh-Hans";
        }

        if (language == AppLanguage.Ja)
        {
            return "ja";
        }

        CultureInfo systemLanguage = GetSystemLanguage();
        if (systemLanguage.TwoLetterISOLanguageName.Equals("zh", StringComparison.OrdinalIgnoreCase))
        {
            return "zh-Hans";
        }

        if (systemLanguage.TwoLetterISOLanguageName.Equals("ja", StringComparison.OrdinalIgnoreCase))
        {
            return "ja";
        }

        return "en";
    }

    private static CultureInfo GetSystemLanguage()
    {
        try
        {
            return new CultureInfo(GetUserDefaultUILanguage());
        }
        catch (CultureNotFoundException)
        {
            return StartupUiCulture;
        }
    }
}
