using System;
using System.IO;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class UserSettingsHistoryTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-Settings-History", Guid.NewGuid().ToString("N"));

    [Fact]
    public void SessionHistoryDefaultsToOff()
    {
        Directory.CreateDirectory(_root);
        var settings = new UserSettings(Path.Combine(_root, "settings.json"));
        Assert.False(settings.SessionHistoryEnabled);
    }

    [Fact]
    public void SessionHistorySettingRoundTrips()
    {
        Directory.CreateDirectory(_root);
        var path = Path.Combine(_root, "settings.json");
        var settings = new UserSettings(path);
        settings.SetValue("User", "SessionHistoryEnabled", true);
        settings.Save();

        var reloaded = new UserSettings(path);
        Assert.True(reloaded.SessionHistoryEnabled);
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_root)) Directory.Delete(_root, true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}