using System.IO.Compression;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ZipCompressionModeTests
{
    [Theory]
    [InlineData("OPTIMAL", ZipCompressionMode.Optimal, CompressionLevel.Optimal, "Standard (Optimal)")]
    [InlineData("FASTEST", ZipCompressionMode.Fastest, CompressionLevel.Fastest, "Fast")]
    [InlineData("NONE", ZipCompressionMode.None, CompressionLevel.NoCompression, "No compression")]
    public void ParseMapsStorageValueToRuntimeCompression(string value, ZipCompressionMode expectedMode, CompressionLevel expectedLevel, string expectedDisplay)
    {
        var mode = ZipCompressionModeExtensions.ParseValue(value);
        Assert.Equal(expectedMode, mode);
        Assert.Equal(expectedLevel, mode.ToCompressionLevel());
        Assert.Equal(expectedDisplay, mode.ToDisplayName());
        Assert.Equal(value, mode.ToStorageValue());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("unknown")]
    [InlineData("maximum")]
    public void InvalidValueFallsBackToOptimal(string? value)
    {
        Assert.Equal(ZipCompressionMode.Optimal, ZipCompressionModeExtensions.ParseValue(value));
    }
}
