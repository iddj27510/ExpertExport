using System;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class DocumentReopenSafetyTests
{
    [Fact]
    public void CleanDocumentCanBeReopened()
    {
        DocumentReopenSafety.EnsureSafeToReopen(() => false, "DXF");
    }

    [Fact]
    public void ModifiedDocumentIsNotClosedAndReopened()
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            DocumentReopenSafety.EnsureSafeToReopen(() => true, "STEP"));

        Assert.Contains("unsaved changes", error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void UnknownModifiedStateFailsClosed()
    {
        var error = Assert.Throws<InvalidOperationException>(() =>
            DocumentReopenSafety.EnsureSafeToReopen(
                () => throw new InvalidOperationException("COM property unavailable"),
                "PDF"));

        Assert.Contains("cannot verify", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.IsType<InvalidOperationException>(error.InnerException);
    }
}
