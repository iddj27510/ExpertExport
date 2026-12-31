using System;
using System.IO;
using InventorExport.Core;
using InventorExport.Core.Telemetry;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class UserSettingsTelemetryTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-TelemetrySettings-" + Guid.NewGuid().ToString("N"));

    public UserSettingsTelemetryTests()
    {
        Directory.CreateDirectory(_root);
    }

    [Fact]
    public void TelemetryDefaultsToEssentialAnonymousForNewInstallations()
    {
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));

        Assert.Equal(TelemetryLevel.EssentialAnonymous, settings.TelemetryLevel);
    }

    [Fact]
    public void ExistingOffChoiceIsPreserved()
    {
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "TelemetryLevel", TelemetryLevel.Disabled.ToString());
        settings.Save();

        var reloaded = new UserSettings(path);

        Assert.Equal(TelemetryLevel.Disabled, reloaded.TelemetryLevel);
    }

    [Fact]
    public void TelemetryLevelPersistsAcrossReload()
    {
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "TelemetryLevel", TelemetryLevel.DetailedOptIn.ToString());
        settings.Save();

        var reloaded = new UserSettings(path);

        Assert.Equal(TelemetryLevel.DetailedOptIn, reloaded.TelemetryLevel);
    }

    [Fact]
    public void InvalidTelemetryLevelFallsBackToEssentialAnonymous()
    {
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "TelemetryLevel", "not-a-level");
        settings.Save();

        var reloaded = new UserSettings(path);

        Assert.Equal(TelemetryLevel.EssentialAnonymous, reloaded.TelemetryLevel);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
