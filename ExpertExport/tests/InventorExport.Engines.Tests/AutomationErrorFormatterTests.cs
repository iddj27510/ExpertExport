using InventorExport.Core.Automation;
using Xunit;

namespace InventorExport.Engines.Tests;

public class AutomationErrorFormatterTests
{
    [Theory]
    [InlineData("E_DXF_EXPORT", "No planar face is available.", "E_DXF_EXPORT: No planar face is available.")]
    [InlineData("E_DXF_EXPORT", null, "E_DXF_EXPORT")]
    [InlineData(null, "Detailed failure", "Detailed failure")]
    [InlineData(null, null, "Export failed.")]
    [InlineData("E_DXF_EXPORT", "E_DXF_EXPORT", "E_DXF_EXPORT")]
    public void FormatPreservesCodeAndMessage(string? code, string? message, string expected)
    {
        Assert.Equal(expected, AutomationErrorFormatter.Format(code, message));
    }
}
