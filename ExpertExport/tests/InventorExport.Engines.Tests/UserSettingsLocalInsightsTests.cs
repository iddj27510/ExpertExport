using System;
using System.IO;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class UserSettingsLocalInsightsTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-Local-Insights-Settings", Guid.NewGuid().ToString("N"));

    [Fact]
    public void LocalInsightsDefaultsToOn()
    {
        Directory.CreateDirectory(_root);
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        Assert.True(settings.LocalInsightsEnabled);
    }

    [Fact]
    public void LocalInsightsNoticeDefaultsToUnacknowledged()
    {
        Directory.CreateDirectory(_root);
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        Assert.False(settings.LocalInsightsNoticeAcknowledged);
    }

    [Fact]
    public void LocalInsightsSettingRoundTrips()
    {
        Directory.CreateDirectory(_root);
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "LocalInsightsEnabled", true);
        settings.Save();
        var reloaded = new UserSettings(path);
        Assert.True(reloaded.LocalInsightsEnabled);
    }

    [Fact]
    public void ExplicitOptOutIsPreserved()
    {
        Directory.CreateDirectory(_root);
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "LocalInsightsEnabled", false);
        settings.Save();
        var reloaded = new UserSettings(path);
        Assert.False(reloaded.LocalInsightsEnabled);
    }

    [Fact]
    public void LocalInsightsNoticeRoundTrips()
    {
        Directory.CreateDirectory(_root);
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "LocalInsightsNoticeAcknowledged", true);
        settings.Save();
        var reloaded = new UserSettings(path);
        Assert.True(reloaded.LocalInsightsNoticeAcknowledged);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_root)) Directory.Delete(_root, true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}