using System;
using System.IO;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class UserSettingsCorruptBackupTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-Settings-Corrupt-Backup", Guid.NewGuid().ToString("N"));

    [Fact]
    public void CorruptSettingsFileIsBackedUpAndDefaultsAreActive()
    {
        Directory.CreateDirectory(_root);
        var path = Path.Combine(_root, "settings.json");
        const string corruptJson = "{ not json";
        File.WriteAllText(path, corruptJson);

        var settings = new UserSettings(path);

        Assert.NotNull(settings.LastLoadWarning);
        Assert.Contains("defaults are active", settings.LastLoadWarning);
        Assert.Equal("STANDARD", settings.UserLevel);
        Assert.Equal("VERSION", settings.CollisionMode);
        Assert.False(settings.EnableLogging);
        Assert.Equal(corruptJson, File.ReadAllText(path));

        var backup = Assert.Single(Directory.GetFiles(_root, "settings.json.corrupt.*.bak"));
        Assert.Equal(corruptJson, File.ReadAllText(backup));
    }

    public void Dispose()
    {
        try { if (Directory.Exists(_root)) Directory.Delete(_root, true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
