using System;
using System.Collections.Generic;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class SmartSourcePolicyTests
{
    private static OpenDocumentSnapshot Doc(string path, InventorDocumentKind kind, bool active = false, bool saved = true) => new()
    {
        FullPath = path,
        DisplayName = path,
        Kind = kind,
        IsActive = active,
        IsSaved = saved
    };

    [Fact]
    public void NothingOpenUsesConfiguredFolder()
    {
        var decision = SmartSourcePolicy.Decide(new InventorDocumentState(Array.Empty<OpenDocumentSnapshot>()), @"C:\configured", Array.Empty<string>(), _ => true);
        Assert.Equal(SourceMode.FolderScan, decision.SourceMode);
        Assert.Equal(@"C:\configured", decision.FolderPath);
        Assert.Equal("CONFIGURED_FOLDER_FALLBACK", decision.ReasonCode);
    }

    [Fact]
    public void NothingOpenUsesRecentFolderOnlyWhenConfiguredFolderIsInvalid()
    {
        var decision = SmartSourcePolicy.Decide(new InventorDocumentState(Array.Empty<OpenDocumentSnapshot>()), @"C:\missing", new[] { @"C:\recent" }, path => path == @"C:\recent");
        Assert.Equal(SourceMode.FolderScan, decision.SourceMode);
        Assert.Equal(@"C:\recent", decision.FolderPath);
        Assert.True(decision.UsedRecentFolder);
        Assert.Equal("RECENT_FOLDER_FALLBACK", decision.ReasonCode);
    }

    [Fact]
    public void NothingOpenWithoutAnyValidFolderReturnsIssue()
    {
        var decision = SmartSourcePolicy.Decide(new InventorDocumentState(Array.Empty<OpenDocumentSnapshot>()), "", Array.Empty<string>(), _ => false);
        Assert.Equal(SourceMode.None, decision.SourceMode);
        Assert.Equal("NO_SOURCE_AVAILABLE", decision.ReasonCode);
    }

    [Theory]
    [InlineData(InventorDocumentKind.Part, "ACTIVE_PART")]
    [InlineData(InventorDocumentKind.Assembly, "ACTIVE_ASSEMBLY")]
    public void ActiveEligibleDocumentWins(InventorDocumentKind kind, string code)
    {
        var state = new InventorDocumentState(new[] { Doc("active", kind, true), Doc("other", InventorDocumentKind.Part) });
        var decision = SmartSourcePolicy.Decide(state, "", Array.Empty<string>(), _ => false);
        Assert.Equal(SourceMode.ActiveDocument, decision.SourceMode);
        Assert.Equal("active", decision.DocumentPath);
        Assert.Equal(code, decision.ReasonCode);
    }

    [Theory]
    [InlineData(InventorDocumentKind.Part)]
    [InlineData(InventorDocumentKind.Assembly)]
    public void SoleEligibleDocumentIsUsedWhenNothingIsActive(InventorDocumentKind kind)
    {
        var state = new InventorDocumentState(new[] { Doc("only", kind) });
        var decision = SmartSourcePolicy.Decide(state, "", Array.Empty<string>(), _ => false);
        Assert.Equal(SourceMode.ActiveDocument, decision.SourceMode);
        Assert.Equal("only", decision.DocumentPath);
        Assert.Equal("SOLE_ELIGIBLE_DOCUMENT", decision.ReasonCode);
    }

    [Theory]
    [InlineData(InventorDocumentKind.Drawing)]
    [InlineData(InventorDocumentKind.Presentation)]
    [InlineData(InventorDocumentKind.Unknown)]
    public void UnsupportedActiveDocumentNeverExportsItself(InventorDocumentKind kind)
    {
        var state = new InventorDocumentState(new[] { Doc("unsupported", kind, true), Doc("part", InventorDocumentKind.Part) });
        var decision = SmartSourcePolicy.Decide(state, "", Array.Empty<string>(), _ => false);
        Assert.Equal(SourceMode.ActiveDocument, decision.SourceMode);
        Assert.Equal("part", decision.DocumentPath);
        Assert.Equal("SOLE_ELIGIBLE_WITH_UNSUPPORTED_ACTIVE", decision.ReasonCode);
    }

    [Fact]
    public void MultipleEligibleDocumentsWithoutActiveDocumentRequireUserChoice()
    {
        var state = new InventorDocumentState(new[] { Doc("part", InventorDocumentKind.Part), Doc("assembly", InventorDocumentKind.Assembly) });
        var decision = SmartSourcePolicy.Decide(state, @"C:\configured", Array.Empty<string>(), _ => true);
        Assert.Equal(SourceMode.None, decision.SourceMode);
        Assert.Equal("AMBIGUOUS_OPEN_DOCUMENTS", decision.ReasonCode);
    }

    [Fact]
    public void MultipleEligibleDocumentsWithActiveDrawingRequireUserChoice()
    {
        var state = new InventorDocumentState(new[] { Doc("part", InventorDocumentKind.Part), Doc("assembly", InventorDocumentKind.Assembly), Doc("drawing", InventorDocumentKind.Drawing, true) });
        var decision = SmartSourcePolicy.Decide(state, @"C:\configured", Array.Empty<string>(), _ => true);
        Assert.Equal(SourceMode.None, decision.SourceMode);
        Assert.Equal("AMBIGUOUS_OPEN_DOCUMENTS", decision.ReasonCode);
    }

    [Fact]
    public void ActiveUnsavedDocumentReturnsClearIssue()
    {
        var state = new InventorDocumentState(new[] { Doc("part", InventorDocumentKind.Part, true, false) });
        var decision = SmartSourcePolicy.Decide(state, @"C:\configured", Array.Empty<string>(), _ => true);
        Assert.Equal(SourceMode.None, decision.SourceMode);
        Assert.Equal("ACTIVE_DOCUMENT_UNSAVED", decision.ReasonCode);
    }

    [Fact]
    public void ActiveNonSheetMetalPartDoesNotFallBackToFolder()
    {
        var state = new InventorDocumentState(new[] { Doc("part", InventorDocumentKind.Part, true) });
        var decision = SmartSourcePolicy.Decide(state, @"C:\configured", Array.Empty<string>(), _ => true);
        Assert.Equal(SourceMode.ActiveDocument, decision.SourceMode);
        Assert.Equal("part", decision.DocumentPath);
    }

    [Theory]
    [InlineData(InventorDocumentKind.Drawing, true)]
    [InlineData(InventorDocumentKind.Drawing, false)]
    [InlineData(InventorDocumentKind.Presentation, true)]
    [InlineData(InventorDocumentKind.Presentation, false)]
    public void OnlyUnsupportedDocumentUsesFolderFallback(InventorDocumentKind kind, bool active)
    {
        var state = new InventorDocumentState(new[] { Doc("unsupported", kind, active) });
        var decision = SmartSourcePolicy.Decide(state, @"C:\configured", Array.Empty<string>(), _ => true);
        Assert.Equal(SourceMode.FolderScan, decision.SourceMode);
        Assert.Equal(@"C:\configured", decision.FolderPath);
        Assert.Equal("CONFIGURED_FOLDER_FALLBACK", decision.ReasonCode);
    }

    [Fact]
    public void MultipleDocumentsWithOneEligibleAndNoActiveUseSoleEligible()
    {
        var state = new InventorDocumentState(new[]
        {
            Doc("part", InventorDocumentKind.Part),
            Doc("drawing", InventorDocumentKind.Drawing),
            Doc("presentation", InventorDocumentKind.Presentation)
        });
        var decision = SmartSourcePolicy.Decide(state, @"C:\configured", Array.Empty<string>(), _ => true);
        Assert.Equal(SourceMode.ActiveDocument, decision.SourceMode);
        Assert.Equal("part", decision.DocumentPath);
        Assert.Equal("SOLE_ELIGIBLE_DOCUMENT", decision.ReasonCode);
    }

    [Fact]
    public void SoleUnsavedEligibleDocumentReturnsClearIssue()
    {
        var state = new InventorDocumentState(new[] { Doc("part", InventorDocumentKind.Part, saved: false) });
        var decision = SmartSourcePolicy.Decide(state, @"C:\configured", Array.Empty<string>(), _ => true);
        Assert.Equal(SourceMode.None, decision.SourceMode);
        Assert.Equal("SOLE_DOCUMENT_UNSAVED", decision.ReasonCode);
    }
}