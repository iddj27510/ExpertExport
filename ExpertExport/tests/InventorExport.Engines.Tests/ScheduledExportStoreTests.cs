using System;
using System.IO;
using System.Linq;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ScheduledExportStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport-ScheduledStore-" + Guid.NewGuid().ToString("N"));
    private readonly string _path;

    public ScheduledExportStoreTests()
    {
        Directory.CreateDirectory(_root);
        _path = Path.Combine(_root, "schedules.json");
    }

    [Fact]
    public void SaveAssignsIdPersistsAndReturnsClone()
    {
        var store = new ScheduledExportStore(_path);
        var schedule = new ScheduledExportDefinition { Id = string.Empty, Name = "Nightly" };

        var saved = store.Save(schedule);
        saved.Name = "Changed outside store";

        Assert.False(string.IsNullOrWhiteSpace(saved.Id));
        Assert.True(File.Exists(_path));
        Assert.Equal("Nightly", Assert.Single(store.GetSchedules()).Name);
        Assert.Equal("Nightly", Assert.Single(new ScheduledExportStore(_path).GetSchedules()).Name);
    }

    [Fact]
    public void SaveUpdatesExistingScheduleWithoutDuplicating()
    {
        var store = new ScheduledExportStore(_path);
        var saved = store.Save(new ScheduledExportDefinition { Name = "Original" });

        store.Save(new ScheduledExportDefinition { Id = saved.Id, Name = "Updated" });

        var item = Assert.Single(store.GetSchedules());
        Assert.Equal(saved.Id, item.Id);
        Assert.Equal("Updated", item.Name);
    }

    [Fact]
    public void GetSchedulesOrdersByRunAtUtc()
    {
        var store = new ScheduledExportStore(_path);
        var now = DateTimeOffset.UtcNow;
        store.Save(new ScheduledExportDefinition { Name = "Later", RunAtUtc = now.AddHours(2) });
        store.Save(new ScheduledExportDefinition { Name = "Earlier", RunAtUtc = now.AddHours(1) });

        Assert.Equal(new[] { "Earlier", "Later" }, store.GetSchedules().Select(item => item.Name));
    }

    [Fact]
    public void DeleteReturnsFalseForMissingAndTrueForExisting()
    {
        var store = new ScheduledExportStore(_path);
        var saved = store.Save(new ScheduledExportDefinition { Name = "Delete me" });

        Assert.False(store.Delete("missing"));
        Assert.True(store.Delete(saved.Id));
        Assert.Empty(store.GetSchedules());
    }

    [Fact]
    public void SaveRejectsNullAndBlankName()
    {
        var store = new ScheduledExportStore(_path);

        Assert.Throws<ArgumentNullException>(() => store.Save(null!));
        Assert.Throws<ArgumentException>(() => store.Save(new ScheduledExportDefinition { Name = " " }));
    }

    [Fact]
    public void CorruptFileIsArchivedAndStoreStartsEmpty()
    {
        File.WriteAllText(_path, "{bad json");
        var store = new ScheduledExportStore(_path);

        Assert.Empty(store.GetSchedules());
        Assert.Single(Directory.GetFiles(_root, "schedules.json.corrupt-*"));
    }

    [Fact]
    public void ChangedEventFiresForSaveAndDelete()
    {
        var store = new ScheduledExportStore(_path);
        var changed = 0;
        store.Changed += () => changed++;

        var saved = store.Save(new ScheduledExportDefinition { Name = "Event" });
        store.Delete(saved.Id);

        Assert.Equal(2, changed);
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
