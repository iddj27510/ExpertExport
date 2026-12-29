using System;
using System.IO;
using InventorExport.Core;
using InventorExport.Core.Diagnostics;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class UserSettingsLoggingTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-LoggingSettings-" + Guid.NewGuid().ToString("N"));

    public UserSettingsLoggingTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void LoggingDefaultsToOffAtInfoLevel()
    {
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));

        Assert.False(settings.EnableLogging);
        Assert.Equal(LocalLogLevel.Info, settings.LogLevel);
    }

    [Fact]
    public void LoggingSettingsPersistAcrossReload()
    {
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "EnableLogging", true);
        settings.SetValue("User", "LogLevel", LocalLogLevel.Debug.ToString());
        settings.Save();

        var reloaded = new UserSettings(path);

        Assert.True(reloaded.EnableLogging);
        Assert.Equal(LocalLogLevel.Debug, reloaded.LogLevel);
    }

    [Fact]
    public void InvalidLogLevelFallsBackToInfo()
    {
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "LogLevel", "not-a-level");
        settings.Save();

        var reloaded = new UserSettings(path);

        Assert.Equal(LocalLogLevel.Info, reloaded.LogLevel);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
