using System;
using InventorExport.Engines;
using InventorExport.Engines.ExportScope;
using Xunit;

namespace InventorExport.Engines.Tests
{
    public class AdvancedExportScopePolicyTests
    {
        [Fact]
        public void AdvancedFiltersAreCopiedToPlan()
        {
            var request = new ExportScopeRequest
            {
                RootKind = ExportRootKind.ActiveAssemblyTree,
                ExcludeExternalReferences = true,
                ChangedOnlyAfterUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            };
            request.SelectedOccurrencePaths.Add("root/occurrence");

            var plan = ExportScopePolicy.CreatePlan(request);

            Assert.True(plan.IsValid);
            Assert.True(plan.ExcludeExternalReferences);
            Assert.Equal(request.ChangedOnlyAfterUtc, plan.ChangedOnlyAfterUtc);
            Assert.Contains("root/occurrence", plan.SelectedOccurrencePaths);
        }

        [Fact]
        public void SelectedOccurrenceRequiresExpansion()
        {
            var request = new ExportScopeRequest { RootKind = ExportRootKind.ActiveDocument };
            request.SelectedOccurrencePaths.Add("root/occurrence");

            var plan = ExportScopePolicy.CreatePlan(request);

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("Selected occurrence paths"));
        }

        [Fact]
        public void ExternalCandidateIsRejectedWhenConfigured()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.ActiveDocument,
                ExcludeExternalReferences = true
            });
            var candidate = new ExportCandidate { FullPath = @"C:\src\part.ipt", IsExternalReference = true };

            Assert.False(ExportScopeCandidatePolicy.Matches(candidate, plan));
        }
    }
}
