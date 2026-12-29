using System.Collections.Generic;
using InventorExport.Engines.ExportScope;
using Xunit;

namespace InventorExport.Engines.Tests
{
    public class ExportScopeTraversalPolicyTests
    {
        private sealed class TestNode
        {
            public string Path { get; set; } = string.Empty;
            public string OccurrencePath { get; set; } = string.Empty;
            public string ParentAssemblyPath { get; set; } = string.Empty;
            public string ModelState { get; set; } = string.Empty;
            public bool IsAssembly { get; set; }
            public bool Suppressed { get; set; }
            public bool Missing { get; set; }
            public bool SheetMetal { get; set; } = true;
            public bool External { get; set; }
            public string IssueMessage { get; set; } = string.Empty;
            public List<TestNode> Children { get; } = new List<TestNode>();
        }

        private static ExportScopeNodeSnapshot Snapshot(TestNode node) => new()
        {
            DocumentPath = node.Path,
            OccurrencePath = node.OccurrencePath,
            ParentAssemblyPath = node.ParentAssemblyPath,
            ModelState = node.ModelState,
            IsAssembly = node.IsAssembly,
            IsSuppressed = node.Suppressed,
            IsMissing = node.Missing,
            IsSheetMetal = node.SheetMetal,
            IsExternal = node.External,
            IssueMessage = node.IssueMessage
        };

        private static IEnumerable<TestNode> Children(TestNode node) => node.Children;

        private static ExportScopePlan Plan(
            ExportExpansionKind expansion = ExportExpansionKind.RecursiveComponents,
            ExportOccurrencePolicy occurrence = ExportOccurrencePolicy.UniqueDocuments,
            ExportSuppressedPolicy suppressed = ExportSuppressedPolicy.Exclude,
            bool sheetMetalOnly = true,
            int maxDepth = 50,
            bool validOnly = false,
            double? thicknessMin = null,
            double? thicknessMax = null,
            string material = "")
        {
            return ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.OpenDocuments,
                Expansion = expansion,
                OccurrencePolicy = occurrence,
                SuppressedPolicy = suppressed,
                SheetMetalOnly = sheetMetalOnly,
                MaxDepth = maxDepth,
                ValidOnly = validOnly,
                ThicknessMin = thicknessMin,
                ThicknessMax = thicknessMax,
                Material = material
            });
        }

        private static ExportScopeTraversalResult<TestNode> Run(ExportScopePlan plan, params TestNode[] roots)
        {
            var policy = new ExportScopeTraversalPolicy<TestNode>(plan);
            foreach (var root in roots)
                policy.AddRoot(root, Snapshot, Children);
            return policy.Finish();
        }

        private static ExportScopeTraversalResult<TestNode> RunWithRootFolder(ExportScopePlan plan, string rootFolder, params TestNode[] roots)
        {
            var policy = new ExportScopeTraversalPolicy<TestNode>(plan);
            foreach (var root in roots)
                policy.AddRoot(root, Snapshot, Children, rootFolder);
            return policy.Finish();
        }

        private static TestNode Part(string path, string occurrencePath = "", bool sheetMetal = true) => new()
        {
            Path = path,
            OccurrencePath = occurrencePath,
            SheetMetal = sheetMetal
        };

        private static TestNode Assembly(string path, params TestNode[] children)
        {
            var node = new TestNode { Path = path, IsAssembly = true };
            node.Children.AddRange(children);
            return node;
        }

        [Fact]
        public void RecursiveIncludesNestedAndExternal()
        {
            var leaf = Part(@"D:\ExternalLibrary\leaf.ipt", "Root/Sub/Leaf");
            leaf.External = true;
            var sub = Assembly(@"C:\fixtures\sub.iam", leaf);
            var root = Assembly(@"C:\fixtures\root.iam", sub);

            var result = Run(Plan(), root);

            Assert.Single(result.Items);
            Assert.Equal(@"D:\ExternalLibrary\leaf.ipt", result.Items[0].DocumentPath);
            Assert.True(result.Items[0].IsExternal);
            Assert.Empty(result.Issues);
        }

        [Fact]
        public void DirectComponentsStopsAtSubassembly()
        {
            var leaf = Part(@"C:\fixtures\leaf.ipt", "Root/Sub/Leaf");
            var sub = Assembly(@"C:\fixtures\sub.iam", leaf);
            var direct = Part(@"C:\fixtures\direct.ipt", "Root/Direct");
            var root = Assembly(@"C:\fixtures\root.iam", sub, direct);

            var result = Run(Plan(ExportExpansionKind.DirectComponents), root);

            Assert.Single(result.Items);
            Assert.Equal(@"C:\fixtures\direct.ipt", result.Items[0].DocumentPath);
        }

        [Fact]
        public void SuppressedExcludedByDefault()
        {
            var suppressed = Part(@"C:\fixtures\suppressed.ipt", "Root/Suppressed");
            suppressed.Suppressed = true;
            var root = Assembly(@"C:\fixtures\root.iam", suppressed);

            var result = Run(Plan(), root);

            Assert.Empty(result.Items);
            Assert.Empty(result.Issues);
        }

        [Fact]
        public void SuppressedIncludeTraversesBranch()
        {
            var leaf = Part(@"C:\fixtures\leaf.ipt", "Root/Suppressed/Leaf");
            var suppressed = Assembly(@"C:\fixtures\suppressed.iam", leaf);
            suppressed.Suppressed = true;
            var root = Assembly(@"C:\fixtures\root.iam", suppressed);

            var result = Run(Plan(suppressed: ExportSuppressedPolicy.Include), root);

            Assert.Single(result.Items);
            Assert.Equal(@"C:\fixtures\leaf.ipt", result.Items[0].DocumentPath);
        }

        [Fact]
        public void MissingReferenceIssueDoesNotStopSiblings()
        {
            var missing = new TestNode
            {
                Path = @"C:\fixtures\missing.ipt",
                OccurrencePath = "Root/Missing",
                Missing = true
            };
            var valid = Part(@"C:\fixtures\valid.ipt", "Root/Valid");
            var root = Assembly(@"C:\fixtures\root.iam", missing, valid);

            var result = Run(Plan(), root);

            Assert.Single(result.Items);
            Assert.Equal(@"C:\fixtures\valid.ipt", result.Items[0].DocumentPath);
            Assert.Contains(result.Issues, issue => issue.Contains("missing.ipt"));
        }

        [Fact]
        public void UniqueDocumentsAggregatesQuantity()
        {
            var first = Part(@"C:\fixtures\part.ipt", "Root/First");
            var second = Part(@"C:\fixtures\part.ipt", "Root/Second");
            var root = Assembly(@"C:\fixtures\root.iam", first, second);

            var result = Run(Plan(), root);

            var item = Assert.Single(result.Items);
            Assert.Equal(2, item.Qty);
            Assert.Equal(new[] { "Root/First", "Root/Second" }, item.OccurrencePaths);
        }

        [Fact]
        public void EveryOccurrenceKeepsSeparateItems()
        {
            var first = Part(@"C:\fixtures\part.ipt", "Root/First");
            var second = Part(@"C:\fixtures\part.ipt", "Root/Second");
            var root = Assembly(@"C:\fixtures\root.iam", first, second);

            var result = Run(Plan(occurrence: ExportOccurrencePolicy.EveryOccurrence), root);

            Assert.Equal(2, result.Items.Count);
            Assert.All(result.Items, item => Assert.Equal(1, item.Qty));
            Assert.Equal(new[] { "Root/First", "Root/Second" }, new[] { result.Items[0].OccurrencePath, result.Items[1].OccurrencePath });
        }

        [Fact]
        public void CycleDetectedAndTerminates()
        {
            var root = Assembly(@"C:\fixtures\a.iam");
            var child = Assembly(@"C:\fixtures\b.iam", root);
            root.Children.Add(child);

            var result = Run(Plan(), root);

            Assert.Empty(result.Items);
            Assert.Contains(result.Issues, issue => issue.Contains("cycle"));
        }

        [Fact]
        public void MaxDepthStopsRecursion()
        {
            var leaf = Part(@"C:\fixtures\leaf.ipt", "Root/Sub/Leaf");
            var sub = Assembly(@"C:\fixtures\sub.iam", leaf);
            var root = Assembly(@"C:\fixtures\root.iam", sub);

            var result = Run(Plan(maxDepth: 1), root);

            Assert.Empty(result.Items);
            Assert.Empty(result.Issues);
        }

        [Fact]
        public void SheetMetalOnlyFiltersNonSheetMetal()
        {
            var standard = Part(@"C:\fixtures\standard.ipt", "Root/Standard", sheetMetal: false);
            var sheet = Part(@"C:\fixtures\sheet.ipt", "Root/Sheet");
            var root = Assembly(@"C:\fixtures\root.iam", standard, sheet);

            var result = Run(Plan(), root);

            var item = Assert.Single(result.Items);
            Assert.Equal(@"C:\fixtures\sheet.ipt", item.DocumentPath);
        }

        [Fact]
        public void ExternalReferenceOutsideRootIsIncluded()
        {
            var external = Part(@"E:\Library\external.ipt", "Root/External");
            external.External = true;
            var root = Assembly(@"C:\fixtures\root.iam", external);

            var result = Run(Plan(), root);

            var item = Assert.Single(result.Items);
            Assert.Equal(@"E:\Library\external.ipt", item.DocumentPath);
            Assert.True(item.IsExternal);
        }

        [Fact]
        public void RootFolderMarksOutsidePathExternal()
        {
            var external = Part(@"D:\ExternalLibrary\leaf.ipt", "Root/External");
            var root = Assembly(@"C:\fixtures\root.iam", external);

            var result = RunWithRootFolder(Plan(), @"C:\fixtures", root);

            var item = Assert.Single(result.Items);
            Assert.Equal(@"D:\ExternalLibrary\leaf.ipt", item.DocumentPath);
            Assert.True(item.IsExternal);
        }

        [Fact]
        public void UnicodePathPreserved()
        {
            const string path = @"C:\fixtures\Система\Деталь.ipt";
            var root = Assembly(@"C:\fixtures\root.iam", Part(path, "Root/Деталь"));

            var result = Run(Plan(), root);

            Assert.Equal(path, Assert.Single(result.Items).DocumentPath);
        }

        [Fact]
        public void CandidateFilterThicknessRange()
        {
            var plan = Plan(thicknessMin: 2, thicknessMax: 4);
            var candidate = new ExportCandidate { FullPath = @"C:\fixtures\part.ipt", ThicknessMm = 3 };

            Assert.True(ExportScopeCandidatePolicy.Matches(candidate, plan));
            candidate.ThicknessMm = 5;
            Assert.False(ExportScopeCandidatePolicy.Matches(candidate, plan));
        }

        [Fact]
        public void CandidateFilterMaterial()
        {
            var plan = Plan(material: "Steel");
            var candidate = new ExportCandidate { FullPath = @"C:\fixtures\part.ipt", ThicknessMm = 3, Material = " steel " };

            Assert.True(ExportScopeCandidatePolicy.Matches(candidate, plan));
            candidate.Material = "Aluminum";
            Assert.False(ExportScopeCandidatePolicy.Matches(candidate, plan));
        }

        [Fact]
        public void ValidOnlyRejectsZeroThickness()
        {
            var plan = Plan(validOnly: true);
            var candidate = new ExportCandidate { FullPath = @"C:\fixtures\part.ipt", ThicknessMm = 0 };

            Assert.False(ExportScopeCandidatePolicy.Matches(candidate, plan));
            candidate.ThicknessMm = 1;
            Assert.True(ExportScopeCandidatePolicy.Matches(candidate, plan));
        }

        [Fact]
        public void EmptyRootsProducesNoItems()
        {
            var result = Run(Plan());

            Assert.Empty(result.Items);
            Assert.Empty(result.Issues);
        }

        [Fact]
        public void InvalidMaximumDepthIsRejected()
        {
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.ActiveAssemblyTree,
                MaxDepth = 0
            });

            Assert.False(plan.IsValid);
            Assert.Contains(plan.Errors, error => error.Contains("Maximum assembly depth"));
        }
        [Fact]
        public void ProjectScopeDoesNotExpandExternalAssemblyReferences()
        {
            var externalLeaf = Part(@"D:\ExternalLibrary\leaf.ipt", "Root/External/Leaf");
            var externalAssembly = Assembly(@"D:\ExternalLibrary\external.iam", externalLeaf);
            var direct = Part(@"C:\fixtures\direct.ipt", "Root/Direct");
            var root = Assembly(@"C:\fixtures\root.iam", externalAssembly, direct);
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.Project,
                Expansion = ExportExpansionKind.RecursiveComponents,
                SheetMetalOnly = true
            });

            var result = RunWithRootFolder(plan, @"C:\fixtures", root);

            var item = Assert.Single(result.Items);
            Assert.Equal(@"C:\fixtures\direct.ipt", item.DocumentPath);
            Assert.Contains(result.Issues, issue => issue.Contains("External assembly reference") && issue.Contains("external.iam"));
        }

        [Fact]
        public void ProjectScopeSkipsReferencesInsideExcludedProjectDirectories()
        {
            var excluded = Part(@"C:\fixtures\OldVersions\old.ipt", "Root/Old");
            var direct = Part(@"C:\fixtures\direct.ipt", "Root/Direct");
            var root = Assembly(@"C:\fixtures\root.iam", excluded, direct);
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.Project,
                Expansion = ExportExpansionKind.RecursiveComponents,
                SheetMetalOnly = true
            });
            plan.ReferenceRoots.Add(@"C:\fixtures");

            var result = RunWithRootFolder(plan, @"C:\fixtures", root);

            var item = Assert.Single(result.Items);
            Assert.Equal(@"C:\fixtures\direct.ipt", item.DocumentPath);
            Assert.Contains(result.Issues, issue => issue.Contains("Excluded project path was skipped") && issue.Contains("OldVersions"));
        }

        [Fact]
        public void ProjectScopeAllowsAssemblyReferencesInsideAnyProjectRoot()
        {
            var libraryLeaf = Part(@"D:\Library\leaf.ipt", "Root/Library/Leaf");
            var libraryAssembly = Assembly(@"D:\Library\library.iam", libraryLeaf);
            var direct = Part(@"C:\fixtures\direct.ipt", "Root/Direct");
            var root = Assembly(@"C:\fixtures\root.iam", libraryAssembly, direct);
            var plan = ExportScopePolicy.CreatePlan(new ExportScopeRequest
            {
                RootKind = ExportRootKind.Project,
                Expansion = ExportExpansionKind.RecursiveComponents,
                SheetMetalOnly = true
            });
            plan.ReferenceRoots.Add(@"C:\fixtures");
            plan.ReferenceRoots.Add(@"D:\Library");

            var result = RunWithRootFolder(plan, @"C:\fixtures", root);

            Assert.Equal(2, result.Items.Count);
            Assert.All(result.Items, item => Assert.False(item.IsExternal));
            Assert.DoesNotContain(result.Issues, issue => issue.Contains("External assembly reference"));
        }
}
}
