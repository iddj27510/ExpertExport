using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class DocumentExtensionsTests
{
    [Theory]
    [InlineData("Part.ipt", true)]
    [InlineData("Part.IPT", true)]
    [InlineData("Assembly.iam", true)]
    [InlineData("Assembly.IAM", true)]
    [InlineData("Drawing.idw", false)]
    [InlineData("Drawing.dwg", false)]
    [InlineData("Presentation.ipn", false)]
    [InlineData("Part.step", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsPartOrAssemblyUsesCanonicalExtensions(string? path, bool expected)
    {
        Assert.Equal(expected, DocumentExtensions.IsPartOrAssembly(path));
    }

    [Fact]
    public void CanonicalExtensionValuesRemainStable()
    {
        Assert.Equal(".ipt", DocumentExtensions.Part);
        Assert.Equal(".iam", DocumentExtensions.Assembly);
        Assert.Equal(".idw", DocumentExtensions.Drawing);
        Assert.Equal(".dwg", DocumentExtensions.Dwg);
        Assert.Equal(".ipn", DocumentExtensions.Presentation);
    }
}
