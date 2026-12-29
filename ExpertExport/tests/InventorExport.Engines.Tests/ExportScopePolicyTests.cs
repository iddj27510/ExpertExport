using InventorExport.Engines.ExportScope;
using Xunit;

namespace InventorExport.Engines.Tests
{
    public class ExportScopePolicyTests
    {
        [Fact]
        public void NullRequestReturnsInvalidPlanWithActionableError()
        {
            var plan = ExportScopePolicy.CreatePlan(null);

            Assert.False(plan.IsValid);
            Assert.Contains("Export scope request is null.", plan.Errors);
        }

        [Fact]
        public void ActiveDocumentNormalizesExpansionAndOccurrence()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.ActiveDocument,
                Expansion = ExportExpansionKind.RecursiveComponents,
                IncludeSubfolders = true,
                OccurrencePolicy = ExportOccurrencePolicy.EveryOccurrence,
                SuppressedPolicy = ExportSuppressedPolicy.Include
            });

            Assert.False(plan.IsValid);
            Assert.Equal(ExportExpansionKind.None, plan.Expansion);
            Assert.False(plan.IncludeSubfolders);
            Assert.Equal(ExportOccurrencePolicy.UniqueDocuments, plan.OccurrencePolicy);
            Assert.Equal(ExportSuppressedPolicy.Exclude, plan.SuppressedPolicy);
        }

        [Fact]
        public void ActiveAssemblyTreeDefaultsRecursiveUniqueAndSuppressedExcluded()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest { RootKind = ExportRootKind.ActiveAssemblyTree });

            Assert.True(plan.IsValid);
            Assert.Equal(ExportExpansionKind.RecursiveComponents, plan.Expansion);
            Assert.Equal(ExportOccurrencePolicy.UniqueDocuments, plan.OccurrencePolicy);
            Assert.Equal(ExportSuppressedPolicy.Exclude, plan.SuppressedPolicy);
            Assert.True(plan.RequiresPreview);
        }

        [Fact]
        public void FolderRejectsAssemblyExpansion()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.Folder,
                ConfiguredFolder = @"C:\export",
                Expansion = ExportExpansionKind.RecursiveComponents
            });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("FolderAssemblyTrees"));
        }

        [Fact]
        public void FolderAllowsSubfolders()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.Folder,
                ConfiguredFolder = @"C:\export",
                IncludeSubfolders = true
            });

            Assert.True(plan.IsValid);
            Assert.True(plan.IncludeSubfolders);
            Assert.True(plan.RequiresPreview);
        }

        [Fact]
        public void FolderAssemblyTreesRequiresFolder()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest { RootKind = ExportRootKind.FolderAssemblyTrees });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("requires a configured folder"));
        }

        [Fact]
        public void FolderAssemblyTreesDefaultsRecursive()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.FolderAssemblyTrees,
                ConfiguredFolder = @"C:\export"
            });

            Assert.True(plan.IsValid);
            Assert.Equal(ExportExpansionKind.RecursiveComponents, plan.Expansion);
            Assert.True(plan.RequiresPreview);
        }

        [Fact]
        public void SelectedDocumentsRequiresSelection()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest { RootKind = ExportRootKind.SelectedDocuments });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("requires at least one selected document"));
        }

        [Fact]
        public void SelectedDocumentsAllowAssemblyExpansion()
        {
            var request = new ExportScopeRequest
            {
                RootKind = ExportRootKind.SelectedDocuments,
                Expansion = ExportExpansionKind.DirectComponents
            };
            request.SelectedDocumentPaths.Add(@"C:\export\assembly.iam");

            var plan = ExportScopePolicy.CreatePlan(request);

            Assert.True(plan.IsValid);
            Assert.Equal(ExportExpansionKind.DirectComponents, plan.Expansion);
            Assert.True(plan.RequiresPreview);
        }

        [Fact]
        public void OpenDocumentsRejectSubfolders()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.OpenDocuments,
                IncludeSubfolders = true
            });

            Assert.False(plan.IsValid);
        }

        [Fact]
        public void EveryOccurrenceRequiresAssemblyExpansion()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.OpenDocuments,
                OccurrencePolicy = ExportOccurrencePolicy.EveryOccurrence
            });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("EveryOccurrence"));
        }

        [Fact]
        public void SuppressedIncludeRequiresAssemblyExpansion()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.Folder,
                ConfiguredFolder = @"C:\export",
                SuppressedPolicy = ExportSuppressedPolicy.Include
            });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("Suppressed component policy"));
        }

        [Fact]
        public void UnknownRootRejected()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest { RootKind = ExportRootKind.Unknown });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("Unknown export root"));
        }

        [Fact]
        public void InvalidThicknessRangeRejected()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.ActiveDocument,
                ThicknessMin = 3,
                ThicknessMax = 1
            });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("Thickness minimum"));
        }

        [Fact]
        public void FolderAndAssemblyScopesRequirePreview()
        {
            var folder = ExportScopePolicy.CreatePlan(new ExportScopeRequest { RootKind = ExportRootKind.Folder, ConfiguredFolder = @"C:\export" });
            var assembly = ExportScopePolicy.CreatePlan(new ExportScopeRequest { RootKind = ExportRootKind.ActiveAssemblyTree });

            Assert.True(folder.RequiresPreview);
            Assert.True(assembly.RequiresPreview);
        }

        [Fact]
        public void DefaultsAreSheetMetalOnlyAndNotValidOnly()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest { RootKind = ExportRootKind.ActiveDocument });

            Assert.True(plan.SheetMetalOnly);
            Assert.False(plan.ValidOnly);
        }
        [Fact]
        public void ProjectScopeRequiresPreviewAndStopsAtExternalAssemblies()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.Project,
                Expansion = ExportExpansionKind.RecursiveComponents,
                IncludeProjectLibraries = true
            });

            Assert.True(plan.IsValid);
            Assert.True(plan.RequiresPreview);
            Assert.True(plan.IncludeProjectLibraries);
            Assert.True(plan.StopAtExternalReferences);
        }

        [Fact]
        public void ProjectScopeRejectsFolderSubfolderOption()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.Project,
                IncludeSubfolders = true
            });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("always scans"));
        }

        [Fact]
        public void ProjectScopeWithoutExpansionDoesNotAllowEveryOccurrence()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.Project,
                OccurrencePolicy = ExportOccurrencePolicy.EveryOccurrence
            });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("EveryOccurrence"));
        }
}
}
