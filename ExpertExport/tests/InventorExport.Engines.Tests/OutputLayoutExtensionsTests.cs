using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class OutputLayoutExtensionsTests
{
    [Theory]
    [InlineData(null, OutputLayoutMode.Flat)]
    [InlineData("", OutputLayoutMode.Flat)]
    [InlineData(" ", OutputLayoutMode.Flat)]
    [InlineData("Flat", OutputLayoutMode.Flat)]
    [InlineData("flat", OutputLayoutMode.Flat)]
    [InlineData("Mirror source folders", OutputLayoutMode.MirrorSourceFolders)]
    [InlineData(" mirror source folders ", OutputLayoutMode.MirrorSourceFolders)]
    [InlineData("mirrorsourcefolders", OutputLayoutMode.MirrorSourceFolders)]
    [InlineData("MIRRORSOURCEFOLDERS", OutputLayoutMode.MirrorSourceFolders)]
    [InlineData("Per assembly folder", OutputLayoutMode.PerAssemblyFolder)]
    [InlineData(" per assembly folder ", OutputLayoutMode.PerAssemblyFolder)]
    [InlineData("perassemblyfolder", OutputLayoutMode.PerAssemblyFolder)]
    [InlineData("PERASSEMBLYFOLDER", OutputLayoutMode.PerAssemblyFolder)]
    [InlineData("unknown", OutputLayoutMode.Flat)]
    public void ParseReturnsExpectedMode(string? value, OutputLayoutMode expected)
    {
        Assert.Equal(expected, OutputLayoutExtensions.Parse(value));
    }

    [Theory]
    [InlineData(OutputLayoutMode.Flat, "Flat")]
    [InlineData(OutputLayoutMode.MirrorSourceFolders, "Mirror source folders")]
    [InlineData(OutputLayoutMode.PerAssemblyFolder, "Per assembly folder")]
    [InlineData((OutputLayoutMode)999, "Flat")]
    public void ToDisplayNameReturnsStableText(OutputLayoutMode mode, string expected)
    {
        Assert.Equal(expected, OutputLayoutExtensions.ToDisplayName(mode));
    }
}
