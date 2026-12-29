using System.Windows;
using System.Windows.Media;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class InventorThemeServiceTests
{
    [Fact]
    public void PaletteUsesInventorThemeManagerColorsWithoutReplacement()
    {
        var appearance = new InventorUiAppearance
        {
            ThemeName = "Custom API Theme",
            ApplicationBackgroundColor = Color.FromRgb(0x12, 0x34, 0x56),
            BrowserBackgroundColor = Color.FromRgb(0x65, 0x43, 0x21),
            TextColor = Color.FromRgb(0xFA, 0xFB, 0xFC),
            PrimarySelectColor = Color.FromRgb(0xAB, 0xCD, 0xEF)
        };

        var palette = InventorThemeService.CreatePalette(appearance, false);

        Assert.True(palette.UsesInventorApi);
        Assert.Equal(appearance.ApplicationBackgroundColor, palette.WindowBackground);
        Assert.Equal(appearance.BrowserBackgroundColor, palette.ControlBackground);
        Assert.Equal(appearance.TextColor, palette.Foreground);
        Assert.Equal(appearance.PrimarySelectColor, palette.Accent);
    }

    [Fact]
    public void CustomSelectionColorProducesMatchingSelectionOverlayAlpha()
    {
        var appearance = new InventorUiAppearance
        {
            ApplicationBackgroundColor = Color.FromRgb(0x10, 0x20, 0x30),
            PrimarySelectColor = Color.FromArgb(0x80, 0x44, 0x55, 0x66)
        };

        var palette = InventorThemeService.CreatePalette(appearance, false);

        Assert.Equal(appearance.PrimarySelectColor.Value.R, palette.SelectionOverlay.R);
        Assert.Equal(appearance.PrimarySelectColor.Value.G, palette.SelectionOverlay.G);
        Assert.Equal(appearance.PrimarySelectColor.Value.B, palette.SelectionOverlay.B);
        Assert.Equal(51, palette.SelectionOverlay.A);
        Assert.Equal(255, palette.Accent.A);
    }

    [Fact]
    public void MissingInventorColorsUseSystemPaletteAndDoNotClaimApiSource()
    {
        var palette = InventorThemeService.CreatePalette(new InventorUiAppearance(), false);

        Assert.False(palette.UsesInventorApi);
        Assert.Equal(SystemColors.WindowColor, palette.WindowBackground);
        Assert.Equal(SystemColors.WindowTextColor, palette.Foreground);
    }

    [Theory]
    [InlineData(0x00, 0x00, 0x00, true)]
    [InlineData(0xFF, 0xFF, 0xFF, false)]
    public void ForegroundContrastTracksInventorBackground(byte red, byte green, byte blue, bool expectedLighter)
    {
        var appearance = new InventorUiAppearance
        {
            ApplicationBackgroundColor = Color.FromRgb(red, green, blue)
        };

        var palette = InventorThemeService.CreatePalette(appearance, false);
        var backgroundLuminance = red * 0.2126 + green * 0.7152 + blue * 0.0722;
        var foregroundLuminance = palette.Foreground.R * 0.2126 + palette.Foreground.G * 0.7152 + palette.Foreground.B * 0.0722;

        Assert.Equal(expectedLighter, foregroundLuminance > backgroundLuminance);
    }
}
