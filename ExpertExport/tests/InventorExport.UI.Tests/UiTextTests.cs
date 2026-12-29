using System.Reflection;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

[CollectionDefinition("Localization", DisableParallelization = true)]
public sealed class LocalizationCollection
{
}

[Collection("Localization")]
public sealed class UiTextTests
{
    [Fact]
    public void SharedUiTextValuesAreNonEmpty()
    {
        var properties = typeof(UiText).GetProperties(BindingFlags.Public | BindingFlags.Static);
        Assert.NotEmpty(properties);

        foreach (var property in properties)
        {

            var value = Assert.IsType<string>(property.GetValue(null));
            Assert.False(string.IsNullOrWhiteSpace(value), property.Name);
        }
    }

    [Fact]
    public void FrequentlyUsedLabelsKeepTheirSourceText()
    {
        Assert.Equal("Close", UiText.Close);
        Assert.Equal("Refresh", UiText.Refresh);
        Assert.Equal("Apply", UiText.Apply);
        Assert.Equal("DXF version", UiText.DxfVersion);
        Assert.Equal("Open Logs Folder", UiText.OpenLogsFolder);
    }
}
