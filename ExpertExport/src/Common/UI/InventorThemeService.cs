using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using InventorExport.Core;
using InventorExport.Engines;

namespace InventorExport.UI;

/// <summary>Maps Inventor ThemeManager and ActiveColorScheme values to WPF resources.</summary>
public static class InventorThemeService
{
    private static readonly object Sync = new();
    private static InventorUiAppearance? _appearance;
    private static DispatcherTimer? _refreshTimer;
    private static bool _hooksInstalled;
    private static readonly string CachePath = ApplicationPaths.ThemeCacheFilePath;
    private static readonly string StateLogPath = ApplicationPaths.ThemeStateLogFilePath;

    public static event EventHandler? ThemeChanged;

    public static InventorUiAppearance Appearance
    {
        get
        {
            if (_appearance is null)
            {
                lock (Sync)
                {
                    if (_appearance is null)
                    {
                        _appearance = LoadCachedAppearance();
                        ApplyResources();
                    }
                }
            }
            return _appearance!;
        }
    }

    public static void RefreshIfNeeded()
    {
        var appearance = SystemInventoryService.GetUiAppearance();
        if (SameAppearance(_appearance, appearance)) return;
        Update(appearance, false);
    }

    public static void Refresh()
    {
        Update(SystemInventoryService.GetUiAppearance(), true);
    }

    public static void Apply(Window window)
    {
        if (window is null) throw new ArgumentNullException(nameof(window));
        EnsureRefreshHooks();
        var appearance = Appearance;
        window.FontFamily = new FontFamily(string.IsNullOrWhiteSpace(appearance.FontFamily) ? "Tahoma" : appearance.FontFamily);
        window.FontSize = Math.Max(9, appearance.FontSizePoints * 96d / 72d);
        window.UseLayoutRounding = true;
        window.SnapsToDevicePixels = true;
        TextOptions.SetTextFormattingMode(window, TextFormattingMode.Display);
        if (string.Equals(window.GetType().Name, "ScreenRegionSelectionWindow", StringComparison.OrdinalIgnoreCase))
            return;
        window.Background = GetBrush("EE.WindowBackground");
        window.Foreground = GetBrush("EE.Foreground");
    }

    /// <summary>Builds a testable palette. Runtime colors originate in Inventor APIs; system colors are used only when Inventor is unavailable or High Contrast is active.</summary>
    public static InventorThemePalette CreatePalette(InventorUiAppearance appearance)
    {
        return CreatePalette(appearance, SystemParameters.HighContrast);
    }

    public static InventorThemePalette CreatePalette(InventorUiAppearance appearance, bool highContrast)
    {
        if (appearance is null) throw new ArgumentNullException(nameof(appearance));
        if (highContrast || !appearance.HasInventorColors) return CreateSystemPalette();

        var usesInventorApi = appearance.HasInventorColors;
        var window = appearance.ApplicationBackgroundColor ?? appearance.ScreenColor ?? SystemColors.WindowColor;
        var contrast = Contrast(window);
        var control = appearance.BrowserBackgroundColor ??
                      Mix(window, appearance.TopScreenColor ?? contrast, usesInventorApi ? 0.35 : 0.0);
        var secondary = appearance.BottomScreenColor ?? Mix(window, control, 0.55);
        var header = appearance.TopScreenColor ?? Mix(window, control, 0.45);
        var foreground = appearance.TextColor ?? contrast;
        var muted = Mix(foreground, window, 0.38);
        var accent = appearance.PrimarySelectColor ?? appearance.HighlightColor ?? Mix(window, foreground, 0.55);
        accent = WithAlpha(accent, 255);
        var border = Mix(window, accent, 0.42);
        var success = appearance.JoinPreviewColor ?? appearance.SecondarySelectColor ?? Mix(accent, foreground, 0.22);
        var warning = appearance.CutPreviewColor ?? appearance.TertiarySelectColor ?? Mix(accent, foreground, 0.38);
        var error = appearance.IntersectPreviewColor ?? Mix(accent, Contrast(accent), 0.38);

        return new InventorThemePalette
        {
            UsesInventorApi = usesInventorApi,
            WindowBackground = window,
            ControlBackground = control,
            SecondaryBackground = secondary,
            HeaderBackground = header,
            AlternatingRowBackground = Mix(window, control, 0.55),
            Foreground = foreground,
            MutedForeground = muted,
            Border = border,
            Accent = accent,
            AccentForeground = Contrast(accent),
            Success = success,
            SuccessForeground = Contrast(success),
            SuccessBackground = Mix(window, success, 0.18),
            Warning = warning,
            WarningForeground = Contrast(warning),
            WarningBackground = Mix(window, warning, 0.18),
            Error = error,
            ErrorForeground = Contrast(error),
            ErrorBackground = Mix(window, error, 0.18),
            DisabledBackground = secondary,
            DisabledForeground = muted,
            SelectionOverlay = WithAlpha(accent, 51),
            TooltipBackground = WithAlpha(Mix(window, control, 0.45), 222)
        };
    }

    private static InventorThemePalette CreateSystemPalette()
    {
        return new InventorThemePalette
        {
            UsesInventorApi = false,
            WindowBackground = SystemColors.WindowColor,
            ControlBackground = SystemColors.ControlColor,
            SecondaryBackground = SystemColors.ControlColor,
            HeaderBackground = SystemColors.ControlColor,
            AlternatingRowBackground = SystemColors.ControlColor,
            Foreground = SystemColors.WindowTextColor,
            MutedForeground = SystemColors.GrayTextColor,
            Border = SystemColors.ControlDarkColor,
            Accent = SystemColors.HighlightColor,
            AccentForeground = SystemColors.HighlightTextColor,
            Success = SystemColors.HighlightColor,
            SuccessForeground = SystemColors.HighlightTextColor,
            SuccessBackground = SystemColors.ControlColor,
            Warning = SystemColors.HighlightColor,
            WarningForeground = SystemColors.HighlightTextColor,
            WarningBackground = SystemColors.ControlColor,
            Error = SystemColors.HighlightColor,
            ErrorForeground = SystemColors.HighlightTextColor,
            ErrorBackground = SystemColors.ControlColor,
            DisabledBackground = SystemColors.ControlColor,
            DisabledForeground = SystemColors.GrayTextColor,
            SelectionOverlay = WithAlpha(SystemColors.HighlightColor, 51),
            TooltipBackground = WithAlpha(SystemColors.WindowColor, 222)
        };
    }

    private static void ApplyResources()
    {
        var target = Application.Current?.Resources;
        if (target is null) return;
        var palette = CreatePalette(_appearance ?? new InventorUiAppearance());
        Set(target, "EE.WindowBackground", Freeze(palette.WindowBackground));
        Set(target, "EE.ControlBackground", Freeze(palette.ControlBackground));
        Set(target, "EE.SecondaryBackground", Freeze(palette.SecondaryBackground));
        Set(target, "EE.HeaderBackground", Freeze(palette.HeaderBackground));
        Set(target, "EE.AlternatingRowBackground", Freeze(palette.AlternatingRowBackground));
        Set(target, "EE.Foreground", Freeze(palette.Foreground));
        Set(target, "EE.MutedForeground", Freeze(palette.MutedForeground));
        Set(target, "EE.Border", Freeze(palette.Border));
        Set(target, "EE.Accent", Freeze(palette.Accent));
        Set(target, "EE.AccentForeground", Freeze(palette.AccentForeground));
        Set(target, "EE.Success", Freeze(palette.Success));
        Set(target, "EE.SuccessForeground", Freeze(palette.SuccessForeground));
        Set(target, "EE.SuccessBackground", Freeze(palette.SuccessBackground));
        Set(target, "EE.Warning", Freeze(palette.Warning));
        Set(target, "EE.WarningForeground", Freeze(palette.WarningForeground));
        Set(target, "EE.WarningBackground", Freeze(palette.WarningBackground));
        Set(target, "EE.Error", Freeze(palette.Error));
        Set(target, "EE.ErrorForeground", Freeze(palette.ErrorForeground));
        Set(target, "EE.ErrorBackground", Freeze(palette.ErrorBackground));
        Set(target, "EE.DisabledBackground", Freeze(palette.DisabledBackground));
        Set(target, "EE.DisabledForeground", Freeze(palette.DisabledForeground));
        Set(target, "EE.SelectionOverlay", Freeze(palette.SelectionOverlay));
        Set(target, "EE.TooltipBackground", Freeze(palette.TooltipBackground));
        Set(target, "EE.OverlayBackground", Brushes.Transparent);
    }

    private static void Update(InventorUiAppearance appearance, bool force)
    {
        lock (Sync)
        {
            _appearance = appearance;
            ApplyResources();
        }
        SaveCachedAppearance(appearance);
        WriteStateLog(appearance);
        var application = Application.Current;
        var dispatcher = application?.Dispatcher;
        if (application is not null && dispatcher is not null && !dispatcher.HasShutdownStarted)
        {
            dispatcher.Invoke(() =>
            {
                foreach (Window window in application.Windows.Cast<Window>().ToArray())
                {
                    try { Apply(window); }
                    catch { /* A closing window can disappear during a theme refresh. */ }
                }
            });
        }
        if (force || ThemeChanged is not null) ThemeChanged?.Invoke(null, EventArgs.Empty);
    }

    private static void EnsureRefreshHooks()
    {
        var application = Application.Current;
        if (application is null || _hooksInstalled) return;
        _hooksInstalled = true;
        _refreshTimer = new DispatcherTimer(DispatcherPriority.Background, application.Dispatcher)
        {
            Interval = TimeSpan.FromSeconds(RuntimeLimits.ThemeRefreshSeconds)
        };
        _refreshTimer.Tick += (_, _) =>
        {
            try { RefreshIfNeeded(); }
            catch { /* Cached theme remains usable if COM is temporarily busy. */ }
        };
        _refreshTimer.Start();
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
    }

    private static void OnUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category is not (UserPreferenceCategory.Color or UserPreferenceCategory.General or UserPreferenceCategory.Locale)) return;
        try { RefreshIfNeeded(); }
        catch { /* System preference changes must never crash an add-in window. */ }
    }

    private static bool SameAppearance(InventorUiAppearance? left, InventorUiAppearance? right)
    {
        if (left is null || right is null) return false;
        return string.Equals(left.ThemeName, right.ThemeName, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(left.ColorSchemeName, right.ColorSchemeName, StringComparison.OrdinalIgnoreCase) &&
               string.Equals(left.FontFamily, right.FontFamily, StringComparison.OrdinalIgnoreCase) &&
               left.FontSizePoints.Equals(right.FontSizePoints) &&
               left.ScreenColor == right.ScreenColor &&
               left.TopScreenColor == right.TopScreenColor &&
               left.BottomScreenColor == right.BottomScreenColor &&
               left.ApplicationBackgroundColor == right.ApplicationBackgroundColor &&
               left.BrowserBackgroundColor == right.BrowserBackgroundColor &&
               left.TextColor == right.TextColor &&
               left.PrimarySelectColor == right.PrimarySelectColor &&
               left.HighlightColor == right.HighlightColor &&
               left.SecondarySelectColor == right.SecondarySelectColor &&
               left.TertiarySelectColor == right.TertiarySelectColor &&
               left.JoinPreviewColor == right.JoinPreviewColor &&
               left.CutPreviewColor == right.CutPreviewColor &&
               left.IntersectPreviewColor == right.IntersectPreviewColor;
    }

    private static InventorUiAppearance LoadCachedAppearance()
    {
        try
        {
            if (!File.Exists(CachePath)) return new InventorUiAppearance();
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in File.ReadAllLines(CachePath))
            {
                var split = line.IndexOf('=');
                if (split <= 0) continue;
                values[line.Substring(0, split)] = line.Substring(split + 1);
            }

            var appearance = new InventorUiAppearance();
            if (values.TryGetValue(nameof(InventorUiAppearance.FontFamily), out var font) && !string.IsNullOrWhiteSpace(font))
                appearance.FontFamily = font;
            if (values.TryGetValue(nameof(InventorUiAppearance.FontSizePoints), out var size) &&
                double.TryParse(size, NumberStyles.Float, CultureInfo.InvariantCulture, out var points) && points >= 6 && points <= 24)
                appearance.FontSizePoints = points;
            if (values.TryGetValue(nameof(InventorUiAppearance.LanguageCode), out var language) && !string.IsNullOrWhiteSpace(language))
                appearance.LanguageCode = language;
            if (values.TryGetValue(nameof(InventorUiAppearance.ThemeName), out var theme))
                appearance.ThemeName = theme;
            if (values.TryGetValue(nameof(InventorUiAppearance.ColorSchemeName), out var scheme))
                appearance.ColorSchemeName = scheme;
            appearance.ScreenColor = ReadCachedColor(values, nameof(InventorUiAppearance.ScreenColor));
            appearance.TopScreenColor = ReadCachedColor(values, nameof(InventorUiAppearance.TopScreenColor));
            appearance.BottomScreenColor = ReadCachedColor(values, nameof(InventorUiAppearance.BottomScreenColor));
            appearance.ApplicationBackgroundColor = ReadCachedColor(values, nameof(InventorUiAppearance.ApplicationBackgroundColor));
            appearance.BrowserBackgroundColor = ReadCachedColor(values, nameof(InventorUiAppearance.BrowserBackgroundColor));
            appearance.TextColor = ReadCachedColor(values, nameof(InventorUiAppearance.TextColor));
            appearance.PrimarySelectColor = ReadCachedColor(values, nameof(InventorUiAppearance.PrimarySelectColor));
            appearance.HighlightColor = ReadCachedColor(values, nameof(InventorUiAppearance.HighlightColor));
            appearance.SecondarySelectColor = ReadCachedColor(values, nameof(InventorUiAppearance.SecondarySelectColor));
            appearance.TertiarySelectColor = ReadCachedColor(values, nameof(InventorUiAppearance.TertiarySelectColor));
            appearance.JoinPreviewColor = ReadCachedColor(values, nameof(InventorUiAppearance.JoinPreviewColor));
            appearance.CutPreviewColor = ReadCachedColor(values, nameof(InventorUiAppearance.CutPreviewColor));
            appearance.IntersectPreviewColor = ReadCachedColor(values, nameof(InventorUiAppearance.IntersectPreviewColor));
            return appearance;
        }
        catch
        {
            return new InventorUiAppearance();
        }
    }

    private static void SaveCachedAppearance(InventorUiAppearance appearance)
    {
        try
        {
            var directory = Path.GetDirectoryName(CachePath);
            if (string.IsNullOrEmpty(directory)) return;
            Directory.CreateDirectory(directory);
            File.WriteAllLines(CachePath, new[]
            {
                nameof(InventorUiAppearance.FontFamily) + "=" + appearance.FontFamily,
                nameof(InventorUiAppearance.FontSizePoints) + "=" + appearance.FontSizePoints.ToString(CultureInfo.InvariantCulture),
                nameof(InventorUiAppearance.LanguageCode) + "=" + appearance.LanguageCode,
                nameof(InventorUiAppearance.ThemeName) + "=" + SafeLogValue(appearance.ThemeName),
                nameof(InventorUiAppearance.ColorSchemeName) + "=" + SafeLogValue(appearance.ColorSchemeName),
                nameof(InventorUiAppearance.ScreenColor) + "=" + CachedColor(appearance.ScreenColor),
                nameof(InventorUiAppearance.TopScreenColor) + "=" + CachedColor(appearance.TopScreenColor),
                nameof(InventorUiAppearance.BottomScreenColor) + "=" + CachedColor(appearance.BottomScreenColor),
                nameof(InventorUiAppearance.ApplicationBackgroundColor) + "=" + CachedColor(appearance.ApplicationBackgroundColor),
                nameof(InventorUiAppearance.BrowserBackgroundColor) + "=" + CachedColor(appearance.BrowserBackgroundColor),
                nameof(InventorUiAppearance.TextColor) + "=" + CachedColor(appearance.TextColor),
                nameof(InventorUiAppearance.PrimarySelectColor) + "=" + CachedColor(appearance.PrimarySelectColor),
                nameof(InventorUiAppearance.HighlightColor) + "=" + CachedColor(appearance.HighlightColor),
                nameof(InventorUiAppearance.SecondarySelectColor) + "=" + CachedColor(appearance.SecondarySelectColor),
                nameof(InventorUiAppearance.TertiarySelectColor) + "=" + CachedColor(appearance.TertiarySelectColor),
                nameof(InventorUiAppearance.JoinPreviewColor) + "=" + CachedColor(appearance.JoinPreviewColor),
                nameof(InventorUiAppearance.CutPreviewColor) + "=" + CachedColor(appearance.CutPreviewColor),
                nameof(InventorUiAppearance.IntersectPreviewColor) + "=" + CachedColor(appearance.IntersectPreviewColor)
            });
        }
        catch
        {
            // Theme caching is optional; the live appearance still works without it.
        }
    }

    private static Color? ReadCachedColor(IReadOnlyDictionary<string, string> values, string key)
    {
        if (!values.TryGetValue(key, out var raw) || string.IsNullOrWhiteSpace(raw)) return null;
        var parts = raw.Split(',');
        if (parts.Length == 4 &&
            byte.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var a) &&
            byte.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var r) &&
            byte.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var g) &&
            byte.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var b))
            return Color.FromArgb(a, r, g, b);
        return null;
    }

    private static string CachedColor(Color? color)
    {
        if (color is null) return string.Empty;
        return color.Value.A.ToString(CultureInfo.InvariantCulture) + "," +
               color.Value.R.ToString(CultureInfo.InvariantCulture) + "," +
               color.Value.G.ToString(CultureInfo.InvariantCulture) + "," +
               color.Value.B.ToString(CultureInfo.InvariantCulture);
    }

    private static void WriteStateLog(InventorUiAppearance appearance)
    {
        try
        {
            var directory = Path.GetDirectoryName(StateLogPath);
            if (string.IsNullOrEmpty(directory)) return;
            Directory.CreateDirectory(directory);
            var palette = CreatePalette(appearance);
            var lines = new[]
            {
                "THEME_BEGIN",
                "Timestamp=" + DateTimeOffset.Now.ToString("O", CultureInfo.InvariantCulture),
                "ThemeName=" + SafeLogValue(appearance.ThemeName),
                "ColorSchemeName=" + SafeLogValue(appearance.ColorSchemeName),
                "FontFamily=" + SafeLogValue(appearance.FontFamily),
                "FontSizePoints=" + appearance.FontSizePoints.ToString(CultureInfo.InvariantCulture),
                "UsesInventorApi=" + palette.UsesInventorApi,
                "WindowBackground=" + Hex(palette.WindowBackground),
                "ControlBackground=" + Hex(palette.ControlBackground),
                "Foreground=" + Hex(palette.Foreground),
                "Accent=" + Hex(palette.Accent),
                "Success=" + Hex(palette.Success),
                "Warning=" + Hex(palette.Warning),
                "Error=" + Hex(palette.Error),
                "THEME_END"
            };
            File.AppendAllLines(StateLogPath, lines, new System.Text.UTF8Encoding(false));
        }
        catch
        {
            // Logging is diagnostic only.
        }
    }

    private static string SafeLogValue(string? value) => (value ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ').Replace('=', '_');

    private static string Hex(Color color) => "#" + color.A.ToString("X2") + color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");

    private static Brush GetBrush(string key)
    {
        return Application.Current?.Resources[key] as Brush ?? SystemColors.WindowBrush;
    }

    private static void Set(ResourceDictionary resources, string key, Brush brush)
    {
        resources[key] = brush;
    }

    private static SolidColorBrush Freeze(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static Color Contrast(Color color)
    {
        var darkSurface = Luminance(color) > 150;
        var retain = darkSurface ? 0.25 : 0.75;
        var lift = darkSurface ? 0d : 255d * (1d - retain);
        return Color.FromRgb(
            (byte)Math.Round(color.R * retain + lift),
            (byte)Math.Round(color.G * retain + lift),
            (byte)Math.Round(color.B * retain + lift));
    }

    private static double Luminance(Color color)
    {
        return color.R * 0.2126 + color.G * 0.7152 + color.B * 0.0722;
    }

    private static Color Mix(Color first, Color second, double amount)
    {
        amount = Math.Max(0, Math.Min(1, amount));
        return Color.FromRgb(
            (byte)Math.Round(first.R + (second.R - first.R) * amount),
            (byte)Math.Round(first.G + (second.G - first.G) * amount),
            (byte)Math.Round(first.B + (second.B - first.B) * amount));
    }

    private static Color WithAlpha(Color color, byte alpha)
    {
        return Color.FromArgb(alpha, color.R, color.G, color.B);
    }
}

public sealed class InventorThemePalette
{
    public bool UsesInventorApi { get; set; }
    public Color WindowBackground { get; set; }
    public Color ControlBackground { get; set; }
    public Color SecondaryBackground { get; set; }
    public Color HeaderBackground { get; set; }
    public Color AlternatingRowBackground { get; set; }
    public Color Foreground { get; set; }
    public Color MutedForeground { get; set; }
    public Color Border { get; set; }
    public Color Accent { get; set; }
    public Color AccentForeground { get; set; }
    public Color Success { get; set; }
    public Color SuccessForeground { get; set; }
    public Color SuccessBackground { get; set; }
    public Color Warning { get; set; }
    public Color WarningForeground { get; set; }
    public Color WarningBackground { get; set; }
    public Color Error { get; set; }
    public Color ErrorForeground { get; set; }
    public Color ErrorBackground { get; set; }
    public Color DisabledBackground { get; set; }
    public Color DisabledForeground { get; set; }
    public Color SelectionOverlay { get; set; }
    public Color TooltipBackground { get; set; }
}
