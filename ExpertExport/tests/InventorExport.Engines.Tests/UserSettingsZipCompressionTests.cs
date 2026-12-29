using System;
using System.IO;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class UserSettingsZipCompressionTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-ZipSettings-" + Guid.NewGuid().ToString("N"));

    public UserSettingsZipCompressionTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void DefaultIsOptimal()
    {
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        Assert.Equal("OPTIMAL", settings.ZipCompression);
    }

    [Theory]
    [InlineData("OPTIMAL")]
    [InlineData("FASTEST")]
    [InlineData("NONE")]
    public void ValueSurvivesSaveAndReload(string value)
    {
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "ZipCompression", value);
        settings.Save();

        Assert.Equal(value, new UserSettings(path).ZipCompression);
    }

    [Fact]
    public void InvalidStoredValueFallsBackToOptimal()
    {
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "ZipCompression", "MAXIMUM");
        settings.Save();

        Assert.Equal("OPTIMAL", new UserSettings(path).ZipCompression);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_root)) Directory.Delete(_root, true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
