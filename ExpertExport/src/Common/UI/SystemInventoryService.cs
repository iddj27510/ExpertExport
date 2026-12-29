using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using InventorExport.Engines;
using Microsoft.Win32;

namespace InventorExport.UI;

public sealed class InventorUiAppearance
{
    public string FontFamily { get; set; } = "Tahoma";
    public double FontSizePoints { get; set; } = 8;
    public string LanguageCode { get; set; } = "en-US";
    public string ThemeName { get; set; } = string.Empty;
    public string ColorSchemeName { get; set; } = string.Empty;
    public Color? ScreenColor { get; set; }
    public Color? TopScreenColor { get; set; }
    public Color? BottomScreenColor { get; set; }
    public Color? ApplicationBackgroundColor { get; set; }
    public Color? BrowserBackgroundColor { get; set; }
    public Color? TextColor { get; set; }
    public Color? PrimarySelectColor { get; set; }
    public Color? HighlightColor { get; set; }
    public Color? SecondarySelectColor { get; set; }
    public Color? TertiarySelectColor { get; set; }
    public Color? JoinPreviewColor { get; set; }
    public Color? CutPreviewColor { get; set; }
    public Color? IntersectPreviewColor { get; set; }
    public bool HasInventorColors => ApplicationBackgroundColor.HasValue || BrowserBackgroundColor.HasValue ||
                                      TextColor.HasValue || ScreenColor.HasValue || PrimarySelectColor.HasValue;
    public bool IsDark
    {
        get
        {
            var color = ApplicationBackgroundColor ?? ScreenColor ?? SystemColors.WindowColor;
            return color.R * 0.2126 + color.G * 0.7152 + color.B * 0.0722 < 128;
        }
    }
}

public static class SystemInventoryService
{
    public sealed class SystemInventorySnapshot
    {
        public string Report { get; set; } = string.Empty;
        public IReadOnlyList<InventoryColorItem> Colors { get; set; } = Array.Empty<InventoryColorItem>();
    }
    public sealed class InventoryColorItem
    {
        public string Name { get; set; } = string.Empty;
        public string Argb { get; set; } = string.Empty;
        public string Rgb { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Brush Swatch { get; set; } = Brushes.Transparent;
    }

    public static string BuildReport() => BuildSnapshot().Report;

    public static SystemInventorySnapshot BuildSnapshot()
    {
        var colors = BuildColorRows();
        return new SystemInventorySnapshot
        {
            Report = BuildReport(colors),
            Colors = colors
        };
    }

    private static string BuildReport(IReadOnlyList<InventoryColorItem> colors)
    {
        var builder = new StringBuilder();
        AppendHeader(builder, ProductInfo.DisplayName.ToUpperInvariant() + " - SYSTEM INFORMATION");
        AppendLine(builder, "Generated UTC: " + DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
        AppendLine(builder, "Privacy: LOCAL DIAGNOSTIC ONLY. This report is not uploaded automatically.");
        AppendLine(builder, "Review local diagnostics before public sharing.");

        AppendHeader(builder, "EXPERT EXPORT");
        AppendAssembly(builder);
        AppendInstallation(builder);
        AppendSystemDetection(builder);
        var entitlements = new InventorExport.Core.EntitlementService();
        AppendLine(builder, entitlements.GetSupportSummary());
        AppendLine(builder, TranslatorCapabilityService.Current.GetReport());

        AppendHeader(builder, "AUTODESK INVENTOR HOST");
        AppendInventorProcess(builder);
        AppendInventorCom(builder);
        AppendInventorOptions(builder);

        AppendHeader(builder, "WINDOWS AND PERFORMANCE");
        AppendWindows(builder);
        AppendHardware(builder);

        AppendHeader(builder, "DISPLAY, DPI AND ACCESSIBILITY");
        AppendDisplay(builder);
        AppendAccessibility(builder);

        AppendHeader(builder, "AUTODESK UI APPEARANCE");
        AppendInventorFontSummary(builder);
        AppendTheme(builder);
        AppendFonts(builder);
        AppendColors(builder, colors);

        AppendHeader(builder, "REGIONAL SETTINGS");
        AppendRegion(builder);

        AppendHeader(builder, ".NET AND RUNTIMES");
        AppendDotNet(builder);

        AppendHeader(builder, "NOTES");
        AppendLine(builder, "The Inventor license category is derived from Application.Caption when available.");
        AppendLine(builder, "Inventor language comes from Application.LanguageCode and Application.LanguageName and is used for translation selection.");
        AppendLine(builder, "Automatic UI theming uses ActiveTheme, ActiveColorScheme, Inventor font, DPI and High Contrast values.");
        AppendLine(builder, "Exact rendered Inventor control metrics and colors require UI Automation or an approved screenshot.");
        AppendLine(builder, "Build success is not runtime compatibility proof. Runtime evidence must be tied to the deployed DLL hash.");
        return builder.ToString();
    }

    public static InventorUiAppearance GetUiAppearance()
    {
        var appearance = new InventorUiAppearance();
        object? inventor = null;
        object? generalOptions = null;
        object? theme = null;
        object? scheme = null;
        object? themeManager = null;
        try
        {
            inventor = GetActiveInventor();
            generalOptions = GetComMember(inventor, "GeneralOptions");
            if (generalOptions is not null)
            {
                appearance.FontFamily = FormatComValue(GetComMember(generalOptions, "TextAppearance"));
                if (string.IsNullOrWhiteSpace(appearance.FontFamily) || appearance.FontFamily == "Not set / not exposed")
                    appearance.FontFamily = "Tahoma";
                var size = GetComMember(generalOptions, "TextSize");
                if (size is not null && double.TryParse(Convert.ToString(size, CultureInfo.InvariantCulture), out var points) && points >= 6 && points <= 24)
                    appearance.FontSizePoints = points;
            }
            appearance.LanguageCode = FormatComValue(GetComMember(inventor, "LanguageCode"));
            if (string.IsNullOrWhiteSpace(appearance.LanguageCode) || appearance.LanguageCode == "Not set / not exposed")
                appearance.LanguageCode = "en-US";
            try
            {
                themeManager = GetComMember(inventor, "ThemeManager");
                theme = GetComMember(themeManager, "ActiveTheme");
                if (theme is not null) appearance.ThemeName = FormatComValue(GetComMember(theme, "Name"));
            }
            catch
            {
                // Theme name is optional.
            }
            try
            {
                themeManager = GetComMember(inventor, "ThemeManager");
                if (themeManager is not null)
                {
                    appearance.ApplicationBackgroundColor = ReadComColorAndRelease(GetComMember(themeManager, "GetComponentThemeColor", "ApplicationFrame.BackgroundColor"));
                    appearance.BrowserBackgroundColor = ReadComColorAndRelease(GetComMember(themeManager, "GetComponentThemeColor", "BrowserPane.BackgroundColor"));
                    appearance.TextColor = ReadComColorAndRelease(GetComMember(themeManager, "GetComponentThemeColor", "BrowserPane._TextColor"));
                }
            }
            catch
            {
                // ActiveColorScheme below remains available on older supported versions.
            }
            try
            {
                scheme = GetComMember(inventor, "ActiveColorScheme");
                if (scheme is not null)
                {
                    appearance.ColorSchemeName = FormatComValue(GetComMember(scheme, "Name"));
                    appearance.ScreenColor = ReadComColorAndRelease(GetComMember(scheme, "ScreenColor"));
                    appearance.TopScreenColor = ReadComColorAndRelease(GetComMember(scheme, "TopScreenColor"));
                    appearance.BottomScreenColor = ReadComColorAndRelease(GetComMember(scheme, "BottomScreenColor"));
                    appearance.PrimarySelectColor = ReadComColorAndRelease(GetComMember(scheme, "PrimarySelectColor"));
                    appearance.HighlightColor = ReadComColorAndRelease(GetComMember(scheme, "HighlightColor"));
                    appearance.SecondarySelectColor = ReadComColorAndRelease(GetComMember(scheme, "SecondarySelectColor"));
                    appearance.TertiarySelectColor = ReadComColorAndRelease(GetComMember(scheme, "TertiarySelectColor"));
                    appearance.JoinPreviewColor = ReadComColorAndRelease(GetComMember(scheme, "JoinPreviewColor"));
                    appearance.CutPreviewColor = ReadComColorAndRelease(GetComMember(scheme, "CutPreviewColor"));
                    appearance.IntersectPreviewColor = ReadComColorAndRelease(GetComMember(scheme, "IntersectPreviewColor"));
                }
            }
            catch
            {
                // ThemeManager colors and system fallback remain usable.
            }
        }
        catch
        {
            // Windows colors remain usable when Inventor COM is unavailable.
        }
        finally
        {
            if (themeManager is not null) ReleaseComObject(themeManager);
            if (scheme is not null) ReleaseComObject(scheme);
            if (theme is not null) ReleaseComObject(theme);
            if (generalOptions is not null) ReleaseComObject(generalOptions);
            if (inventor is not null) ReleaseComObject(inventor);
        }
        return appearance;
    }

    private static Color? ReadComColorAndRelease(object? value)
    {
        try
        {
            return ReadComColor(value);
        }
        finally
        {
            if (value is not null) ReleaseComObject(value);
        }
    }

    private static Color? ReadComColor(object? value)
    {
        if (value is null) return null;
        try
        {
            var red = Convert.ToInt32(GetComMember(value, "Red"), CultureInfo.InvariantCulture);
            var green = Convert.ToInt32(GetComMember(value, "Green"), CultureInfo.InvariantCulture);
            var blue = Convert.ToInt32(GetComMember(value, "Blue"), CultureInfo.InvariantCulture);
            var opacity = Convert.ToDouble(GetComMember(value, "Opacity") ?? 1d, CultureInfo.InvariantCulture);
            var alpha = (byte)Math.Max(0, Math.Min(255, Math.Round(opacity * 255d)));
            return Color.FromArgb(alpha, (byte)red, (byte)green, (byte)blue);
        }
        catch
        {
            return null;
        }
    }

    public static IReadOnlyList<InventoryColorItem> BuildColorRows()
    {
        var rows = new List<InventoryColorItem>();
        foreach (var property in typeof(SystemColors).GetProperties(BindingFlags.Public | BindingFlags.Static)
                     .Where(property => property.PropertyType == typeof(Color))
                     .OrderBy(property => property.Name, StringComparer.OrdinalIgnoreCase))
        {
            var color = (Color)property.GetValue(null, null)!;
            rows.Add(new InventoryColorItem
            {
                Name = property.Name,
                Argb = ToHex(color),
                Rgb = $"R={color.R}, G={color.G}, B={color.B}, A={color.A}",
                Source = "WPF SystemColors",
                Description = "Windows system color; changes with the active theme and High Contrast.",
                Swatch = CreateSwatch(color)
            });
        }

        using var accentKey = Registry.CurrentUser.OpenSubKey(
            @"Software\Microsoft\Windows\CurrentVersion\Explorer\Accent");
        var accent = ReadRegistryValue(accentKey, "AccentColor");
        if (accent is int accentValue)
        {
            var raw = unchecked((uint)accentValue);
            var color = Color.FromArgb((byte)(raw >> 24), (byte)(raw >> 16), (byte)(raw >> 8), (byte)raw);
            rows.Add(new InventoryColorItem
            {
                Name = "Windows Accent",
                Argb = ToHex(color),
                Rgb = $"R={color.R}, G={color.G}, B={color.B}, A={color.A}",
                Source = "Windows Personalization registry",
                Description = "Current Windows accent color, stored as ABGR by the registry.",
                Swatch = CreateSwatch(color)
            });
        }

        AppendInventorColors(rows);
        return rows;
    }

    private static void AppendAssembly(StringBuilder builder)
    {
        var assembly = typeof(SystemInventoryService).Assembly;
        var file = FileVersionInfo.GetVersionInfo(assembly.Location);
        AppendLine(builder, "Product: " + ProductInfo.DisplayName);
        AppendLine(builder, "Product URL: " + ProductInfo.ProductUrl);
        AppendLine(builder, "Support: " + ProductInfo.SupportEmail);
        AppendLine(builder, "Assembly version: " + assembly.GetName().Version);
        AppendLine(builder, "File version: " + file.FileVersion);
        AppendLine(builder, "Product version: " + file.ProductVersion);
        AppendLine(builder, "Target framework: " + GetTargetFrameworkName());
        AppendLine(builder, "Runtime: " + RuntimeInformation.FrameworkDescription);
        AppendLine(builder, "Process architecture: " + RuntimeInformation.ProcessArchitecture);
        AppendLine(builder, "OS architecture: " + RuntimeInformation.OSArchitecture);
        AppendLine(builder, "UI DLL SHA256: " + ComputeSha256(assembly.Location));
    }

    private static void AppendInstallation(StringBuilder builder)
    {
        AppendLine(builder, "Installer type: " + (IsRunningFromInstallLocation() ? "MSI/EXE or deployed add-in" : "Development/manual"));
    }

    private static void AppendSystemDetection(StringBuilder builder)
    {
        foreach (var line in SystemDetectionService.Current.GetReportLines())
            AppendLine(builder, line);
    }

    private static void AppendInventorProcess(StringBuilder builder)
    {
        try
        {
            using var process = Process.GetCurrentProcess();
            var path = process.MainModule?.FileName;
            if (string.IsNullOrWhiteSpace(path)) return;
            var info = FileVersionInfo.GetVersionInfo(path);
            AppendLine(builder, "Product name: " + info.ProductName);
            AppendLine(builder, "File version / build: " + info.FileVersion);
        }
        catch (Exception ex)
        {
            AppendLine(builder, "Inventor process information: UNAVAILABLE (" + ex.GetType().Name + ")");
        }
    }

    private static void AppendInventorCom(StringBuilder builder)
    {
        object? inventor = null;
        try
        {
            inventor = GetActiveInventor();
            var caption = GetComMember(inventor, "Caption");
            AppendLine(builder, "License category: " + ExtractLicenseCategory(caption));
            AppendComValue(builder, "Language code", inventor, "LanguageCode");
            AppendComValue(builder, "Language name", inventor, "LanguageName");

            object? softwareVersion = null;
            try
            {
                softwareVersion = GetComMember(inventor, "SoftwareVersion");
                if (softwareVersion is null)
                {
                    AppendLine(builder, "SoftwareVersion object: UNAVAILABLE");
                }
                else
                {
                    AppendComValue(builder, "Software display name", softwareVersion, "DisplayName");
                    AppendComValue(builder, "Software display version", softwareVersion, "DisplayVersion");
                    AppendComValue(builder, "Software build identifier", softwareVersion, "BuildIdentifier");
                    AppendComValue(builder, "Software VersionInfo", softwareVersion, "VersionInfoLabel");
                    var edition = GetComMember(softwareVersion, "ProductEdition");
                    AppendLine(builder, "Software product edition: " + DescribeProductEdition(edition) + " (raw=" + FormatComValue(edition) + ")");
                    AppendComValue(builder, "Software is 64-bit", softwareVersion, "Is64BitVersion");
                    AppendComValue(builder, "Software major", softwareVersion, "Major");
                    AppendComValue(builder, "Software minor", softwareVersion, "Minor");
                    AppendComValue(builder, "Software service pack", softwareVersion, "ServicePack");
                    AppendComValue(builder, "Software beta version", softwareVersion, "BetaVersion");
                }
            }
            catch (Exception ex)
            {
                AppendLine(builder, "SoftwareVersion metadata: UNAVAILABLE (" + ex.GetType().Name + ")");
            }
            finally
            {
                if (softwareVersion is not null) ReleaseComObject(softwareVersion);
            }

            object? documents = null;
            try
            {
                documents = GetComMember(inventor, "Documents");
                var countObject = documents is null ? null : GetComMember(documents, "Count");
                var count = countObject is null ? 0 : Convert.ToInt32(countObject, CultureInfo.InvariantCulture);
                AppendLine(builder, "Open document count: " + count.ToString(CultureInfo.InvariantCulture));
            }
            catch (Exception ex)
            {
                AppendLine(builder, "Open document count: UNAVAILABLE (" + ex.GetType().Name + ")");
            }
            finally
            {
                if (documents is not null) ReleaseComObject(documents);
            }
        }
        catch (Exception ex)
        {
            AppendLine(builder, "Active Inventor COM metadata: UNAVAILABLE (" + ex.GetType().Name + ")");
        }
        finally
        {
            if (inventor is not null) ReleaseComObject(inventor);
        }
    }

    private static void AppendInventorOptions(StringBuilder builder)
    {
        var appearance = GetUiAppearance();
        AppendLine(builder, "Active theme: " + (string.IsNullOrWhiteSpace(appearance.ThemeName) ? "Not exposed" : appearance.ThemeName));
        AppendLine(builder, "Active color scheme: " + (string.IsNullOrWhiteSpace(appearance.ColorSchemeName) ? "Not exposed" : appearance.ColorSchemeName));
    }









    private static object? GetActiveInventor()
    {
        var inventorType = Type.GetTypeFromProgID("Inventor.Application")
            ?? throw new InvalidOperationException("Inventor.Application ProgID is not registered.");
        var classId = inventorType.GUID;
        GetActiveObject(ref classId, IntPtr.Zero, out var inventor);
        return inventor;
    }

    private static void AppendComValue(StringBuilder builder, string label, object? target, string member)
    {
        try
        {
            AppendLine(builder, label + ": " + FormatComValue(GetComMember(target, member)));
        }
        catch (Exception ex)
        {
            AppendLine(builder, label + ": UNAVAILABLE (" + ex.GetType().Name + ")");
        }
    }



    private static object? GetComMember(object? target, string member, params object[] arguments)
    {
        if (target is null) return null;
        return target.GetType().InvokeMember(member,
            BindingFlags.GetProperty | BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance,
            null, target, arguments, CultureInfo.InvariantCulture);
    }

    private static string FormatComValue(object? value)
    {
        if (value is null) return "Not set / not exposed";
        var text = Convert.ToString(value, CultureInfo.InvariantCulture);
        return string.IsNullOrWhiteSpace(text) ? "Not set / not exposed" : text;
    }

    private static void AppendInventorColors(List<InventoryColorItem> rows)
    {
        object? inventor = null;
        object? scheme = null;
        try
        {
            inventor = GetActiveInventor();
            scheme = GetComMember(inventor, "ActiveColorScheme");
            if (scheme is null) return;

            foreach (var property in InventorColorProperties)
            {
                object? color = null;
                try
                {
                    color = GetComMember(scheme, property);
                    if (color is null) continue;
                    var red = Convert.ToInt32(GetComMember(color, "Red"), CultureInfo.InvariantCulture);
                    var green = Convert.ToInt32(GetComMember(color, "Green"), CultureInfo.InvariantCulture);
                    var blue = Convert.ToInt32(GetComMember(color, "Blue"), CultureInfo.InvariantCulture);
                    var opacity = Convert.ToDouble(GetComMember(color, "Opacity") ?? 1d, CultureInfo.InvariantCulture);
                    var alpha = (byte)Math.Max(0, Math.Min(255, Math.Round(opacity * 255d)));
                    var value = Color.FromArgb(alpha, (byte)red, (byte)green, (byte)blue);
                    rows.Add(new InventoryColorItem
                    {
                        Name = "Inventor." + property,
                        Argb = ToHex(value),
                        Rgb = $"R={value.R}, G={value.G}, B={value.B}, A={value.A}",
                        Source = "Inventor ActiveColorScheme",
                        Description = "Active Inventor color scheme property: " + property + ".",
                        Swatch = CreateSwatch(value)
                    });
                }
                catch
                {
                    // Keep the remaining colors when one COM property is unavailable.
                }
                finally
                {
                    if (color is not null) ReleaseComObject(color);
                }
            }
            AppendThemeManagerColors(rows, inventor);
        }
        catch
        {
            // Windows colors remain useful when Inventor COM is unavailable.
        }
        finally
        {
            if (scheme is not null) ReleaseComObject(scheme);
            if (inventor is not null) ReleaseComObject(inventor);
        }
    }

    private static void AppendThemeManagerColors(List<InventoryColorItem> rows, object? inventor)
    {
        object? themeManager = null;
        try
        {
            themeManager = GetComMember(inventor, "ThemeManager");
            if (themeManager is null) return;
            foreach (var component in new[]
                     {
                         "ApplicationFrame.BackgroundColor",
                         "BrowserPane.BackgroundColor",
                         "BrowserPane._TextColor"
                     })
            {
                object? color = null;
                try
                {
                    color = GetComMember(themeManager, "GetComponentThemeColor", component);
                    var value = ReadComColor(color);
                    if (value is null) continue;
                    rows.Add(new InventoryColorItem
                    {
                        Name = "Inventor.ThemeManager." + component,
                        Argb = ToHex(value.Value),
                        Rgb = $"R={value.Value.R}, G={value.Value.G}, B={value.Value.B}, A={value.Value.A}",
                        Source = "Inventor ThemeManager",
                        Description = "Active Inventor theme component color: " + component + ".",
                        Swatch = CreateSwatch(value.Value)
                    });
                }
                catch
                {
                    // Keep the remaining component colors when one is unavailable.
                }
                finally
                {
                    if (color is not null) ReleaseComObject(color);
                }
            }
        }
        catch
        {
            // ThemeManager is optional on older supported versions.
        }
        finally
        {
            if (themeManager is not null) ReleaseComObject(themeManager);
        }
    }

    private static readonly string[] InventorColorProperties =
    {
        "ScreenColor", "TopScreenColor", "BottomScreenColor", "PrimarySelectColor",
        "ScreenColor2D", "TopScreenColor2D", "BottomScreenColor2D", "HighlightColor",
        "HighlightColor2D", "PrimarySelectColor2D", "SecondarySelectColor",
        "TertiarySelectColor", "CutPreviewColor", "IntersectPreviewColor",
        "JoinPreviewColor", "DimensionColor", "GripHighlightingColor", "DOFFixedColor",
        "DOFFreeColor"
    };

    private static void AppendWindows(StringBuilder builder)
    {
        AppendLine(builder, "OS description: " + RuntimeInformation.OSDescription);
        AppendLine(builder, "64-bit OS: " + Environment.Is64BitOperatingSystem.ToString(CultureInfo.InvariantCulture));

        using var currentVersion = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
        AppendLine(builder, "Windows display version: " + FormatRegistryValue(ReadRegistryValue(currentVersion, "DisplayVersion")));
        AppendLine(builder, "Windows current build: " + FormatRegistryValue(ReadRegistryValue(currentVersion, "CurrentBuild")));
        AppendLine(builder, "Windows UBR: " + FormatRegistryValue(ReadRegistryValue(currentVersion, "UBR")));
        AppendLine(builder, "Windows edition ID: " + FormatRegistryValue(ReadRegistryValue(currentVersion, "EditionID")));
    }

    private static void AppendHardware(StringBuilder builder)
    {
        AppendLine(builder, "Logical processors: " + Environment.ProcessorCount.ToString(CultureInfo.InvariantCulture));
        using var cpu = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
        AppendLine(builder, "CPU: " + FormatRegistryValue(ReadRegistryValue(cpu, "ProcessorNameString")));

        var gpuNames = new List<string>();
        try
        {
            using var video = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Video");
            if (video is not null)
            {
                foreach (var guid in video.GetSubKeyNames())
                {
                    using var adapter = video.OpenSubKey(guid);
                    using var instance = adapter?.OpenSubKey("0000");
                    var description = ReadRegistryValue(instance, "DriverDesc") as string;
                    var driverVersion = ReadRegistryValue(instance, "DriverVersion") as string;
                    if (string.IsNullOrWhiteSpace(description)) continue;
                    gpuNames.Add(string.IsNullOrWhiteSpace(driverVersion)
                        ? description!
                        : description + " | driver=" + driverVersion);
                }
            }
        }
        catch (Exception ex)
        {
            AppendLine(builder, "GPU information unavailable: " + ex.GetType().Name);
        }
        if (gpuNames.Count == 0) AppendLine(builder, "GPU: Not exposed by the local registry");
        else foreach (var gpu in gpuNames.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(name => name, StringComparer.OrdinalIgnoreCase))
            AppendLine(builder, "GPU: " + gpu);

        try
        {
            var status = new MemoryStatusEx { dwLength = (uint)Marshal.SizeOf<MemoryStatusEx>() };
            if (GlobalMemoryStatusEx(status))
            {
                AppendLine(builder, "Total RAM GiB: " + Math.Round(status.ullTotalPhys / 1073741824d, 2).ToString(CultureInfo.InvariantCulture));
                AppendLine(builder, "Memory load percent: " + status.dwMemoryLoad.ToString(CultureInfo.InvariantCulture));
            }
        }
        catch (Exception ex)
        {
            AppendLine(builder, "Memory information unavailable: " + ex.GetType().Name);
        }

        try
        {
            var root = Path.GetPathRoot(Environment.SystemDirectory);
            if (!string.IsNullOrWhiteSpace(root))
            {
                var drive = new DriveInfo(root);
                AppendLine(builder, "System drive free GiB: " + Math.Round(drive.AvailableFreeSpace / 1073741824d, 2).ToString(CultureInfo.InvariantCulture));
            }
        }
        catch (Exception ex)
        {
            AppendLine(builder, "System drive information unavailable: " + ex.GetType().Name);
        }
    }

    private static void AppendDisplay(StringBuilder builder)
    {
        AppendLine(builder, "Primary screen: " + SystemParameters.PrimaryScreenWidth + " x " + SystemParameters.PrimaryScreenHeight);
        AppendLine(builder, "Work area: " + SystemParameters.WorkArea);
        AppendLine(builder, "Virtual screen left: " + SystemParameters.VirtualScreenLeft);
        AppendLine(builder, "Virtual screen top: " + SystemParameters.VirtualScreenTop);
        AppendLine(builder, "Virtual screen width: " + SystemParameters.VirtualScreenWidth);
        AppendLine(builder, "Virtual screen height: " + SystemParameters.VirtualScreenHeight);

        try { AppendLine(builder, "System DPI: " + GetDpiForSystem().ToString(CultureInfo.InvariantCulture)); }
        catch (Exception ex) { AppendLine(builder, "System DPI unavailable: " + ex.GetType().Name); }

        var mainWindow = Application.Current?.MainWindow;
        if (mainWindow is not null && PresentationSource.FromVisual(mainWindow) is PresentationSource source)
        {
            try
            {
                var matrix = source.CompositionTarget.TransformToDevice;
                AppendLine(builder, "Current window DPI X: " + Math.Round(matrix.M11 * 96, 2).ToString(CultureInfo.InvariantCulture));
                AppendLine(builder, "Current window DPI Y: " + Math.Round(matrix.M22 * 96, 2).ToString(CultureInfo.InvariantCulture));
            }
            catch (Exception ex) { AppendLine(builder, "Window DPI unavailable: " + ex.GetType().Name); }
        }

        AppendLine(builder, "DPI awareness: " + GetDpiAwareness());
    }

    private static void AppendAccessibility(StringBuilder builder)
    {
        AppendLine(builder, "High Contrast: " + SystemParameters.HighContrast.ToString(CultureInfo.InvariantCulture));
        try { AppendLine(builder, "Remote session: " + (GetSystemMetrics(0x1000) != 0).ToString(CultureInfo.InvariantCulture)); }
        catch (Exception ex) { AppendLine(builder, "Remote session: UNAVAILABLE (" + ex.GetType().Name + ")"); }
        try { AppendLine(builder, "Narrator process running: " + Process.GetProcessesByName("Narrator").Any().ToString(CultureInfo.InvariantCulture)); }
        catch (Exception ex) { AppendLine(builder, "Narrator process running: UNAVAILABLE (" + ex.GetType().Name + ")"); }
        try { AppendLine(builder, "Magnifier process running: " + Process.GetProcessesByName("Magnifier").Any().ToString(CultureInfo.InvariantCulture)); }
        catch (Exception ex) { AppendLine(builder, "Magnifier process running: UNAVAILABLE (" + ex.GetType().Name + ")"); }
    }

    private static void AppendTheme(StringBuilder builder)
    {
        using var personalize = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        AppendLine(builder, "AppsUseLightTheme: " + FormatRegistryValue(ReadRegistryValue(personalize, "AppsUseLightTheme")));
        AppendLine(builder, "SystemUsesLightTheme: " + FormatRegistryValue(ReadRegistryValue(personalize, "SystemUsesLightTheme")));
        AppendLine(builder, "EnableTransparency: " + FormatRegistryValue(ReadRegistryValue(personalize, "EnableTransparency")));
        AppendLine(builder, "AccentColor (WPF): " + ToHex(GetSystemAccentColor()));

        using var desktop = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop");
        AppendLine(builder, "FontSmoothing: " + FormatRegistryValue(ReadRegistryValue(desktop, "FontSmoothing")));
        AppendLine(builder, "FontSmoothingType: " + FormatRegistryValue(ReadRegistryValue(desktop, "FontSmoothingType")));
    }

    private static void AppendInventorFontSummary(StringBuilder builder)
    {
        object? inventor = null;
        object? generalOptions = null;
        try
        {
            inventor = GetActiveInventor();
            generalOptions = GetComMember(inventor, "GeneralOptions");
            if (generalOptions is null)
            {
                AppendLine(builder, "Inventor UI font: Not exposed");
                AppendLine(builder, "Inventor UI font size: Not exposed");
                return;
            }
            AppendLine(builder, "Inventor UI font: " + FormatComValue(GetComMember(generalOptions, "TextAppearance")));
            AppendLine(builder, "Inventor UI font size: " + FormatComValue(GetComMember(generalOptions, "TextSize")));
            AppendLine(builder, "Inventor font source: Application.GeneralOptions");
        }
        catch (Exception ex)
        {
            AppendLine(builder, "Inventor UI font: Not exposed (" + ex.GetType().Name + ")");
            AppendLine(builder, "Inventor UI font size: Not exposed (" + ex.GetType().Name + ")");
        }
        finally
        {
            if (generalOptions is not null) ReleaseComObject(generalOptions);
            if (inventor is not null) ReleaseComObject(inventor);
        }
    }

    private static void AppendFonts(StringBuilder builder)
    {
        AppendFont(builder, "Message", SystemFonts.MessageFontFamily, SystemFonts.MessageFontSize, SystemFonts.MessageFontStyle, SystemFonts.MessageFontWeight);
        AppendFont(builder, "Caption", SystemFonts.CaptionFontFamily, SystemFonts.CaptionFontSize, SystemFonts.CaptionFontStyle, SystemFonts.CaptionFontWeight);
        AppendFont(builder, "Menu", SystemFonts.MenuFontFamily, SystemFonts.MenuFontSize, SystemFonts.MenuFontStyle, SystemFonts.MenuFontWeight);
        AppendFont(builder, "Status", SystemFonts.StatusFontFamily, SystemFonts.StatusFontSize, SystemFonts.StatusFontStyle, SystemFonts.StatusFontWeight);
    }

    private static void AppendFont(StringBuilder builder, string name, FontFamily? family, double size, FontStyle style, FontWeight weight)
    {
        AppendLine(builder, $"{name} font: family={family?.Source ?? "Not exposed"} | size={size.ToString(CultureInfo.InvariantCulture)} DIP | style={style} | weight={weight}");
    }

    private static void AppendColors(StringBuilder builder, IReadOnlyList<InventoryColorItem> colors)
    {
        foreach (var row in colors)
            AppendLine(builder, $"{row.Name}: {row.Argb} | {row.Rgb} | source={row.Source}");
        AppendLine(builder, "Visual swatches are shown next to the report.");
    }

    private static Brush CreateSwatch(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static void AppendRegion(StringBuilder builder)
    {
        var culture = CultureInfo.CurrentCulture;
        var uiCulture = CultureInfo.CurrentUICulture;
        AppendLine(builder, "Current culture: " + culture.Name);
        AppendLine(builder, "Current UI culture: " + uiCulture.Name);
        AppendLine(builder, "Short date: " + culture.DateTimeFormat.ShortDatePattern);
        AppendLine(builder, "Long date: " + culture.DateTimeFormat.LongDatePattern);
        AppendLine(builder, "Short time: " + culture.DateTimeFormat.ShortTimePattern);
        AppendLine(builder, "Long time: " + culture.DateTimeFormat.LongTimePattern);
        AppendLine(builder, "AM/PM designator: " + culture.DateTimeFormat.AMDesignator + " / " + culture.DateTimeFormat.PMDesignator);
        AppendLine(builder, "First day of week: " + culture.DateTimeFormat.FirstDayOfWeek);
        AppendLine(builder, "Decimal separator: " + culture.NumberFormat.NumberDecimalSeparator);
        AppendLine(builder, "Thousands separator: " + culture.NumberFormat.NumberGroupSeparator);
        AppendLine(builder, "List separator: " + culture.TextInfo.ListSeparator);
        AppendLine(builder, "Calendar: " + culture.DateTimeFormat.Calendar.GetType().Name);
        AppendLine(builder, "Time zone: " + TimeZoneInfo.Local.Id);
        AppendLine(builder, "Time zone display: " + TimeZoneInfo.Local.DisplayName);
        AppendLine(builder, "UTC offset: " + TimeZoneInfo.Local.GetUtcOffset(DateTime.Now));
        AppendLine(builder, "Daylight saving active: " + TimeZoneInfo.Local.IsDaylightSavingTime(DateTime.Now).ToString(CultureInfo.InvariantCulture));

        using var international = Registry.CurrentUser.OpenSubKey(@"Control Panel\International");
        AppendLine(builder, "Windows measurement system (iMeasure): " + FormatRegistryValue(ReadRegistryValue(international, "iMeasure")));
        AppendLine(builder, "Windows sShortDate: " + FormatRegistryValue(ReadRegistryValue(international, "sShortDate")));
        AppendLine(builder, "Windows sLongDate: " + FormatRegistryValue(ReadRegistryValue(international, "sLongDate")));
        AppendLine(builder, "Windows sTimeFormat: " + FormatRegistryValue(ReadRegistryValue(international, "sTimeFormat")));
        AppendLine(builder, "Windows sShortTime: " + FormatRegistryValue(ReadRegistryValue(international, "sShortTime")));
        AppendLine(builder, "Windows sList: " + FormatRegistryValue(ReadRegistryValue(international, "sList")));
    }

    private static void AppendDotNet(StringBuilder builder)
    {
        AppendLine(builder, "Runtime: " + RuntimeInformation.FrameworkDescription);
        AppendLine(builder, "Target framework: " + GetTargetFrameworkName());
        AppendLine(builder, "CLR/CoreCLR version: " + Environment.Version);
        AppendLine(builder, "WPF version: " + typeof(Window).Assembly.GetName().Version);

        using var full = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full");
        var releaseObject = ReadRegistryValue(full, "Release");
        var release = releaseObject as int?;
        AppendLine(builder, ".NET Framework version: " + FormatRegistryValue(ReadRegistryValue(full, "Version")));
        AppendLine(builder, ".NET Framework release: " + FormatRegistryValue(releaseObject));
        AppendLine(builder, ".NET Framework description: " + DescribeFrameworkRelease(release));

        foreach (var runtime in GetInstalledDotNetRuntimes())
            AppendLine(builder, "Installed .NET runtime: " + runtime);

        foreach (var entry in GetUninstallEntries()
                     .Where(entry => entry.Name.IndexOf("Visual C++", StringComparison.OrdinalIgnoreCase) >= 0)
                     .OrderBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase))
        {
            AppendLine(builder, "Visual C++ runtime: " + entry.Name + " | " + entry.Version);
        }
    }

    private static List<UninstallEntry> GetUninstallEntries()
    {
        var results = new List<UninstallEntry>();
        var roots = new List<RegistryKey?>();
        try
        {
            roots.Add(Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"));
            roots.Add(Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"));
            roots.Add(Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall"));
            foreach (var root in roots.OfType<RegistryKey>())
            {
                foreach (var name in root.GetSubKeyNames())
                {
                    using var key = root.OpenSubKey(name);
                    var displayName = key?.GetValue("DisplayName") as string;
                    if (string.IsNullOrWhiteSpace(displayName)) continue;
                    results.Add(new UninstallEntry
                    {
                        Name = displayName!,
                        Version = FormatRegistryValue(key?.GetValue("DisplayVersion")),
                        InstallDate = FormatRegistryValue(key?.GetValue("InstallDate")),
                        Location = FormatRegistryValue(key?.GetValue("InstallLocation"))
                    });
                }
            }
        }
        catch
        {
        }
        finally
        {
            foreach (var root in roots.OfType<RegistryKey>())
                root.Dispose();
        }
        return results;
    }

    private static string FormatRegistryValue(object? value)
    {
        if (value is null) return "Not set / not exposed";
        if (value is byte[] bytes) return bytes.Length == 0 ? "Not set / not exposed" : BitConverter.ToString(bytes);
        if (value is string[] strings) return strings.Length == 0 ? "Not set / not exposed" : string.Join("; ", strings);
        var text = Convert.ToString(value, CultureInfo.InvariantCulture);
        return string.IsNullOrWhiteSpace(text) ? "Not set / not exposed" : text;
    }

    private static string DescribeFrameworkRelease(int? release)
    {
        return release switch
        {
            >= 533320 => ".NET Framework 4.8.1 or later",
            >= 528040 => ".NET Framework 4.8",
            >= 461808 => ".NET Framework 4.7.2",
            >= 461308 => ".NET Framework 4.7.1",
            >= 460798 => ".NET Framework 4.7",
            >= 394802 => ".NET Framework 4.6.2",
            >= 394254 => ".NET Framework 4.6.1",
            >= 393295 => ".NET Framework 4.6",
            >= 379893 => ".NET Framework 4.5.2",
            >= 378675 => ".NET Framework 4.5.1",
            >= 378389 => ".NET Framework 4.5",
            null => "Not exposed",
            _ => "Release " + release.Value.ToString(CultureInfo.InvariantCulture)
        };
    }

    private static IEnumerable<string> GetInstalledDotNetRuntimes()
    {
        var results = new List<string>();
        foreach (var root in new[]
                 {
                     Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet", "shared"),
                     Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "dotnet", "shared")
                 })
        {
            if (!Directory.Exists(root)) continue;
            foreach (var runtime in Directory.EnumerateDirectories(root).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
            {
                foreach (var version in Directory.EnumerateDirectories(runtime).OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
                    results.Add(Path.GetFileName(runtime) + " " + Path.GetFileName(version));
            }
        }
        return results.Distinct(StringComparer.OrdinalIgnoreCase);
    }

    private static string GetDpiAwareness()
    {
        try
        {
            GetProcessDpiAwareness(IntPtr.Zero, out var awareness);
            return awareness.ToString();
        }
        catch
        {
            return "Unavailable";
        }
    }

    private static bool IsRunningFromInstallLocation()
    {
        var location = typeof(SystemInventoryService).Assembly.Location;
        return location.IndexOf("ApplicationPlugins", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static Color GetSystemAccentColor()
    {
        try
        {
            var property = typeof(SystemColors).GetProperty("AccentColor", BindingFlags.Public | BindingFlags.Static);
            return property?.GetValue(null, null) is Color color ? color : Colors.Transparent;
        }
        catch
        {
            return Colors.Transparent;
        }
    }

    private static string GetTargetFrameworkName()
    {
        var attribute = typeof(SystemInventoryService).Assembly.GetCustomAttribute<TargetFrameworkAttribute>();
        return attribute?.FrameworkName ?? AppContext.TargetFrameworkName ?? "Not exposed by the runtime";
    }

    private static string ExtractLicenseCategory(object? caption)
    {
        var text = FormatComValue(caption);
        var match = Regex.Match(text, @"(?i)(EDUCATION\s*\(NON COMMERCIAL\)|EDUCATION|NON COMMERCIAL)");
        if (match.Success) return "EDUCATION (NON COMMERCIAL)";
        if (text.IndexOf("Professional", StringComparison.OrdinalIgnoreCase) >= 0) return "Professional";
        if (text.IndexOf("Standard", StringComparison.OrdinalIgnoreCase) >= 0) return "Standard";
        if (text.IndexOf("Premium", StringComparison.OrdinalIgnoreCase) >= 0) return "Premium";
        return "Not declared by Application.Caption";
    }

    private static string DescribeProductEdition(object? edition)
    {
        if (edition is null) return "Not exposed";
        var text = FormatComValue(edition);
        if (text.Contains("76546")) return "Inventor Suite";
        if (text.Contains("76547")) return "Inventor Professional";
        if (text.Contains("76548")) return "Inventor Routed Systems";
        if (text.Contains("76549")) return "Inventor Simulation";
        if (text.Contains("76550")) return "Inventor Tooling";
        if (text.Contains("76551")) return "Inventor";
        if (text.Contains("76552")) return "Inventor Factory Premium";
        if (text.Contains("76553")) return "Inventor Factory Advanced / Ultimate";
        if (text.Contains("76554")) return "Inventor OEM";
        if (text.Contains("76555")) return "Inventor Read Only";
        return text;
    }





    private static string ComputeSha256(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            using var sha = System.Security.Cryptography.SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
        }
        catch
        {
            return "UNAVAILABLE";
        }
    }

    private static object? ReadRegistryValue(RegistryKey? key, string name)
    {
        return key?.GetValue(name);
    }

    private static void ReleaseComObject(object value)
    {
        try { Marshal.ReleaseComObject(value); }
        catch { }
    }

    private static string ToHex(Color color) => $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}";

    private static void AppendHeader(StringBuilder builder, string title)
    {
        builder.AppendLine();
        builder.AppendLine("========================================");
        builder.AppendLine(title);
        builder.AppendLine("========================================");
    }

    private static void AppendLine(StringBuilder builder, string text) => builder.AppendLine(text);

    private sealed class UninstallEntry
    {
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string InstallDate { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
    }

    [StructLayout(LayoutKind.Sequential)]
    private class MemoryStatusEx
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatusEx lpBuffer);

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);

    [DllImport("oleaut32.dll", PreserveSig = false)]
    private static extern void GetActiveObject(
        ref Guid classId,
        IntPtr reserved,
        [MarshalAs(UnmanagedType.Interface)] out object activeObject);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForSystem();

    [DllImport("shcore.dll")]
    private static extern int GetProcessDpiAwareness(IntPtr hprocess, out int awareness);
}
