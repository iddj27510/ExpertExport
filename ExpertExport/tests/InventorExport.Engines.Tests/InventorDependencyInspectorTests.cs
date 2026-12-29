using System;
using System.Collections.Generic;
using System.IO;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class InventorDependencyInspectorTests
{
    [Fact]
    public void RecursiveApiIsPreferredAndIncludesNestedReferences()
    {
        var nested = new FakeDocument(@"C:\src\nested.ipt");
        var child = new FakeDocument(@"C:\src\child.ipt");
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            AllReferencedDocuments = new List<object> { child, nested },
            HasReferencesMissing = false
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.True(snapshot.UsedRecursiveApi);
        Assert.False(snapshot.UsedFallbackTraversal);
        Assert.False(snapshot.RequiresAttention);
        Assert.Contains(@"C:\src\child.ipt", snapshot.ReferencedDocumentPaths);
        Assert.Contains(@"C:\src\nested.ipt", snapshot.ReferencedDocumentPaths);
        Assert.DoesNotContain(@"C:\src\root.iam", snapshot.ReferencedDocumentPaths);
    }

    [Fact]
    public void LegacyTraversalHandlesCyclesWithoutDuplicates()
    {
        var root = new FakeDocument(@"C:\src\root.iam") { HasReferencesMissing = false };
        var child = new FakeDocument(@"C:\src\child.ipt") { ReferencedDocuments = new List<object> { root } };
        root.ReferencedDocuments = new List<object> { child, child };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.True(snapshot.UsedFallbackTraversal);
        Assert.Single(snapshot.ReferencedDocumentPaths);
        Assert.Contains(@"C:\src\child.ipt", snapshot.ReferencedDocumentPaths);
    }

    [Fact]
    public void ExplicitMissingReferenceFlagBlocksExport()
    {
        var root = new FakeDocument(@"C:\src\root.iam") { HasReferencesMissing = true };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.True(snapshot.MissingReferencesKnown);
        Assert.True(snapshot.RequiresAttention);
    }

    [Fact]
    public void UnresolvedReferenceWithoutPathBlocksExport()
    {
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            AllReferencedDocuments = new List<object> { new FakeDocument(string.Empty) }
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.Equal(1, snapshot.UnresolvedReferenceCount);
        Assert.True(snapshot.RequiresAttention);
    }

    [Fact]
    public void MissingOptionalApisWithFallbackDoNotInventFailure()
    {
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            ReferencedDocuments = new List<object>()
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.False(snapshot.MissingReferencesKnown);
        Assert.False(snapshot.RequiresAttention);
        Assert.Contains(snapshot.Warnings, warning => warning.Contains("HasReferencesMissing", StringComparison.Ordinal));
    }

    [Fact]
    public void CountItemComCollectionFallbackIsSupported()
    {
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            HasReferencesMissing = false,
            AllReferencedDocuments = new CountItemCollection(
                new FakeDocument(@"C:\src\a.ipt"),
                new FakeDocument(@"C:\src\b.ipt"))
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.True(snapshot.UsedRecursiveApi);
        Assert.Equal(2, snapshot.ReferencedDocumentPaths.Count);
    }

    [Fact]
    public void ReferencedFileDescriptorMissingFlagBlocksWhenDocumentFlagUnavailable()
    {
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            ReferencedFileDescriptors = new[] { new FakeFileDescriptor { DocumentFound = false } }
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.True(snapshot.UsedReferencedFileDescriptors);
        Assert.Equal(1, snapshot.DescriptorMissingCount);
        Assert.True(snapshot.RequiresAttention);
    }

    [Fact]
    public void ReferencedFileMissingFlagBlocksExport()
    {
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            HasReferencesMissing = false,
            ReferencedFiles = new[] { new FakeFileDescriptor { ReferenceMissing = true } }
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.True(snapshot.UsedReferencedFiles);
        Assert.Equal(1, snapshot.DescriptorMissingCount);
        Assert.True(snapshot.RequiresAttention);
    }

    [Fact]
    public void FoundReferencedFileDescriptorDoesNotBlockExport()
    {
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            HasReferencesMissing = false,
            ReferencedFileDescriptors = new[] { new FakeFileDescriptor { DocumentFound = true } }
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.True(snapshot.UsedReferencedFileDescriptors);
        Assert.Equal(0, snapshot.DescriptorMissingCount);
        Assert.False(snapshot.RequiresAttention);
    }

    [Fact]
    public void RedirectedReferencedDocumentBlocksEvenWhenDocumentWasFound()
    {
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            HasReferencesMissing = false,
            ReferencedFileDescriptors = new[] { new FakeFileDescriptor { DocumentFound = true, DifferentDocument = true } }
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.Equal(1, snapshot.DescriptorMissingCount);
        Assert.True(snapshot.RequiresAttention);
    }

    [Fact]
    public void ReferencedFileDescriptorWithMissingFilePathBlocksEvenWhenFound()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".ipt");
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            HasReferencesMissing = false,
            ReferencedFileDescriptors = new[] { new FakeFileDescriptor { DocumentFound = true, FullFileName = missingPath } }
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.Equal(1, snapshot.DescriptorMissingCount);
        Assert.True(snapshot.RequiresAttention);
    }

    [Fact]
    public void ReferencedDocumentDescriptorMissingFlagBlocksExport()
    {
        var root = new FakeDocument(@"C:\src\root.iam")
        {
            HasReferencesMissing = false,
            ReferencedDocumentDescriptors = new[] { new FakeDocumentDescriptor { ReferenceMissing = true } }
        };

        var snapshot = InventorDependencyInspector.Inspect(root);

        Assert.True(snapshot.UsedReferencedDocumentDescriptors);
        Assert.Equal(1, snapshot.DescriptorMissingCount);
        Assert.True(snapshot.RequiresAttention);
    }

    [Fact]
    public void ReferencedDocumentPathMismatchBlocksExport()
    {
        var first = Path.GetTempFileName();
        var second = Path.GetTempFileName();
        try
        {
            var root = new FakeDocument(@"C:\src\root.iam")
            {
                HasReferencesMissing = false,
                ReferencedDocumentDescriptors = new[]
                {
                    new FakeDocumentDescriptor
                    {
                        FullDocumentName = first,
                        ReferencedDocument = new FakeDocument(second)
                    }
                }
            };

            var snapshot = InventorDependencyInspector.Inspect(root);

            Assert.Equal(1, snapshot.DescriptorMissingCount);
            Assert.True(snapshot.RequiresAttention);
        }
        finally
        {
            File.Delete(first);
            File.Delete(second);
        }
    }

    [Fact]
    public void MissingDependencyApisFailClosed()
    {
        var snapshot = InventorDependencyInspector.Inspect(new object());

        Assert.False(snapshot.HasDependencySignal);
        Assert.True(snapshot.RequiresAttention);
    }

    private sealed class FakeDocumentDescriptor
    {
        public string FullDocumentName { get; set; } = string.Empty;
        public bool? ReferenceMissing { get; set; }
        public object? ReferencedDocument { get; set; }
        public object? ReferencedFileDescriptor { get; set; }
    }

    private sealed class FakeFileDescriptor
    {
        public string FullFileName { get; set; } = string.Empty;
        public bool? DocumentFound { get; set; }
        public bool? DifferentDocument { get; set; }
        public bool? ReferenceMissing { get; set; }
    }

    private sealed class CountItemCollection
    {
        private readonly object[] _items;

        public CountItemCollection(params object[] items) => _items = items;

        public int Count => _items.Length;
        public object Item(int index) => _items[index - 1];
    }

    private sealed class FakeDocument
    {
        public FakeDocument(string fullFileName) => FullFileName = fullFileName;

        public string FullFileName { get; }
        public object? AllReferencedDocuments { get; set; }
        public object? ReferencedDocuments { get; set; }
        public object? ReferencedFileDescriptors { get; set; }
        public object? ReferencedFiles { get; set; }
        public object? ReferencedDocumentDescriptors { get; set; }
        public bool? HasReferencesMissing { get; set; }
    }
}
