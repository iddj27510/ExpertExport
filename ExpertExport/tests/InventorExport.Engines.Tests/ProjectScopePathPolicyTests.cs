using System.IO;
using InventorExport.Engines.ExportScope;
using Xunit;

namespace InventorExport.Engines.Tests
{
    public sealed class ProjectScopePathPolicyTests
    {
        [Theory]
        [InlineData("part.ipt", true)]
        [InlineData("assembly.iam", true)]
        [InlineData("drawing.idw", true)]
        [InlineData("drawing.dwg", true)]
        [InlineData("presentation.ipn", true)]
        [InlineData("project.ipj", false)]
        [InlineData("notes.txt", false)]
        public void SupportedProjectDocumentsAreRecognized(string path, bool expected)
        {
            Assert.Equal(expected, ProjectScopePathPolicy.IsSupportedDocument(path));
        }

        [Theory]
        [InlineData("OldVersions")]
        [InlineData("oldversions")]
        [InlineData("Backup")]
        [InlineData("backup_2026")]
        [InlineData("daily_backup")]
        [InlineData(".backup")]
        [InlineData("Temp")]
        [InlineData("tmp_old")]
        [InlineData("~scratch")]
        public void ExcludedProjectSegmentsAreRejected(string segment)
        {
            var root = Path.Combine(Path.GetTempPath(), "ExpertExport_ProjectScope");
            var path = Path.Combine(root, segment, "part.ipt");

            Assert.True(ProjectScopePathPolicy.IsExcluded(path, root));
        }

        [Fact]
        public void WorkspaceRootItselfIsNotExcludedWhenNamedTemp()
        {
            var root = Path.Combine(Path.GetTempPath(), "temp");
            var path = Path.Combine(root, "Parts", "part.ipt");

            Assert.False(ProjectScopePathPolicy.IsExcluded(path, root));
        }

        [Fact]
        public void NormalFolderWithSimilarNameIsNotExcluded()
        {
            var root = Path.Combine(Path.GetTempPath(), "ExpertExport_ProjectScope");
            var path = Path.Combine(root, "Templates", "part.ipt");

            Assert.False(ProjectScopePathPolicy.IsExcluded(path, root));
        }

        [Fact]
        public void RootItselfIsConsideredWithinRoot()
        {
            var root = Path.Combine(Path.GetTempPath(), "ExpertExport_ProjectScope");

            Assert.True(ProjectScopePathPolicy.IsWithinRoot(root, root));
        }

        [Fact]
        public void PathOutsideRootIsNotConsideredWithinRoot()
        {
            var root = Path.Combine(Path.GetTempPath(), "ExpertExport_ProjectScope");
            var outside = Path.Combine(Path.GetTempPath(), "ExpertExport_ProjectScope_Other", "part.ipt");

            Assert.False(ProjectScopePathPolicy.IsWithinRoot(outside, root));
            Assert.True(ProjectScopePathPolicy.IsExcluded(outside, root));
        }

        [Fact]
        public void RootsAreNormalizedAndDeduplicatedCaseInsensitively()
        {
            var root = Path.Combine(Path.GetTempPath(), "ExpertExport_ProjectScope");
            var roots = ProjectScopePathPolicy.NormalizeRoots(new[] { root, root + Path.DirectorySeparatorChar, " " });

            Assert.Single(roots);
            Assert.Equal(root, roots[0]);
        }
    }
}
