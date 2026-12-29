using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using InventorExport.Engines;
using InventorExport.Core.Automation;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportQueueStoreTests
{
    [Fact]
    public void DuplicatePendingJobIsNotEnqueuedTwice()
    {
        var root = CreateRoot();
        try
        {
            var path = Path.Combine(root, "queue.json");
            var store = new ExportQueueStore(path);
            var item = new ExportQueueItem { SourcePath = "Part.ipt", OutputFolder = "Out", Format = "DXF" };
            Assert.True(store.Enqueue(item));
            Assert.False(store.Enqueue(new ExportQueueItem { SourcePath = "Part.ipt", OutputFolder = "Out", Format = "DXF" }));
            Assert.Single(store.GetItems());
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void SameSourceWithDifferentOccurrenceIsNotDeduplicated()
    {
        var root = CreateRoot();
        try
        {
            var path = Path.Combine(root, "queue.json");
            var store = new ExportQueueStore(path);
            Assert.True(store.Enqueue(new ExportQueueItem { SourcePath = "Part.ipt", OutputFolder = "Out", OccurrencePath = "/Root/One" }));
            Assert.True(store.Enqueue(new ExportQueueItem { SourcePath = "Part.ipt", OutputFolder = "Out", OccurrencePath = "/Root/Two" }));
            Assert.Equal(2, store.GetItems().Count);
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void QueuePersistsAndRecoversInterruptedJob()
    {
        var root = CreateRoot();
        try
        {
            var path = Path.Combine(root, "queue.json");
            var store = new ExportQueueStore(path);
            var item = new ExportQueueItem { SourcePath = "Part.ipt", OutputFolder = "Out", Format = "STEP" };
            store.Enqueue(item);
            Assert.True(store.MarkProcessing(item.Id));
            var automationStore = new AutomationJobStore(Path.ChangeExtension(path, ".db"));
            Assert.Equal(1, automationStore.RecoverInterrupted());
            var reloaded = new ExportQueueStore(path);
            Assert.Equal("Failed", Assert.Single(reloaded.GetItems()).Status);
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void FailedJobsCanBeRetried()
    {
        var root = CreateRoot();
        try
        {
            var path = Path.Combine(root, "queue.json");
            var store = new ExportQueueStore(path);
            var item = new ExportQueueItem { SourcePath = "Part.ipt", OutputFolder = "Out" };
            store.Enqueue(item);
            store.MarkProcessing(item.Id);
            store.MarkFailed(item.Id, "test");
            Assert.Equal(1, store.RetryFailed());
            Assert.Equal("Pending", Assert.Single(store.GetItems()).Status);
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void CorruptQueueIsPreservedAndStoreStartsEmpty()
    {
        var root = CreateRoot();
        try
        {
            var path = Path.Combine(root, "queue.json");
            File.WriteAllText(path, "{bad json");
            var store = new ExportQueueStore(path);
            Assert.Empty(store.GetItems());
            Assert.Single(Directory.GetFiles(root, "queue.json.corrupt-*"));
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void EnqueueRejectsNull()
    {
        var root = CreateRoot();
        try
        {
            var store = new ExportQueueStore(Path.Combine(root, "queue.json"));

            Assert.Throws<ArgumentNullException>(() => store.Enqueue(null!));
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void ChangedEventFiresForSuccessfulMutations()
    {
        var root = CreateRoot();
        try
        {
            var store = new ExportQueueStore(Path.Combine(root, "queue.json"));
            var changed = 0;
            store.Changed += () => changed++;
            var item = new ExportQueueItem { SourcePath = "Part.ipt", OutputFolder = "Out" };

            Assert.True(store.Enqueue(item));
            Assert.True(store.MarkProcessing(item.Id));
            store.MarkFailed(item.Id, "failure");
            Assert.Equal(1, store.RetryFailed());

            Assert.Equal(4, changed);
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void UnknownIdOperationsDoNotRaiseChanged()
    {
        var root = CreateRoot();
        try
        {
            var store = new ExportQueueStore(Path.Combine(root, "queue.json"));
            var changed = 0;
            store.Changed += () => changed++;

            Assert.False(store.MarkProcessing("missing"));
            store.MarkSucceeded("missing", "out.dxf");
            store.MarkFailed("missing", "failure");
            Assert.Equal(0, store.RetryFailed());
            Assert.False(store.Remove("missing"));
            Assert.Equal(0, store.ClearCompleted());

            Assert.Equal(0, changed);
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void ClearCompletedRemovesOnlySucceededAndFailedJobs()
    {
        var root = CreateRoot();
        try
        {
            var store = new ExportQueueStore(Path.Combine(root, "queue.json"));
            var succeeded = new ExportQueueItem { SourcePath = "Succeeded.ipt", OutputFolder = "Out" };
            var failed = new ExportQueueItem { SourcePath = "Failed.ipt", OutputFolder = "Out" };
            var pending = new ExportQueueItem { SourcePath = "Pending.ipt", OutputFolder = "Out" };
            store.Enqueue(succeeded);
            store.Enqueue(failed);
            store.Enqueue(pending);
            store.MarkProcessing(succeeded.Id);
            store.MarkSucceeded(succeeded.Id, "succeeded.dxf");
            store.MarkProcessing(failed.Id);
            store.MarkFailed(failed.Id, "failure");

            Assert.Equal(2, store.ClearCompleted());
            Assert.Equal("Pending", Assert.Single(store.GetItems()).Status);
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void RemoveDeletesSelectedItem()
    {
        var root = CreateRoot();
        try
        {
            var store = new ExportQueueStore(Path.Combine(root, "queue.json"));
            var item = new ExportQueueItem { SourcePath = "Part.ipt", OutputFolder = "Out" };
            store.Enqueue(item);

            Assert.True(store.Remove(item.Id));
            Assert.Empty(store.GetItems());
            Assert.False(store.Remove(item.Id));
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void MarkSucceededStoresOutputPath()
    {
        var root = CreateRoot();
        try
        {
            var store = new ExportQueueStore(Path.Combine(root, "queue.json"));
            var item = new ExportQueueItem { SourcePath = "Part.ipt", OutputFolder = "Out" };
            store.Enqueue(item);
            store.MarkProcessing(item.Id);

            store.MarkSucceeded(item.Id, "part.dxf");

            var saved = Assert.Single(store.GetItems());
            Assert.Equal("Succeeded", saved.Status);
            Assert.Equal("part.dxf", saved.LastOutputPath);
        }
        finally { DeleteRoot(root); }
    }

    [Fact]
    public void LegacyJsonMigrationPreservesItemsAndArchivesSource()
    {
        var root = CreateRoot();
        try
        {
            var path = Path.Combine(root, "queue.json");
            var legacy = new List<ExportQueueItem>
            {
                new() { Id = "legacy-1", SourcePath = "Part.ipt", OutputFolder = "Out", Format = "DXF" }
            };
            using (var stream = File.Create(path))
            {
                new DataContractJsonSerializer(typeof(List<ExportQueueItem>)).WriteObject(stream, legacy);
            }

            var store = new ExportQueueStore(path);
            var migrated = Assert.Single(store.GetItems());
            Assert.Equal(Path.GetFullPath("Part.ipt"), migrated.SourcePath);
            Assert.False(File.Exists(path));
            Assert.Single(Directory.GetFiles(root, "queue.json.migrated-*"));

            var reloaded = new ExportQueueStore(path);
            Assert.Single(reloaded.GetItems());
        }
        finally { DeleteRoot(root); }
    }

    private static string CreateRoot()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExportQueue", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static void DeleteRoot(string root)
    {
        try { Directory.Delete(root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
