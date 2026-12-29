using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IOPath = System.IO.Path;
using Inventor;
using InventorExport.Core;
using InventorExport.Core.Platform;
using InventorExport.Engines;
using InventorExport.Engines.ExportScope;

namespace InventorExport.AddIn;

internal sealed class InventorDocumentCollector : IAsyncDocumentCollector, IActiveDocumentStatusProvider, IActiveProjectStatusProvider
{
    private const string SheetMetalSubType = "{9C464203-9BAE-11D3-8BAD-0060B0CE6BB4}";
    private const string DesignTrackingPropertySet = "{32853F0F-3444-11D1-9E93-0060B03C1CA6}";
    private readonly dynamic _application;

    public InventorDocumentCollector(dynamic application)
    {
        _application = application ?? throw new ArgumentNullException(nameof(application));
    }

    public bool HasActiveDocument
    {
        get
        {
            InventorThreadGuard.Assert();
            try { return _application.ActiveDocument is not null; }
            catch { return false; }
        }
    }

    public InventorProjectStatus GetActiveProjectStatus()
    {
        InventorThreadGuard.Assert();
        var status = new InventorProjectStatus();
        dynamic? project = null;
        try
        {
            project = _application.DesignProjectManager?.ActiveDesignProject;
        }
        catch (Exception ex)
        {
            status.Message = "Active Inventor project is not accessible: " + ex.Message;
            return status;
        }

        if (project is null)
        {
            status.Message = "No active Inventor project.";
            return status;
        }

        status.IsActive = true;
        try { status.ProjectName = Convert.ToString(project.InternalName) ?? string.Empty; } catch { }
        try { status.ProjectFilePath = Convert.ToString(project.FullFileName) ?? string.Empty; } catch { }
        try { status.WorkspacePath = ResolveProjectPath((object)project, Convert.ToString((object)project.WorkspacePath) ?? string.Empty); } catch { }
        if (string.IsNullOrWhiteSpace(status.ProjectName))
        {
            try { status.ProjectName = System.IO.Path.GetFileNameWithoutExtension(status.ProjectFilePath) ?? string.Empty; } catch { }
        }

        var paths = ReadProjectPaths(project);
        status.ProjectPathCount = paths.Count;
        status.IsNetworkWorkspace = !string.IsNullOrWhiteSpace(status.WorkspacePath) &&
                                    (status.WorkspacePath.StartsWith("\\\\", StringComparison.Ordinal) ||
                                     status.WorkspacePath.StartsWith("//", StringComparison.Ordinal));
        if (string.IsNullOrWhiteSpace(status.WorkspacePath))
            status.Message = "Active project has no workspace path.";
        else if (status.IsNetworkWorkspace)
            status.Message = "Active project workspace is a network path.";
        else
            status.Message = "Active Inventor project detected.";
        return status;
    }

    public CandidateCollectionResult Collect(CandidateCollectionOptions options)
    {
        InventorThreadGuard.Assert();
        if (options is null)
            throw new ArgumentNullException(nameof(options));

        if (options.Scope is not null)
            return CollectScope(options.Scope);

        var candidates = new List<ExportCandidate>();
        var issues = new List<CandidateCollectionIssue>();
        var byKey = new Dictionary<string, ExportCandidate>(StringComparer.OrdinalIgnoreCase);
        var scannedFiles = 0;

        if (options.SourceMode == SourceMode.FolderScan)
            scannedFiles = CollectFromFolder(options, candidates, issues, byKey);
        else
            CollectFromActiveDocument(candidates, issues, byKey);

        return new CandidateCollectionResult(candidates, issues, scannedFiles);
    }

    public Task<CandidateCollectionResult> CollectAsync(CandidateCollectionOptions options, CancellationToken cancellationToken)
    {
        InventorThreadGuard.Assert();
        if (options is null) throw new ArgumentNullException(nameof(options));
        if (options.Scope is not null)
            return CollectScopeAsync(options.Scope, cancellationToken);
        return Task.FromResult(Collect(options));
    }

    private void CollectFromActiveDocument(
        List<ExportCandidate> candidates,
        List<CandidateCollectionIssue> issues,
        Dictionary<string, ExportCandidate> byKey)
    {
        dynamic document;
        try
        {
            document = _application.ActiveDocument;
        }
        catch (Exception ex)
        {
            issues.Add(new CandidateCollectionIssue(string.Empty, "Active Document is not accessible: " + ex.Message));
            return;
        }

        if (document is null)
            return;

        CollectDocument(document, candidates, issues, byKey, 50);
    }

    public CandidateCollectionResult CollectSmart(CandidateCollectionOptions options, IEnumerable<string>? recentFolders = null)
    {
        InventorThreadGuard.Assert();
        if (options is null) throw new ArgumentNullException(nameof(options));
        var state = ReadDocumentState();
        var decision = SmartSourcePolicy.Decide(state, options.SourceFolder, recentFolders);
        if (options.Scope is not null)
        {
            var scoped = CollectScope(options.Scope);
            return new CandidateCollectionResult(scoped.Candidates, scoped.Issues, scoped.ScannedFiles, decision);
        }
        if (decision.SourceMode == SourceMode.None)
            return new CandidateCollectionResult(Array.Empty<ExportCandidate>(), new[] { new CandidateCollectionIssue(string.Empty, decision.Message) }, 0, decision);

        if (decision.SourceMode == SourceMode.FolderScan)
        {
            var scanOptions = new CandidateCollectionOptions
            {
                SourceMode = SourceMode.FolderScan,
                SourceFolder = decision.FolderPath,
                IncludeSubfolders = options.IncludeSubfolders,
                IncludeAssemblies = options.IncludeAssemblies,
                MaxDepth = options.MaxDepth
            };
            var scan = Collect(scanOptions);
            return new CandidateCollectionResult(scan.Candidates, scan.Issues, scan.ScannedFiles, decision);
        }

        dynamic? selected = null;
        foreach (dynamic document in _application.Documents)
        {
            if (!string.Equals(Convert.ToString(document.FullFileName), decision.DocumentPath, StringComparison.OrdinalIgnoreCase)) continue;
            selected = document;
            break;
        }
        if (selected is null)
            return new CandidateCollectionResult(Array.Empty<ExportCandidate>(), new[] { new CandidateCollectionIssue(decision.DocumentPath, "The selected document is no longer open.") }, 0, decision);

        var candidates = new List<ExportCandidate>();
        var issues = new List<CandidateCollectionIssue>();
        var byKey = new Dictionary<string, ExportCandidate>(StringComparer.OrdinalIgnoreCase);
        CollectDocument(selected, candidates, issues, byKey, options.MaxDepth);
        return new CandidateCollectionResult(candidates, issues, 1, decision);
    }

    public CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options)
    {
        InventorThreadGuard.Assert();
        if (options is null) throw new ArgumentNullException(nameof(options));
        if (string.IsNullOrWhiteSpace(fullPath))
            return new CandidateCollectionResult(Array.Empty<ExportCandidate>(), new[] { new CandidateCollectionIssue(string.Empty, "A document path is required.") }, 0);

        dynamic? selected = null;
        foreach (dynamic document in _application.Documents)
        {
            if (!string.Equals(Convert.ToString(document.FullFileName), fullPath, StringComparison.OrdinalIgnoreCase)) continue;
            selected = document;
            break;
        }
        if (selected is null)
            return new CandidateCollectionResult(Array.Empty<ExportCandidate>(), new[] { new CandidateCollectionIssue(fullPath, "The selected document is no longer open.") }, 0);

        var decision = new SmartSourceDecision
        {
            SourceMode = SourceMode.ActiveDocument,
            DocumentPath = fullPath,
            ReasonCode = "USER_SELECTED_DOCUMENT",
            Message = "Smart: using the document selected by the user."
        };
        var dirty = false;
        try { dirty = Convert.ToBoolean(selected.Dirty); } catch { }
        if (dirty)
            return new CandidateCollectionResult(Array.Empty<ExportCandidate>(), new[] { new CandidateCollectionIssue(fullPath, "The selected document is unsaved. Save it before export.") }, 0, decision);

        var candidates = new List<ExportCandidate>();
        var issues = new List<CandidateCollectionIssue>();
        var byKey = new Dictionary<string, ExportCandidate>(StringComparer.OrdinalIgnoreCase);
        CollectDocument(selected, candidates, issues, byKey, options.MaxDepth);
        return new CandidateCollectionResult(candidates, issues, 1, decision);
    }

    public CandidateCollectionResult CollectDocumentForAutomation(string fullPath)
    {
        InventorThreadGuard.Assert();
        if (string.IsNullOrWhiteSpace(fullPath))
            return new CandidateCollectionResult(Array.Empty<ExportCandidate>(), new[] { new CandidateCollectionIssue(string.Empty, "A document path is required.") }, 0);

        dynamic? document = FindOpenDocument(fullPath);
        var openedByCollector = false;
        if (document is null)
        {
            document = _application.Documents.Open(fullPath, false);
            if (document is not null)
                openedByCollector = true;
        }

        if (document is null)
            return new CandidateCollectionResult(Array.Empty<ExportCandidate>(), new[] { new CandidateCollectionIssue(fullPath, "The document is not open and could not be opened.") }, 0);

        try
        {
            var candidates = new List<ExportCandidate>();
            var issues = new List<CandidateCollectionIssue>();
            var byKey = new Dictionary<string, ExportCandidate>(StringComparer.OrdinalIgnoreCase);
            var maxCandidates = RuntimeDefaults.AutomationMaxSubmissionJobs + 1;
            var occurrenceCount = 0;
            CollectDocument(document, candidates, issues, byKey, RuntimeLimits.DefaultMaxAssemblyDepth, maxCandidates, ref occurrenceCount);
            if (occurrenceCount > maxCandidates || candidates.Count > maxCandidates)
                throw new InvalidOperationException("Quick Export collection exceeded the safe processing limit.");
            return new CandidateCollectionResult(candidates, issues, 1);
        }
        finally
        {
            if (openedByCollector)
            {
                try { document.Close(false); }
                catch { }
            }
        }
    }

    public CandidateCollectionResult CollectScope(ExportScopeRequest request)
    {
        InventorThreadGuard.Assert();
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        return CollectScopeCoreAsync(request, CancellationToken.None, false).GetAwaiter().GetResult();
    }

    public async Task<CandidateCollectionResult> CollectScopeAsync(ExportScopeRequest request, CancellationToken cancellationToken)
    {
        InventorThreadGuard.Assert();
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        return await CollectScopeCoreAsync(request, cancellationToken, true).ConfigureAwait(true);
    }

    private async Task<CandidateCollectionResult> CollectScopeCoreAsync(ExportScopeRequest request, CancellationToken cancellationToken, bool allowAsync)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var plan = ExportScopePolicy.CreatePlan(request);
        if (!plan.IsValid)
        {
            return new CandidateCollectionResult(
                Array.Empty<ExportCandidate>(),
                plan.Errors.Select(error => new CandidateCollectionIssue(string.Empty, error)),
                0);
        }

        var traversal = new ExportScopeTraversalPolicy<ScopeNode>(plan, cancellationToken);
        var issues = new List<CandidateCollectionIssue>();
        var openedDocuments = new List<dynamic>();
        var scannedFiles = 0;

        try
        {
            switch (plan.RootKind)
            {
                case ExportRootKind.ActiveDocument:
                {
                    var active = GetActiveDocumentSafely();
                    if (active is null)
                    {
                        issues.Add(new CandidateCollectionIssue(string.Empty, "Active Document is not accessible."));
                    }
                    else
                    {
                        scannedFiles = 1;
                        traversal.AddRoot(new ScopeNode { Document = active }, (Func<ScopeNode, ExportScopeNodeSnapshot>)(node => SnapshotScopeNode(node, openedDocuments)), (Func<ScopeNode, IEnumerable<ScopeNode>>)GetScopeChildren, InventorCollectorHelpers.GetDocumentFolder(active));
                    }
                    break;
                }
                case ExportRootKind.ActiveAssemblyTree:
                {
                    var active = GetActiveDocumentSafely();
                    if (active is null)
                    {
                        issues.Add(new CandidateCollectionIssue(string.Empty, "Active Document is not accessible."));
                    }
                    else if (InventorCollectorHelpers.ReadDocumentKind(active) != InventorDocumentKind.Assembly)
                    {
                        issues.Add(new CandidateCollectionIssue(Convert.ToString(active.FullFileName), "ActiveAssemblyTree scope requires an active assembly document."));
                    }
                    else
                    {
                        scannedFiles = 1;
                        traversal.AddRoot(new ScopeNode { Document = active }, (Func<ScopeNode, ExportScopeNodeSnapshot>)(node => SnapshotScopeNode(node, openedDocuments)), (Func<ScopeNode, IEnumerable<ScopeNode>>)GetScopeChildren, InventorCollectorHelpers.GetDocumentFolder(active));
                    }
                    break;
                }
                case ExportRootKind.OpenDocuments:
                {
                    foreach (dynamic document in _application.Documents)
                    {
                        try
                        {
                            if (InventorCollectorHelpers.ReadDocumentKind(document) is InventorDocumentKind.Part or InventorDocumentKind.Assembly or InventorDocumentKind.Drawing or InventorDocumentKind.Presentation)
                            {
                                scannedFiles++;
                                traversal.AddRoot(new ScopeNode { Document = document }, (Func<ScopeNode, ExportScopeNodeSnapshot>)(node => SnapshotScopeNode(node, openedDocuments)), (Func<ScopeNode, IEnumerable<ScopeNode>>)GetScopeChildren, InventorCollectorHelpers.GetDocumentFolder(document));
                            }
                        }
                        catch (Exception ex)
                        {
                            issues.Add(new CandidateCollectionIssue(string.Empty, "Open document skipped: " + ex.Message));
                        }
                    }
                    break;
                }
                case ExportRootKind.SelectedDocuments:
                {
                    scannedFiles = request.SelectedDocumentPaths.Count;
                    foreach (var path in request.SelectedDocumentPaths)
                    {
                        dynamic? document = InventorCollectorHelpers.FindOpenDocument(_application, path);
                        try
                        {
                            if (document is null && System.IO.File.Exists(path))
                            {
                                document = _application.Documents.Open(path, false);
                                if (document is not null)
                                    openedDocuments.Add(document);
                            }

                            if (document is null)
                            {
                                issues.Add(new CandidateCollectionIssue(path, "The selected document is no longer open or cannot be opened."));
                                continue;
                            }

                            traversal.AddRoot(new ScopeNode { Document = document }, (Func<ScopeNode, ExportScopeNodeSnapshot>)(node => SnapshotScopeNode(node, openedDocuments)), (Func<ScopeNode, IEnumerable<ScopeNode>>)GetScopeChildren, InventorCollectorHelpers.GetDocumentFolder(document));
                        }
                        catch (Exception ex)
                        {
                            issues.Add(new CandidateCollectionIssue(path, ex.Message));
                        }

                    }
                    break;
                }
                case ExportRootKind.Project:
                    scannedFiles = await CollectFromProjectScopeAsync(plan, traversal, issues, openedDocuments, cancellationToken, allowAsync).ConfigureAwait(true);
                    break;
                case ExportRootKind.Folder:
                case ExportRootKind.FolderAssemblyTrees:
                    scannedFiles = CollectFromFolderScope(
                        plan,
                        traversal,
                        plan.RootKind == ExportRootKind.FolderAssemblyTrees,
                        issues,
                        openedDocuments);
                    break;
            }

            var walked = traversal.Finish();
            issues.AddRange(walked.Issues.Select(message => new CandidateCollectionIssue(string.Empty, message)));
            var candidates = new List<ExportCandidate>();

            var candidateIndex = 0;
            foreach (var item in walked.Items)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (allowAsync && SynchronizationContext.Current is not null && ++candidateIndex % 100 == 0)
                    await Task.Yield();

                try
                {
                    if (plan.ExcludeExternalReferences && item.IsExternal)
                        continue;
                    var document = item.Node.Document;
                    if (document is null)
                    {
                        issues.Add(new CandidateCollectionIssue(item.DocumentPath, "The referenced document is no longer available."));
                        continue;
                    }

                    var candidate = BuildCandidate(document);
                    if (candidate is null)
                        continue;

                    candidate.Qty = item.Qty;
                    candidate.ScopeRoot = string.IsNullOrWhiteSpace(plan.ConfiguredFolder)
                        ? plan.RootKind.ToString()
                        : plan.ConfiguredFolder;
                    candidate.OccurrencePath = item.OccurrencePath;
                    candidate.ParentAssemblyPath = item.ParentAssemblyPath;
                    candidate.IsExternalReference = item.IsExternal;
                    if (!ExportScopeCandidatePolicy.Matches(candidate, plan))
                        continue;

                    candidates.Add(candidate);
                }
                catch (Exception ex)
                {
                    issues.Add(new CandidateCollectionIssue(item.DocumentPath, ex.Message));
                }
            }

            return new CandidateCollectionResult(candidates, issues, scannedFiles);
        }
        finally
        {
            foreach (var document in openedDocuments)
            {
                try { document.Close(false); }
                catch { }
                finally
                {
                    InventorExportEngineSupport.ReleaseComObject(document, "CollectedDocument", "COLLECT");
                }
            }
        }
    }

    private dynamic? GetActiveDocumentSafely()
    {
        try { return _application.ActiveDocument; }
        catch { return null; }
    }

    private int CollectFromProjectScope(
        ExportScopePlan plan,
        ExportScopeTraversalPolicy<ScopeNode> traversal,
        List<CandidateCollectionIssue> issues,
        List<dynamic> openedDocuments)
    {
        return CollectFromProjectScopeAsync(plan, traversal, issues, openedDocuments, CancellationToken.None, false).GetAwaiter().GetResult();
    }

    private async Task<int> CollectFromProjectScopeAsync(
        ExportScopePlan plan,
        ExportScopeTraversalPolicy<ScopeNode> traversal,
        List<CandidateCollectionIssue> issues,
        List<dynamic> openedDocuments,
        CancellationToken cancellationToken,
        bool allowAsync)
    {
        cancellationToken.ThrowIfCancellationRequested();
        dynamic? project = null;
        try { project = _application.DesignProjectManager?.ActiveDesignProject; }
        catch (Exception ex)
        {
            issues.Add(new CandidateCollectionIssue(string.Empty, "Active Inventor project is not accessible: " + ex.Message));
            return 0;
        }

        if (project is null)
        {
            issues.Add(new CandidateCollectionIssue(string.Empty, "No active Inventor project."));
            return 0;
        }

        var workspace = string.Empty;
        try { workspace = ResolveProjectPath((object)project, Convert.ToString((object)project.WorkspacePath) ?? string.Empty); }
        catch (Exception ex)
        {
            issues.Add(new CandidateCollectionIssue(string.Empty, "Active project workspace is not accessible: " + ex.Message));
            return 0;
        }

        if (string.IsNullOrWhiteSpace(workspace))
        {
            issues.Add(new CandidateCollectionIssue(string.Empty, "Active project has no workspace path."));
            return 0;
        }

        var allPaths = (List<string>)ReadProjectPaths(project);
        var roots = plan.IncludeProjectLibraries
            ? allPaths
            : allPaths.Where(path => ProjectScopePathPolicy.IsWithinRoot(path, workspace) ||
                                     string.Equals(path.TrimEnd(IOPath.DirectorySeparatorChar, IOPath.AltDirectorySeparatorChar),
                                         workspace.TrimEnd(IOPath.DirectorySeparatorChar, IOPath.AltDirectorySeparatorChar),
                                         StringComparison.OrdinalIgnoreCase)).ToList();
        if (roots.Count == 0)
            roots.Add(workspace);

        plan.ReferenceRoots.Clear();
        plan.ReferenceRoots.AddRange(roots);

        var enumeration = allowAsync && SynchronizationContext.Current is not null
            ? await Task.Run(() => EnumerateProjectFiles(roots, cancellationToken), cancellationToken).ConfigureAwait(true)
            : EnumerateProjectFiles(roots, cancellationToken);
        var files = enumeration.Files;
        issues.AddRange(enumeration.Issues);

        var previousSilent = false;
        var stateCaptured = false;
        var scanned = 0;
        try
        {
            try
            {
                previousSilent = Convert.ToBoolean(_application.SilentOperation);
                stateCaptured = true;
            }
            catch { }

            try { _application.SilentOperation = true; }
            catch { }

            var projectDocuments = new List<(string File, dynamic Document, string Root, bool IsAssembly)>();
            var documentIndex = 0;
            foreach (var file in files)
            {
                cancellationToken.ThrowIfCancellationRequested();
                scanned++;
                if (allowAsync && SynchronizationContext.Current is not null && ++documentIndex % 10 == 0)
                    await Task.Yield();

                dynamic? document = null;
                try
                {
                    document = InventorCollectorHelpers.FindOpenDocument(_application, file);
                    if (document is null)
                    {
                        document = _application.Documents.Open(file, false);
                        if (document is not null)
                            openedDocuments.Add(document);
                    }

                    if (document is null)
                    {
                        issues.Add(new CandidateCollectionIssue(file, "Inventor could not open the project document."));
                        continue;
                    }

                    var root = roots.FirstOrDefault(path => ProjectScopePathPolicy.IsWithinRoot(file, path)) ?? workspace;
                    var isAssembly = false;
                    try { isAssembly = InventorCollectorHelpers.ReadDocumentKind(document) == InventorDocumentKind.Assembly; }
                    catch { }
                    projectDocuments.Add((file, document, root, isAssembly));
                }
                catch (Exception ex)
                {
                    issues.Add(new CandidateCollectionIssue(file, ex.Message));
                }
            }

            var assemblyFiles = new HashSet<string>(
                projectDocuments.Where(item => item.IsAssembly).Select(item => item.File),
                StringComparer.OrdinalIgnoreCase);
            var referencedAssemblyFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (plan.Expansion == ExportExpansionKind.RecursiveComponents)
            {
                var assemblyIndex = 0;
                foreach (var assembly in projectDocuments.Where(item => item.IsAssembly))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (allowAsync && SynchronizationContext.Current is not null && ++assemblyIndex % 10 == 0)
                        await Task.Yield();

                    foreach (var referencedPath in GetDirectReferencedDocumentPaths((object)assembly.Document, plan.SuppressedPolicy == ExportSuppressedPolicy.Include))
                    {
                        if (assemblyFiles.Contains(referencedPath))
                            referencedAssemblyFiles.Add(referencedPath);
                    }
                }
            }

            var assemblies = plan.Expansion == ExportExpansionKind.None
                ? new List<(string File, dynamic Document, string Root, bool IsAssembly)>()
                : projectDocuments.Where(item => item.IsAssembly && !referencedAssemblyFiles.Contains(item.File)).ToList();
            if (plan.Expansion != ExportExpansionKind.None && assemblies.Count == 0 && assemblyFiles.Count > 0)
                assemblies = projectDocuments.Where(item => item.IsAssembly).ToList();
            var assemblyRootFiles = new HashSet<string>(assemblies.Select(item => item.File), StringComparer.OrdinalIgnoreCase);
            foreach (var item in assemblies)
            {
                await AddProjectRootAsync(traversal, new ScopeNode { Document = item.Document }, openedDocuments, node => GetProjectScopeChildren(plan, node), item.Root, allowAsync).ConfigureAwait(true);
            }

            var referencedPaths = new HashSet<string>(
                traversal.Finish().Items.Select(item => item.DocumentPath),
                StringComparer.OrdinalIgnoreCase);
            foreach (var item in projectDocuments)
            {
                if (assemblyRootFiles.Contains(item.File) || referencedAssemblyFiles.Contains(item.File))
                    continue;
                if (referencedPaths.Contains(item.File))
                    continue;
                await AddProjectRootAsync(traversal, new ScopeNode { Document = item.Document }, openedDocuments, node => GetProjectScopeChildren(plan, node), item.Root, allowAsync).ConfigureAwait(true);
            }
        }
        finally
        {
            if (stateCaptured)
            {
                try { _application.SilentOperation = previousSilent; }
                catch { }
            }
        }

        return scanned;
    }

    private async Task AddProjectRootAsync(
        ExportScopeTraversalPolicy<ScopeNode> traversal,
        ScopeNode root,
        List<dynamic> openedDocuments,
        Func<ScopeNode, IEnumerable<ScopeNode>> childrenProvider,
        string rootFolder,
        bool allowAsync)
    {
        if (allowAsync)
        {
            await traversal.AddRootAsync(
                root,
                node => SnapshotScopeNode(node, openedDocuments),
                childrenProvider,
                rootFolder).ConfigureAwait(true);
        }
        else
        {
            traversal.AddRoot(
                root,
                node => SnapshotScopeNode(node, openedDocuments),
                childrenProvider,
                rootFolder);
        }
    }

    private static (List<string> Files, List<CandidateCollectionIssue> Issues) EnumerateProjectFiles(
        IReadOnlyList<string> roots,
        CancellationToken cancellationToken)
    {
        var files = new List<string>();
        var issues = new List<CandidateCollectionIssue>();
        var seenFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var root in roots)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!Directory.Exists(root))
            {
                issues.Add(new CandidateCollectionIssue(root, "Project path does not exist or is not accessible."));
                continue;
            }

            try
            {
                foreach (var file in SafeFileEnumeration.EnumerateFiles(root, "*", true))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (!ProjectScopePathPolicy.IsSupportedDocument(file) || ProjectScopePathPolicy.IsExcluded(file, root))
                        continue;
                    if (seenFiles.Add(file))
                        files.Add(file);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                issues.Add(new CandidateCollectionIssue(root, "Cannot enumerate project path: " + ex.Message));
            }
        }

        return (files.OrderBy(path => path, StringComparer.OrdinalIgnoreCase).ToList(), issues);
    }

    private static string ResolveProjectPath(object project, string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;
        try
        {
            if (IOPath.IsPathRooted(path))
                return IOPath.GetFullPath(path);
            dynamic dynamicProject = project;
            var projectFile = Convert.ToString((object)dynamicProject.FullFileName) ?? string.Empty;
            var projectDirectory = IOPath.GetDirectoryName(projectFile) ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(projectDirectory))
                return IOPath.GetFullPath(IOPath.Combine(projectDirectory, path));
        }
        catch { }
        return path;
    }

    private List<string> ReadProjectPaths(dynamic project)
    {
        var paths = new List<string>();
        try
        {
            var workspace = ResolveProjectPath((object)project, Convert.ToString((object)project.WorkspacePath) ?? string.Empty);
            if (!string.IsNullOrWhiteSpace(workspace))
                paths.Add(workspace);
        }
        catch { }

        try { TryAddProjectPathCollection(project.ProjectPaths, paths); }
        catch { }
        try { TryAddProjectPathCollection(project.WorkgroupPaths, paths); }
        catch { }
        try { TryAddProjectPathCollection(project.LibraryPaths, paths); }
        catch { }
        return ProjectScopePathPolicy.NormalizeRoots(paths.Select(path => ResolveProjectPath((object)project, path))).ToList();
    }

    private static void TryAddProjectPathCollection(dynamic? collection, List<string> paths)
    {
        try
        {
            if (collection is null)
                return;
            var count = Convert.ToInt32(collection.Count);
            for (var index = 1; index <= count; index++)
            {
                dynamic item = collection.Item(index);
                var path = string.Empty;
                try { path = Convert.ToString(item.Path) ?? string.Empty; }
                catch
                {
                    try { path = Convert.ToString(item.FullPath) ?? string.Empty; }
                    catch
                    {
                        try { path = Convert.ToString(item) ?? string.Empty; }
                        catch { }
                    }
                }
                if (!string.IsNullOrWhiteSpace(path))
                    paths.Add(path);
            }
        }
        catch
        {
            // Project path collections differ between Inventor versions; workspace remains the safe fallback.
        }
    }

    private int CollectFromFolderScope(
        ExportScopePlan plan,
        ExportScopeTraversalPolicy<ScopeNode> traversal,
        bool includeAssemblies,
        List<CandidateCollectionIssue> issues,
        List<dynamic> openedDocuments)
    {
        var folder = (plan.ConfiguredFolder ?? string.Empty).Trim().Trim('"');
        if (folder.Length == 0 || !Directory.Exists(folder))
        {
            issues.Add(new CandidateCollectionIssue(folder, "Source folder is not set or does not exist."));
            return 0;
        }

        var files = new List<string>();
        try
        {
            var searchOption = plan.IncludeSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*" + DocumentExtensions.Part, searchOption == SearchOption.AllDirectories));
            files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*" + DocumentExtensions.Drawing, searchOption == SearchOption.AllDirectories));
            files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*" + DocumentExtensions.Dwg, searchOption == SearchOption.AllDirectories));
            files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*" + DocumentExtensions.Presentation, searchOption == SearchOption.AllDirectories));
            if (includeAssemblies)
                files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*.iam", searchOption == SearchOption.AllDirectories));
        }
        catch (Exception ex)
        {
            issues.Add(new CandidateCollectionIssue(folder, "Cannot enumerate source folder: " + ex.Message));
            return 0;
        }

        var previousSilent = false;
        var stateCaptured = false;
        var scanned = 0;

        try
        {
            try
            {
                previousSilent = Convert.ToBoolean(_application.SilentOperation);
                stateCaptured = true;
            }
            catch { }

            try
            {
                _application.SilentOperation = true;
            }
            catch { }

            foreach (var file in files.OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
            {
                scanned++;
                dynamic? document = null;
                try
                {
                    document = InventorCollectorHelpers.FindOpenDocument(_application, file);
                    if (document is null)
                    {
                        document = _application.Documents.Open(file, false);
                        if (document is not null)
                            openedDocuments.Add(document);
                    }

                    if (document is null)
                    {
                        issues.Add(new CandidateCollectionIssue(file, "Inventor could not open the document."));
                        continue;
                    }

                    traversal.AddRoot(new ScopeNode { Document = document }, (Func<ScopeNode, ExportScopeNodeSnapshot>)(node => SnapshotScopeNode(node, openedDocuments)), (Func<ScopeNode, IEnumerable<ScopeNode>>)GetScopeChildren, folder);
                }
                catch (Exception ex)
                {
                    issues.Add(new CandidateCollectionIssue(file, ex.Message));
                }

            }
        }
        finally
        {
            if (stateCaptured)
            {
                try
                {
                    _application.SilentOperation = previousSilent;
                }
                catch { }
            }
        }

        return scanned;
    }

    private static List<string> GetDirectReferencedDocumentPaths(object document, bool includeSuppressed)
    {
        var paths = new List<string>();
        dynamic occurrences;
        try
        {
            dynamic dynamicDocument = document;
            occurrences = dynamicDocument.ComponentDefinition.Occurrences;
        }
        catch { return paths; }

        try
        {
            foreach (dynamic occurrence in occurrences)
            {
                if (!includeSuppressed)
                {
                    try { if (Convert.ToBoolean(occurrence.Suppressed)) continue; }
                    catch { }
                }
                var path = GetReferencedDocumentPath((object)occurrence);
                if (!string.IsNullOrWhiteSpace(path))
                    paths.Add(path);
            }
        }
        catch { }
        return paths;
    }

    private static string GetReferencedDocumentPath(object occurrence)
    {
        try
        {
            dynamic dynamicOccurrence = occurrence;
            var path = Convert.ToString((object)dynamicOccurrence.ReferencedDocumentDescriptor.FullDocumentName) ?? string.Empty;
            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;
            try { return IOPath.GetFullPath(path); }
            catch { return path; }
        }
        catch { return string.Empty; }
    }

    private ExportScopeNodeSnapshot SnapshotScopeNode(ScopeNode node, List<dynamic> openedDocuments)
    {
        if (node.SkipKnownPath && !string.IsNullOrWhiteSpace(node.KnownPath))
        {
            var knownIsAssembly = false;
            try { knownIsAssembly = string.Equals(IOPath.GetExtension(node.KnownPath), ".iam", StringComparison.OrdinalIgnoreCase); }
            catch { }
            return new ExportScopeNodeSnapshot
            {
                DocumentPath = node.KnownPath,
                OccurrencePath = node.OccurrencePath,
                ParentAssemblyPath = node.ParentAssemblyPath,
                IsAssembly = knownIsAssembly,
                IsSheetMetal = false,
                IsMissing = node.SkipAsMissing,
                IssueMessage = node.KnownIssue
            };
        }

        dynamic? document = node.Document;
        dynamic? definition = null;
        var suppressed = false;
        var path = string.Empty;
        var issueMessage = string.Empty;

        if (node.Occurrence is not null)
        {
            try { suppressed = Convert.ToBoolean(node.Occurrence.Suppressed); }
            catch { }

            try { definition = node.Occurrence.Definition; }
            catch (Exception ex) { issueMessage = "Assembly occurrence definition is inaccessible: " + ex.Message; }

            if (document is null && definition is not null)
            {
                try { document = definition.Document; }
                catch { }
            }

            if (document is null)
            {
                try
                {
                    var descriptor = node.Occurrence.ReferencedDocumentDescriptor;
                    if (descriptor is not null)
                    {
                        if (string.IsNullOrWhiteSpace(path))
                            path = Convert.ToString(descriptor.FullDocumentName) ?? string.Empty;
                        document = descriptor.ReferencedDocument;
                    }
                }
                catch { }
            }

            if (document is null && !string.IsNullOrWhiteSpace(path) && System.IO.File.Exists(path))
            {
                try
                {
                    document = InventorCollectorHelpers.FindOpenDocument(_application, path);
                    if (document is null)
                    {
                        document = _application.Documents.Open(path, false);
                        if (document is not null)
                            openedDocuments.Add(document);
                    }
                }
                catch { }
            }

            node.Document = document;
        }

        if (document is not null)
            path = Convert.ToString(document.FullFileName) ?? string.Empty;

        var isAssembly = false;
        var isSheetMetal = false;
        if (definition is not null)
        {
            try
            {
                var type = (ObjectTypeEnum)definition.Type;
                isAssembly = type == ObjectTypeEnum.kAssemblyComponentDefinitionObject;
                isSheetMetal = type == ObjectTypeEnum.kSheetMetalComponentDefinitionObject;
            }
            catch { }
        }
        else if (document is not null)
        {
            var kind = InventorCollectorHelpers.ReadDocumentKind(document);
            isAssembly = kind == InventorDocumentKind.Assembly;
            isSheetMetal = kind == InventorDocumentKind.Part && InventorCollectorHelpers.IsSheetMetalDocument(document);
        }

        var missing = string.IsNullOrWhiteSpace(path) || (node.Occurrence is not null && document is null);
        if (missing)
        {
            var location = string.IsNullOrWhiteSpace(path) ? node.OccurrencePath : path;
            var detail = issueMessage;
            issueMessage = "Missing or inaccessible referenced document: " + location;
            if (!string.IsNullOrWhiteSpace(detail))
                issueMessage += " (" + detail + ")";
        }

        var modelState = string.Empty;
        if (document is not null)
        {
            try { modelState = Convert.ToString(document.ModelStateName) ?? string.Empty; }
            catch { }
        }

        return new ExportScopeNodeSnapshot
        {
            DocumentPath = path,
            OccurrencePath = node.OccurrencePath,
            ParentAssemblyPath = node.ParentAssemblyPath,
            ModelState = modelState,
            IsAssembly = isAssembly,
            IsSuppressed = suppressed,
            IsMissing = missing,
            IsSheetMetal = isSheetMetal,
            IssueMessage = issueMessage
        };
    }

    private static IEnumerable<ScopeNode> GetScopeChildren(ScopeNode node)
    {
        if (node.Document is not null &&
            InventorCollectorHelpers.ReadDocumentKind(node.Document) != InventorDocumentKind.Assembly)
            yield break;

        dynamic definition;
        if (node.Document is not null)
            definition = node.Document.ComponentDefinition;
        else if (node.Occurrence is not null)
            definition = node.Occurrence.Definition;
        else
            throw new InvalidOperationException("Scope node has no document or occurrence.");

        dynamic occurrences = definition.Occurrences;
        var documentPath = node.Document is not null
            ? Convert.ToString(node.Document.FullFileName) ?? string.Empty
            : node.ParentAssemblyPath;
        var occurrencePrefix = string.IsNullOrEmpty(node.OccurrencePath) ? documentPath : node.OccurrencePath;

        foreach (dynamic occurrence in occurrences)
        {
            var name = Convert.ToString(occurrence.Name) ?? "occurrence";
            yield return new ScopeNode
            {
                Occurrence = occurrence,
                ParentAssemblyPath = documentPath,
                OccurrencePath = string.IsNullOrEmpty(occurrencePrefix) ? name : occurrencePrefix + "/" + name,
                KnownPath = GetReferencedDocumentPath((object)occurrence)
            };
        }
    }

    private static IEnumerable<ScopeNode> GetProjectScopeChildren(ExportScopePlan plan, ScopeNode node)
    {
        foreach (var child in GetScopeChildren(node))
        {
            if (!string.IsNullOrWhiteSpace(child.KnownPath))
            {
                var excluded = plan.ReferenceRoots.Any(root =>
                    ProjectScopePathPolicy.IsWithinRoot(child.KnownPath, root) &&
                    ProjectScopePathPolicy.IsExcluded(child.KnownPath, root));
                var outsideRoots = !plan.ReferenceRoots.Any(root => ProjectScopePathPolicy.IsWithinRoot(child.KnownPath, root));
                var isAssembly = false;
                try { isAssembly = string.Equals(IOPath.GetExtension(child.KnownPath), ".iam", StringComparison.OrdinalIgnoreCase); }
                catch { }
                var external = outsideRoots && (plan.ExcludeExternalReferences || isAssembly);
                child.SkipKnownPath = excluded || external;
                if (!child.SkipKnownPath)
                {
                    try
                    {
                        SafePath.AssertNoReparsePoint(child.KnownPath);
                    }
                    catch
                    {
                        child.SkipKnownPath = true;
                        child.SkipAsMissing = true;
                        child.KnownIssue = "Reference path contains a reparse point or is inaccessible and was skipped.";
                    }
                }
            }
            yield return child;
        }
    }

    private sealed class ScopeNode
    {
        public dynamic? Document { get; set; }
        public dynamic? Occurrence { get; set; }
        public string ParentAssemblyPath { get; set; } = string.Empty;
        public string OccurrencePath { get; set; } = string.Empty;
        public string KnownPath { get; set; } = string.Empty;
        public bool SkipKnownPath { get; set; }
        public bool SkipAsMissing { get; set; }
        public string KnownIssue { get; set; } = string.Empty;
    }

    private InventorDocumentState ReadDocumentState()
    {
        var documents = new List<OpenDocumentSnapshot>();
        dynamic? active = null;
        try { active = _application.ActiveDocument; } catch { }
        var activePath = active is null ? string.Empty : Convert.ToString(active.FullFileName) ?? string.Empty;
        foreach (dynamic document in _application.Documents)
        {
            var fullPath = Convert.ToString(document.FullFileName) ?? string.Empty;
            var saved = true;
            try { saved = !Convert.ToBoolean(document.Dirty); } catch { }
            documents.Add(new OpenDocumentSnapshot
            {
                FullPath = fullPath,
                DisplayName = Convert.ToString(document.DisplayName) ?? System.IO.Path.GetFileNameWithoutExtension(fullPath),
                Kind = InventorCollectorHelpers.ReadDocumentKind(document),
                IsActive = string.Equals(fullPath, activePath, StringComparison.OrdinalIgnoreCase),
                IsSaved = saved
            });
        }
        return new InventorDocumentState(documents);
    }

    private void CollectDocument(
        dynamic document,
        List<ExportCandidate> candidates,
        List<CandidateCollectionIssue> issues,
        Dictionary<string, ExportCandidate> byKey,
        int maxDepth)
    {
        var occurrenceCount = 0;
        CollectDocument(document, candidates, issues, byKey, maxDepth, int.MaxValue, ref occurrenceCount);
    }

    private void CollectDocument(
        dynamic document,
        List<ExportCandidate> candidates,
        List<CandidateCollectionIssue> issues,
        Dictionary<string, ExportCandidate> byKey,
        int maxDepth,
        int maxCandidates,
        ref int occurrenceCount)
    {
        try
        {
            var documentType = (DocumentTypeEnum)document.DocumentType;
            if (documentType == DocumentTypeEnum.kAssemblyDocumentObject)
            {
                var definition = document.ComponentDefinition;
                if (definition is not null)
                    WalkAssembly(definition, candidates, issues, byKey, 0, maxDepth, maxCandidates, ref occurrenceCount);
            }
            else if (documentType == DocumentTypeEnum.kPartDocumentObject)
            {
                var candidate = BuildCandidate(document);
                if (candidate is not null)
                    AddCandidate(candidate, candidates, byKey);
            }
            else if (documentType == DocumentTypeEnum.kDrawingDocumentObject ||
                     documentType == DocumentTypeEnum.kPresentationDocumentObject)
            {
                var candidate = BuildCandidate(document);
                if (candidate is not null)
                    AddCandidate(candidate, candidates, byKey);
            }
        }
        catch (Exception ex)
        {
            issues.Add(new CandidateCollectionIssue(Convert.ToString(document.FullFileName), ex.Message));
        }
    }

    private int CollectFromFolder(
        CandidateCollectionOptions options,
        List<ExportCandidate> candidates,
        List<CandidateCollectionIssue> issues,
        Dictionary<string, ExportCandidate> byKey)
    {
        var folder = (options.SourceFolder ?? string.Empty).Trim().Trim('"');
        if (folder.Length == 0 || !Directory.Exists(folder))
        {
            issues.Add(new CandidateCollectionIssue(folder, "Source folder is not set or does not exist."));
            return 0;
        }

        var files = new List<string>();
        try
        {
            var searchOption = options.IncludeSubfolders
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;
            files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*" + DocumentExtensions.Part, searchOption == SearchOption.AllDirectories));
            files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*" + DocumentExtensions.Drawing, searchOption == SearchOption.AllDirectories));
            files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*" + DocumentExtensions.Dwg, searchOption == SearchOption.AllDirectories));
            files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*" + DocumentExtensions.Presentation, searchOption == SearchOption.AllDirectories));
            if (options.IncludeAssemblies)
                files.AddRange(SafeFileEnumeration.EnumerateFiles(folder, "*.iam", searchOption == SearchOption.AllDirectories));
        }
        catch (Exception ex)
        {
            issues.Add(new CandidateCollectionIssue(folder, "Cannot enumerate source folder: " + ex.Message));
            return 0;
        }

        var previousSilent = false;
        var stateCaptured = false;
        var scanned = 0;
        var maxDepth = Math.Max(1, options.MaxDepth);

        try
        {
            try
            {
                previousSilent = Convert.ToBoolean(_application.SilentOperation);
                stateCaptured = true;
            }
            catch
            {
                // Collection still works when Inventor does not expose one of these properties.
            }

            try
            {
                _application.SilentOperation = true;
            }
            catch
            {
                // Non-fatal: the collector can continue without UI suppression.
            }

            foreach (var file in files.OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
            {
                scanned++;
                dynamic document = null!;
                var openedByCollector = false;
                try
                {
                    document = InventorCollectorHelpers.FindOpenDocument(_application, file);
                    if (document is null)
                    {
                        document = _application.Documents.Open(file, false);
                        openedByCollector = true;
                    }

                    if (document is null)
                    {
                        issues.Add(new CandidateCollectionIssue(file, "Inventor could not open the document."));
                        continue;
                    }

                    var documentType = (DocumentTypeEnum)document.DocumentType;
                    if (documentType == DocumentTypeEnum.kPartDocumentObject)
                    {
                        var candidate = BuildCandidate(document);
                        if (candidate is not null)
                            AddCandidate(candidate, candidates, byKey);
                    }
                    else if (documentType == DocumentTypeEnum.kDrawingDocumentObject ||
                             documentType == DocumentTypeEnum.kPresentationDocumentObject)
                    {
                        var candidate = BuildCandidate(document);
                        if (candidate is not null)
                            AddCandidate(candidate, candidates, byKey);
                    }
                    else if (documentType == DocumentTypeEnum.kAssemblyDocumentObject)
                    {
                        var definition = document.ComponentDefinition;
                        if (definition is not null)
                        {
                            var occurrenceCount = 0;
                            WalkAssembly(definition, candidates, issues, byKey, 0, maxDepth, int.MaxValue, ref occurrenceCount);
                        }
                    }
                }
                catch (Exception ex)
                {
                    issues.Add(new CandidateCollectionIssue(file, ex.Message));
                }
                finally
                {
                    if (openedByCollector && document is not null)
                    {
                        try
                        {
                            document.Close(false);
                        }
                        catch
                        {
                            // Close failures are non-fatal for the remaining batch.
                        }
                    }
                }
            }
        }
        finally
        {
            if (stateCaptured)
            {
                try
                {
                    _application.SilentOperation = previousSilent;
                }
                catch
                {
                    // Restore failures must not hide the collection result.
                }
            }
        }

        return scanned;
    }

    private void WalkAssembly(
        dynamic assemblyDefinition,
        List<ExportCandidate> candidates,
        List<CandidateCollectionIssue> issues,
        Dictionary<string, ExportCandidate> byKey,
        int depth,
        int maxDepth,
        int maxCandidates,
        ref int occurrenceCount)
    {
        if (depth > maxDepth || occurrenceCount > maxCandidates || candidates.Count > maxCandidates)
            return;

        dynamic occurrences;
        try
        {
            occurrences = assemblyDefinition.Occurrences;
        }
        catch
        {
            return;
        }

        if (occurrences is null)
            return;

        foreach (dynamic occurrence in occurrences)
        {
            try
            {
                occurrenceCount++;
                if (occurrenceCount > maxCandidates || candidates.Count > maxCandidates)
                    return;
                if (Convert.ToBoolean(occurrence.Suppressed))
                    continue;

                dynamic definition = occurrence.Definition;
                if (definition is null)
                    continue;

                if ((ObjectTypeEnum)definition.Type == ObjectTypeEnum.kAssemblyComponentDefinitionObject)
                {
                    WalkAssembly(definition, candidates, issues, byKey, depth + 1, maxDepth, maxCandidates, ref occurrenceCount);
                    continue;
                }

                dynamic document = definition.Document;
                if (document is null)
                {
                    try
                    {
                        document = occurrence.ReferencedDocumentDescriptor.ReferencedDocument;
                    }
                    catch
                    {
                        document = null!;
                    }
                }

                if (document is null)
                    continue;

                var candidate = BuildCandidate(document);
                if (candidate is not null)
                    AddCandidate(candidate, candidates, byKey);
            }
            catch (Exception ex)
            {
                issues.Add(new CandidateCollectionIssue(
                    Convert.ToString(occurrence.Name),
                    "Assembly occurrence skipped: " + ex.Message));
            }
        }
    }

    private static dynamic? BuildCandidate(dynamic partDocument)
    {
        if (partDocument is null)
            return null;

        var kind = InventorCollectorHelpers.ReadDocumentKind(partDocument);
        if (kind is InventorDocumentKind.Drawing or InventorDocumentKind.Presentation)
            return BuildNonPartCandidate(partDocument, kind);

        dynamic definition;
        try
        {
            definition = partDocument.ComponentDefinition;
        }
        catch
        {
            return null;
        }

        if (definition is null)
            return null;

        var isSheetMetal = false;
        try
        {
            isSheetMetal = (ObjectTypeEnum)definition.Type == ObjectTypeEnum.kSheetMetalComponentDefinitionObject;
        }
        catch
        {
            // Fall back to the document subtype below.
        }

        if (!isSheetMetal)
        {
            try
            {
                isSheetMetal = string.Equals(
                    Convert.ToString(partDocument.SubType),
                    SheetMetalSubType,
                    StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                isSheetMetal = false;
            }
        }

        if (!isSheetMetal)
            return null;

        var fullPath = Convert.ToString(partDocument.FullFileName);
        if (string.IsNullOrWhiteSpace(fullPath))
            return null;

        var candidate = new ExportCandidate
        {
            FullPath = fullPath,
            DisplayName = IOPath.GetFileNameWithoutExtension(fullPath) ?? string.Empty,
            ScopeRoot = IOPath.GetDirectoryName(fullPath) ?? string.Empty,
            Qty = 1,
            Kind = InventorDocumentKind.Part,
            IsSheetMetal = true
        };

        try
        {
            var databaseValue = Convert.ToDouble(definition.Thickness.Value, CultureInfo.InvariantCulture);
            candidate.ThicknessMm = DocumentUnits.ToMillimetersFromDatabase(databaseValue);
            var units = partDocument.UnitsOfMeasure;
            candidate.LengthUnit = DocumentUnits.FromInventorName(Convert.ToString(units.GetStringFromType(units.LengthUnits)));
            candidate.ThicknessValue = DocumentUnits.FromMillimeters(candidate.ThicknessMm, candidate.LengthUnit);
        }
        catch
        {
            candidate.ThicknessMm = 0;
            candidate.ThicknessValue = 0;
            candidate.LengthUnit = DocumentLengthUnit.Unknown;
        }

        try
        {
            candidate.ModelState = Convert.ToString(partDocument.ModelStateName) ?? string.Empty;
        }
        catch
        {
            candidate.ModelState = string.Empty;
        }

        try
        {
            dynamic propertySets = partDocument.PropertySets;
            dynamic tracking = propertySets.Item(DesignTrackingPropertySet);
            if (tracking is not null)
                candidate.Material = Convert.ToString(tracking.Item("Material").Value) ?? string.Empty;
        }
        catch
        {
            candidate.Material = string.Empty;
        }

        CollectProperties(partDocument, candidate);
        ExportCandidatePolicy.Validate(candidate);
        return candidate;
    }

    private static ExportCandidate? BuildNonPartCandidate(dynamic document, InventorDocumentKind kind)
    {
        var fullPath = Convert.ToString(document.FullFileName);
        if (string.IsNullOrWhiteSpace(fullPath))
            return null;

        var candidate = new ExportCandidate
        {
            FullPath = fullPath,
            DisplayName = IOPath.GetFileNameWithoutExtension(fullPath) ?? string.Empty,
            ScopeRoot = IOPath.GetDirectoryName(fullPath) ?? string.Empty,
            Qty = 1,
            Kind = kind,
            IsSheetMetal = false
        };

        try
        {
            candidate.ModelState = Convert.ToString(document.ModelStateName) ?? string.Empty;
        }
        catch
        {
            candidate.ModelState = string.Empty;
        }

        try
        {
            dynamic propertySets = document.PropertySets;
            dynamic tracking = propertySets.Item(DesignTrackingPropertySet);
            if (tracking is not null)
                candidate.Material = Convert.ToString(tracking.Item("Material").Value) ?? string.Empty;
        }
        catch
        {
            candidate.Material = string.Empty;
        }

        CollectProperties(document, candidate);
        if (kind == InventorDocumentKind.Drawing)
            CollectSheetMetadata(document, candidate);
        ExportCandidatePolicy.Validate(candidate);
        return candidate;
    }

    private static void CollectSheetMetadata(dynamic document, ExportCandidate candidate)
    {
        try
        {
            dynamic? sheet = null;
            try { sheet = document.ActiveSheet; }
            catch { }

            if (sheet is null)
            {
                dynamic sheets = document.Sheets;
                if (sheets is not null)
                {
                    foreach (dynamic firstSheet in sheets)
                    {
                        sheet = firstSheet;
                        break;
                    }
                }
            }

            if (sheet is null)
                return;

            try { candidate.SheetNumber = Convert.ToString(sheet.Number, CultureInfo.InvariantCulture) ?? string.Empty; }
            catch { }
            try { candidate.SheetName = Convert.ToString(sheet.Name) ?? string.Empty; }
            catch { }
        }
        catch
        {
            // Sheet metadata is optional for filename templates.
        }
    }

    private static void CollectProperties(dynamic document, ExportCandidate candidate)
    {
        try
        {
            dynamic propertySets = document.PropertySets;
            if (propertySets is null)
                return;

            foreach (dynamic propertySet in propertySets)
            {
                try
                {
                    var setName = InventorCollectorHelpers.ReadPropertySetName(propertySet);
                    var isCustom = InventorCollectorHelpers.IsUserDefinedPropertySet(propertySet, setName);
                    foreach (dynamic property in propertySet)
                    {
                        try
                        {
                            var propertyName = Convert.ToString(property.Name);
                            if (string.IsNullOrWhiteSpace(propertyName))
                                continue;
                            var value = Convert.ToString(property.Value, CultureInfo.InvariantCulture) ?? string.Empty;
                            candidate.Properties[propertyName] = value;
                            if (isCustom)
                                candidate.CustomProperties[propertyName] = value;
                        }
                        catch
                        {
                            // A single unreadable iProperty must not discard the remaining properties.
                        }
                    }
                }
                catch
                {
                    // A single inaccessible property set must not discard the remaining sets.
                }
            }
        }
        catch
        {
            // Filename templates still fall back to document name when properties are unavailable.
        }
    }

    private static void AddCandidate(
        ExportCandidate candidate,
        List<ExportCandidate> candidates,
        Dictionary<string, ExportCandidate> byKey)
    {
        var key = candidate.FullPath + "::" + candidate.ModelState;
        if (byKey.TryGetValue(key, out var existing))
        {
            existing.Qty++;
            return;
        }

        byKey.Add(key, candidate);
        candidates.Add(candidate);
    }

    private dynamic FindOpenDocument(string fullPath)
    {
        dynamic documents = _application.Documents;
        foreach (dynamic document in documents)
        {
            try
            {
                if (string.Equals(
                    Convert.ToString(document.FullFileName),
                    fullPath,
                    StringComparison.OrdinalIgnoreCase))
                    return document;
            }
            catch
            {
                // Ignore documents that cannot expose FullFileName.
            }
        }

        return null!;
    }
}
