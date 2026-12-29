using System;
using System.Collections.Generic;
using InventorExport.Core.Platform;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class InventorDocumentUpdaterTests
{
    [Fact]
    public void Update2IsPreferredWhenAvailable()
    {
        var document = new ModernDocument();

        var selected = InventorDocumentUpdater.Update(document);

        Assert.Equal("Update2", selected);
        Assert.Equal(1, document.Update2Calls);
        Assert.Equal(0, document.UpdateCalls);
    }

    [Fact]
    public void LegacyDocumentFallsBackToUpdate()
    {
        var document = new LegacyDocument();

        var selected = InventorDocumentUpdater.Update(document);

        Assert.Equal("Update", selected);
        Assert.Equal(1, document.UpdateCalls);
    }

    [Fact]
    public void NotImplementedUpdate2FallsBackToUpdate()
    {
        var document = new UnsupportedUpdate2Document();

        var selected = InventorDocumentUpdater.Update(document);

        Assert.Equal("Update", selected);
        Assert.Equal(1, document.UpdateCalls);
    }

    [Fact]
    public void RealUpdate2FailureIsNotHiddenByFallback()
    {
        var document = new FailingDocument();

        Assert.Throws<System.Reflection.TargetInvocationException>(() => InventorDocumentUpdater.Update(document));
        Assert.Equal(0, document.UpdateCalls);
    }

    [Fact]
    public void OptionalUpdate2ArgumentsAreMarshalled()
    {
        var document = new OptionalArgumentsDocument();

        var selected = InventorDocumentUpdater.Update(document);

        Assert.Equal("Update2", selected);
        Assert.True(document.ReceivedOptionalFlag);
    }

    private sealed class ModernDocument
    {
        public int Update2Calls { get; private set; }
        public int UpdateCalls { get; private set; }
        public void Update2() => Update2Calls++;
        public void Update() => UpdateCalls++;
    }

    private sealed class LegacyDocument
    {
        public int UpdateCalls { get; private set; }
        public void Update() => UpdateCalls++;
    }

    private sealed class UnsupportedUpdate2Document
    {
        public int UpdateCalls { get; private set; }
        public void Update2() => throw new NotSupportedException();
        public void Update() => UpdateCalls++;
    }

    private sealed class FailingDocument
    {
        public int UpdateCalls { get; private set; }
        public void Update2() => throw new InvalidOperationException("Inventor update failed.");
        public void Update() => UpdateCalls++;
    }

    private sealed class OptionalArgumentsDocument
    {
        public bool ReceivedOptionalFlag { get; private set; }
        public void Update2(bool optionalFlag = true) => ReceivedOptionalFlag = optionalFlag;
    }
}
