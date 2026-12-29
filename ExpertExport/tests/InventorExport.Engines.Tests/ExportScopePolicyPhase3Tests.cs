using InventorExport.Engines.ExportScope;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportScopePolicyPhase3Tests
{
    [Fact]
    public void OpenDocumentsAllowsRecursiveExpansion()
    {
        var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
        {
            RootKind = ExportRootKind.OpenDocuments,
            Expansion = ExportExpansionKind.RecursiveComponents
        });

        Assert.True(plan.IsValid);
        Assert.True(plan.RequiresPreview);
    }

    [Fact]
    public void SelectedDocumentsRequiresAtLeastOnePath()
    {
        var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
        {
            RootKind = ExportRootKind.SelectedDocuments,
            Expansion = ExportExpansionKind.DirectComponents
        });

        Assert.False(plan.IsValid);
        Assert.Contains(plan.Errors, error => error.Contains("requires at least one selected document"));
    }

    [Fact]
    public void FolderScopeRejectsAssemblyExpansion()
    {
        var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
        {
            RootKind = ExportRootKind.Folder,
            ConfiguredFolder = @"D:\fixtures",
            Expansion = ExportExpansionKind.RecursiveComponents
        });

        Assert.False(plan.IsValid);
        Assert.Contains(plan.Errors, error => error.Contains("use FolderAssemblyTrees"));
    }

    [Fact]
    public void FolderAssemblyTreesDefaultsToRecursiveExpansion()
    {
        var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
        {
            RootKind = ExportRootKind.FolderAssemblyTrees,
            ConfiguredFolder = @"D:\fixtures"
        });

        Assert.True(plan.IsValid);
        Assert.Equal(ExportExpansionKind.RecursiveComponents, plan.Expansion);
        Assert.True(plan.RequiresPreview);
    }

    [Fact]
    public void ActiveDocumentForcesNonExpandingUniqueScope()
    {
        var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
        {
            RootKind = ExportRootKind.ActiveDocument,
            Expansion = ExportExpansionKind.RecursiveComponents,
            OccurrencePolicy = ExportOccurrencePolicy.EveryOccurrence,
            SuppressedPolicy = ExportSuppressedPolicy.Include
        });

        Assert.False(plan.IsValid);
        Assert.Contains(plan.Errors, error => error.Contains("cannot use assembly expansion"));
        Assert.Equal(ExportExpansionKind.None, plan.Expansion);
        Assert.Equal(ExportOccurrencePolicy.UniqueDocuments, plan.OccurrencePolicy);
        Assert.Equal(ExportSuppressedPolicy.Exclude, plan.SuppressedPolicy);
    }
}
