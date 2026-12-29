using System;
using System.IO;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests
{
    public class SmartSourcePolicyMatrixTests
    {
        private static readonly string ConfiguredFolder = AppContext.BaseDirectory;
        private static readonly string RecentFolder = AppContext.BaseDirectory;
        private static readonly string MissingFolder = Path.Combine(AppContext.BaseDirectory, "missing-smart-folder");

        private static OpenDocumentSnapshot Doc(string fileName, InventorDocumentKind kind, bool active = false, bool saved = true)
        {
            return new OpenDocumentSnapshot
            {
                FullPath = Path.Combine(@"C:\fixtures", fileName),
                DisplayName = Path.GetFileNameWithoutExtension(fileName),
                Kind = kind,
                IsActive = active,
                IsSaved = saved
            };
        }

        private static void AssertDecision(OpenDocumentSnapshot[] documents, SourceMode expectedMode, string expectedReason, string configuredFolder = "", string[]? recentFolders = null)
        {
            var decision = SmartSourcePolicy.Decide(new InventorDocumentState(documents), configuredFolder, recentFolders ?? Array.Empty<string>(), null!);
            Assert.Equal(expectedMode, decision.SourceMode);
            Assert.Equal(expectedReason, decision.ReasonCode);
        }

        [Fact]
        public void NoDocumentsUseConfiguredFolder()
        {
            AssertDecision(Array.Empty<OpenDocumentSnapshot>(), SourceMode.FolderScan, "CONFIGURED_FOLDER_FALLBACK", ConfiguredFolder);
        }

        [Fact]
        public void NoDocumentsUseRecentFolder()
        {
            AssertDecision(Array.Empty<OpenDocumentSnapshot>(), SourceMode.FolderScan, "RECENT_FOLDER_FALLBACK", MissingFolder, new[] { RecentFolder });
        }

        [Fact]
        public void SoleDrawingActiveUsesRecentFolder()
        {
            AssertDecision(new[] { Doc("drawing.idw", InventorDocumentKind.Drawing, true) }, SourceMode.FolderScan, "RECENT_FOLDER_FALLBACK", MissingFolder, new[] { RecentFolder });
        }

        [Fact]
        public void SoleDrawingActiveWithoutFolderStops()
        {
            AssertDecision(new[] { Doc("drawing.idw", InventorDocumentKind.Drawing, true) }, SourceMode.None, "NO_SOURCE_AVAILABLE");
        }

        [Fact]
        public void SoleDrawingInactiveWithoutFolderStops()
        {
            AssertDecision(new[] { Doc("drawing.idw", InventorDocumentKind.Drawing) }, SourceMode.None, "NO_SOURCE_AVAILABLE");
        }

        [Fact]
        public void SolePresentationActiveUsesRecentFolder()
        {
            AssertDecision(new[] { Doc("presentation.ipn", InventorDocumentKind.Presentation, true) }, SourceMode.FolderScan, "RECENT_FOLDER_FALLBACK", MissingFolder, new[] { RecentFolder });
        }

        [Fact]
        public void SolePresentationActiveWithoutFolderStops()
        {
            AssertDecision(new[] { Doc("presentation.ipn", InventorDocumentKind.Presentation, true) }, SourceMode.None, "NO_SOURCE_AVAILABLE");
        }

        [Fact]
        public void SolePresentationInactiveWithoutFolderStops()
        {
            AssertDecision(new[] { Doc("presentation.ipn", InventorDocumentKind.Presentation) }, SourceMode.None, "NO_SOURCE_AVAILABLE");
        }

        [Fact]
        public void MultipleDocumentsNoActiveWithSolePartChoosesPart()
        {
            var part = Doc("part.ipt", InventorDocumentKind.Part);
            var drawing = Doc("drawing.idw", InventorDocumentKind.Drawing);
            var presentation = Doc("presentation.ipn", InventorDocumentKind.Presentation);
            AssertDecision(new[] { part, drawing, presentation }, SourceMode.ActiveDocument, "SOLE_ELIGIBLE_DOCUMENT");
        }

        [Fact]
        public void MultipleDocumentsNoActiveWithSoleAssemblyChoosesAssembly()
        {
            var assembly = Doc("assembly.iam", InventorDocumentKind.Assembly);
            var drawing = Doc("drawing.idw", InventorDocumentKind.Drawing);
            AssertDecision(new[] { assembly, drawing }, SourceMode.ActiveDocument, "SOLE_ELIGIBLE_DOCUMENT");
        }

        [Fact]
        public void MultipleDocumentsNoActiveWithNoEligibleUsesConfiguredFolder()
        {
            var drawing = Doc("drawing.idw", InventorDocumentKind.Drawing);
            var presentation = Doc("presentation.ipn", InventorDocumentKind.Presentation);
            AssertDecision(new[] { drawing, presentation }, SourceMode.FolderScan, "CONFIGURED_FOLDER_FALLBACK", ConfiguredFolder);
        }

        [Fact]
        public void MultipleDocumentsNoActiveWithNoEligibleUsesRecentFolder()
        {
            var drawing = Doc("drawing.idw", InventorDocumentKind.Drawing);
            var presentation = Doc("presentation.ipn", InventorDocumentKind.Presentation);
            AssertDecision(new[] { drawing, presentation }, SourceMode.FolderScan, "RECENT_FOLDER_FALLBACK", MissingFolder, new[] { RecentFolder });
        }

        [Fact]
        public void ActivePresentationWithSolePartChoosesPart()
        {
            var part = Doc("part.ipt", InventorDocumentKind.Part);
            var presentation = Doc("presentation.ipn", InventorDocumentKind.Presentation, true);
            AssertDecision(new[] { part, presentation }, SourceMode.ActiveDocument, "SOLE_ELIGIBLE_WITH_UNSUPPORTED_ACTIVE");
        }

        [Fact]
        public void ActivePresentationWithSoleAssemblyChoosesAssembly()
        {
            var assembly = Doc("assembly.iam", InventorDocumentKind.Assembly);
            var presentation = Doc("presentation.ipn", InventorDocumentKind.Presentation, true);
            AssertDecision(new[] { assembly, presentation }, SourceMode.ActiveDocument, "SOLE_ELIGIBLE_WITH_UNSUPPORTED_ACTIVE");
        }

        [Fact]
        public void ActivePresentationWithMultipleEligibleIsAmbiguous()
        {
            var part = Doc("part.ipt", InventorDocumentKind.Part);
            var assembly = Doc("assembly.iam", InventorDocumentKind.Assembly);
            var presentation = Doc("presentation.ipn", InventorDocumentKind.Presentation, true);
            AssertDecision(new[] { part, assembly, presentation }, SourceMode.None, "AMBIGUOUS_OPEN_DOCUMENTS");
        }

        [Fact]
        public void ActivePresentationWithNoEligibleUsesConfiguredFolder()
        {
            var presentation = Doc("presentation.ipn", InventorDocumentKind.Presentation, true);
            var drawing = Doc("drawing.idw", InventorDocumentKind.Drawing);
            AssertDecision(new[] { presentation, drawing }, SourceMode.FolderScan, "CONFIGURED_FOLDER_FALLBACK", ConfiguredFolder);
        }

        [Fact]
        public void ActivePartWinsOverConfiguredFolder()
        {
            AssertDecision(new[] { Doc("part.ipt", InventorDocumentKind.Part, true) }, SourceMode.ActiveDocument, "ACTIVE_PART", ConfiguredFolder);
        }

        [Fact]
        public void ActiveAssemblyWinsOverConfiguredFolder()
        {
            AssertDecision(new[] { Doc("assembly.iam", InventorDocumentKind.Assembly, true) }, SourceMode.ActiveDocument, "ACTIVE_ASSEMBLY", ConfiguredFolder);
        }

        [Fact]
        public void ActiveDrawingWithSolePartWinsOverConfiguredFolder()
        {
            var part = Doc("part.ipt", InventorDocumentKind.Part);
            var drawing = Doc("drawing.idw", InventorDocumentKind.Drawing, true);
            AssertDecision(new[] { part, drawing }, SourceMode.ActiveDocument, "SOLE_ELIGIBLE_WITH_UNSUPPORTED_ACTIVE", ConfiguredFolder);
        }

        [Fact]
        public void ActiveDrawingWithMultipleEligibleIsAmbiguousDespiteConfiguredFolder()
        {
            var part = Doc("part.ipt", InventorDocumentKind.Part);
            var assembly = Doc("assembly.iam", InventorDocumentKind.Assembly);
            var drawing = Doc("drawing.idw", InventorDocumentKind.Drawing, true);
            AssertDecision(new[] { part, assembly, drawing }, SourceMode.None, "AMBIGUOUS_OPEN_DOCUMENTS", ConfiguredFolder);
        }

        [Fact]
        public void AmbiguousDecisionExposesEligibleDocumentsAndFolderChoice()
        {
            var part = Doc("part.ipt", InventorDocumentKind.Part);
            var assembly = Doc("assembly.iam", InventorDocumentKind.Assembly);
            var decision = SmartSourcePolicy.Decide(new InventorDocumentState(new[] { part, assembly }), ConfiguredFolder, Array.Empty<string>(), _ => true);

            Assert.Equal(SourceMode.None, decision.SourceMode);
            Assert.Equal("AMBIGUOUS_OPEN_DOCUMENTS", decision.ReasonCode);
            Assert.Equal(2, decision.EligibleDocuments.Count);
            Assert.Contains(decision.EligibleDocuments, document => document.FullPath.EndsWith("part.ipt", StringComparison.OrdinalIgnoreCase));
            Assert.Contains(decision.EligibleDocuments, document => document.FullPath.EndsWith("assembly.iam", StringComparison.OrdinalIgnoreCase));
            Assert.True(decision.FolderFallbackAvailable);
            Assert.Equal(ConfiguredFolder, decision.FolderPath);
        }

        [Fact]
        public void AmbiguousDecisionWithoutConfiguredFolderDoesNotOfferFolderScan()
        {
            var part = Doc("part.ipt", InventorDocumentKind.Part);
            var assembly = Doc("assembly.iam", InventorDocumentKind.Assembly);
            var decision = SmartSourcePolicy.Decide(new InventorDocumentState(new[] { part, assembly }), MissingFolder, Array.Empty<string>(), _ => false);

            Assert.False(decision.FolderFallbackAvailable);
            Assert.Equal(string.Empty, decision.FolderPath);
        }

        [Fact]
        public void UnknownOnlyDocumentStops()
        {
            AssertDecision(new[] { Doc("unknown.xxx", InventorDocumentKind.Unknown) }, SourceMode.None, "NO_SOURCE_AVAILABLE");
        }
    }
}