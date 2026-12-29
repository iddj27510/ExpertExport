using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class InventorDocumentKindTests
{
    [Theory]
    [InlineData("Part.ipt", InventorDocumentKind.Part)]
    [InlineData("Part.IPT", InventorDocumentKind.Part)]
    [InlineData("Assembly.iam", InventorDocumentKind.Assembly)]
    [InlineData("Assembly.IAM", InventorDocumentKind.Assembly)]
    [InlineData("Drawing.idw", InventorDocumentKind.Drawing)]
    [InlineData("Drawing.dwg", InventorDocumentKind.Drawing)]
    [InlineData("Presentation.ipn", InventorDocumentKind.Presentation)]
    [InlineData("Presentation.IPN", InventorDocumentKind.Presentation)]
    [InlineData("Part.step", InventorDocumentKind.Unknown)]
    [InlineData("", InventorDocumentKind.Unknown)]
    public void ExtensionMapsToCanonicalKind(string path, InventorDocumentKind expected)
    {
        Assert.Equal(expected, InventorDocumentKindExtensions.FromExtension(path));
    }
}
