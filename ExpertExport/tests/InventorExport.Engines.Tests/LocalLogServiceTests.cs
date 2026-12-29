using System;
using System.IO;
using System.Linq;
using InventorExport.Core;
using InventorExport.Core.Diagnostics;
using InventorExport.Engines.Diagnostics;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class LocalLogServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-LocalLog-" + Guid.NewGuid().ToString("N"));

    public LocalLogServiceTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void DefaultDirectoryUsesLocalApplicationData()
    {
        var service = new LocalLogService();

        Assert.Equal(ApplicationPaths.LogDirectoryPath, service.LogDirectory);
        Assert.Equal(Path.Combine(ApplicationPaths.LocalProductFolder, "logs"), service.LogDirectory);
    }

    [Fact]
    public void DisabledServiceKeepsPrebufferWithoutCreatingFiles()
    {
        var service = new LocalLogService(_root);

        service.Write(LocalLogLevel.Info, "before enable");

        Assert.False(service.IsEnabled);
        Assert.Equal(1, service.PendingCount);
        Assert.Contains("before enable", Assert.Single(service.RecentEntries).Message);
        Assert.False(Directory.EnumerateFiles(_root, "*.log").Any());
    }

    [Fact]
    public void EnablingFlushesPrebufferToDailyFile()
    {
        var service = new LocalLogService(_root);
        service.Write(LocalLogLevel.Info, "buffered startup message");

        service.Configure(enabled: true);

        Assert.True(service.IsEnabled);
        Assert.Equal(0, service.PendingCount);
        Assert.True(File.Exists(service.CurrentLogPath));
        Assert.Contains("buffered startup message", File.ReadAllText(service.CurrentLogPath));
    }

    [Fact]
    public void DailyFileContainsTimestampLevelThreadTypeMethodAndMessage()
    {
        var service = new LocalLogService(_root, enabled: true, minimumLevel: LocalLogLevel.Debug);

        service.Write(
            LocalLogLevel.Warn,
            "careful",
            callerFilePath: @"C:\src\ExampleClass.cs",
            callerMemberName: "ExampleMethod");

        var path = service.CurrentLogPath;
        Assert.Equal("ExpertExport-" + DateTime.Now.ToString("yyyy-MM-dd") + ".log", Path.GetFileName(path));
        var line = Assert.Single(File.ReadAllLines(path));
        Assert.Contains("| WARN |", line, StringComparison.Ordinal);
        Assert.Contains("thread=", line, StringComparison.Ordinal);
        Assert.Contains("ExampleClass.ExampleMethod", line, StringComparison.Ordinal);
        Assert.Contains("careful", line, StringComparison.Ordinal);
    }

    [Fact]
    public void MinimumLevelFiltersFileWrites()
    {
        var service = new LocalLogService(_root, enabled: true, minimumLevel: LocalLogLevel.Error);

        service.Write(LocalLogLevel.Info, "not written");
        service.Write(LocalLogLevel.Error, "written");

        var text = File.ReadAllText(service.CurrentLogPath);
        Assert.DoesNotContain("not written", text, StringComparison.Ordinal);
        Assert.Contains("written", text, StringComparison.Ordinal);
    }

    [Fact]
    public void RetentionKeepsSevenDaysAndDeletesOlderDailyFiles()
    {
        var today = DateTime.Today;
        var kept = Path.Combine(_root, "ExpertExport-" + today.AddDays(-6).ToString("yyyy-MM-dd") + ".log");
        var old = Path.Combine(_root, "ExpertExport-" + today.AddDays(-7).ToString("yyyy-MM-dd") + ".log");
        var unrelated = Path.Combine(_root, "other.log");
        File.WriteAllText(kept, "keep");
        File.WriteAllText(old, "delete");
        File.WriteAllText(unrelated, "keep");
        var service = new LocalLogService(_root, enabled: true);

        service.Configure(enabled: true);

        Assert.True(File.Exists(kept));
        Assert.False(File.Exists(old));
        Assert.True(File.Exists(unrelated));
    }

    [Fact]
    public void InvalidLogDirectoryDoesNotThrow()
    {
        var blocked = Path.Combine(_root, "blocked");
        File.WriteAllText(blocked, "not a directory");
        var service = new LocalLogService(Path.Combine(blocked, "logs"), enabled: true);

        service.Write(LocalLogLevel.Fatal, "contained");
    }

    [Fact]
    public void PrebufferIsBounded()
    {
        var service = new LocalLogService(_root, prebufferCapacity: 2);
        service.Write(LocalLogLevel.Info, "one");
        service.Write(LocalLogLevel.Info, "two");
        service.Write(LocalLogLevel.Info, "three");

        Assert.Equal(2, service.PendingCount);
        Assert.Equal(new[] { "two", "three" }, service.RecentEntries.Select(entry => entry.Message).ToArray());
    }

    [Fact]
    public void LogEntryBoundsUnboundedFields()
    {
        var huge = new string('x', 10_000);
        var entry = new LocalLogEntry(
            DateTimeOffset.Now, LocalLogLevel.Info, 1, huge, huge, huge, huge);

        Assert.Equal(4096, entry.Message.Length);
        Assert.EndsWith("...[truncated]", entry.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("\n", entry.Format(), StringComparison.Ordinal);
        Assert.DoesNotContain("\r", entry.Format(), StringComparison.Ordinal);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
