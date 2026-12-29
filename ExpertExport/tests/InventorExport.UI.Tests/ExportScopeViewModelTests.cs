using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using InventorExport.Core;
using InventorExport.Engines;
using InventorExport.Engines.ExportScope;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class ExportScopeViewModelTests
{
    [Fact]
    public void PreviewPassesThicknessFilterToScopeRequest()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport_ScopeVm_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var settings = new UserSettings(Path.Combine(root, "settings.json"));
            var collector = new RecordingCollector();
            var viewModel = new ExportScopeViewModel(collector, settings);
            viewModel.SelectedRootOption = viewModel.RootOptions[0];
            viewModel.ThicknessMinMmText = "2";
            viewModel.ThicknessMaxMmText = "4";

            viewModel.Preview();

            Assert.NotNull(collector.LastOptions);
            Assert.NotNull(collector.LastOptions!.Scope);
            Assert.Equal(2.0, collector.LastOptions.Scope!.ThicknessMin);
            Assert.Equal(4.0, collector.LastOptions.Scope.ThicknessMax);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    private sealed class RecordingCollector : IDocumentCollector
    {
        public CandidateCollectionOptions? LastOptions { get; private set; }

        public CandidateCollectionResult Collect(CandidateCollectionOptions options)
        {
            LastOptions = options;
            return new CandidateCollectionResult(
                Array.Empty<ExportCandidate>(), Array.Empty<CandidateCollectionIssue>(), 0);
        }

        public CandidateCollectionResult CollectSmart(CandidateCollectionOptions options, IEnumerable<string>? recentFolders = null) =>
            Collect(options);

        public CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options) =>
            Collect(options);
    }

    [Fact]
    public void ProjectScopePreviewIncludesProjectLibrariesAndStatus()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport_ScopeVm_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var settings = new UserSettings(Path.Combine(root, "settings.json"));
            var collector = new RecordingCollector();
            var provider = new RecordingProjectStatusProvider();
            var viewModel = new ExportScopeViewModel(collector, settings, provider);
            viewModel.SelectedRootOption = viewModel.RootOptions.Single(option => option.Value == ExportRootKind.Project);
            viewModel.IncludeProjectLibraries = true;

            viewModel.Preview();

            Assert.NotNull(collector.LastOptions);
            Assert.NotNull(collector.LastOptions!.Scope);
            Assert.Equal(ExportRootKind.Project, collector.LastOptions.Scope!.RootKind);
            Assert.True(collector.LastOptions.Scope.IncludeProjectLibraries);
            Assert.True(ExportScopePolicy.CreatePlan(collector.LastOptions.Scope).RequiresPreview);
            Assert.True(provider.CallCount > 0);
            Assert.True(viewModel.IsProjectScope);
            Assert.True(viewModel.ExcludeExternalReferences);
            Assert.Equal("RuntimeFixtureProject", viewModel.ProjectStatus.ProjectName);
            Assert.True(viewModel.ProjectStatus.IsNetworkWorkspace);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    [Fact]
    public void ProjectScopeWithoutProviderReportsNoActiveProject()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport_ScopeVm_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var settings = new UserSettings(Path.Combine(root, "settings.json"));
            var viewModel = new ExportScopeViewModel(new RecordingCollector(), settings);
            viewModel.SelectedRootOption = viewModel.RootOptions.Single(option => option.Value == ExportRootKind.Project);

            Assert.False(viewModel.ProjectStatus.IsActive);
            Assert.Contains("No active", viewModel.ProjectStatus.Message);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    private sealed class RecordingProjectStatusProvider : IActiveProjectStatusProvider
    {
        public int CallCount { get; private set; }

        public InventorProjectStatus GetActiveProjectStatus()
        {
            CallCount++;
            return new InventorProjectStatus
            {
                IsActive = true,
                ProjectName = "RuntimeFixtureProject",
                ProjectFilePath = @"D:\fixtures\RuntimeFixtureProject.ipj",
                WorkspacePath = @"\\server\share\RuntimeFixtureProject",
                ProjectPathCount = 2,
                IsNetworkWorkspace = true,
                Message = "Active project workspace is a network path."
            };
        }
    }
}
