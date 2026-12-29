using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.IO;
using InventorExport.Engines;

namespace InventorExport.Engines.ExportScope
{
    public sealed class ExportScopeNodeSnapshot
    {
        public string DocumentPath { get; set; } = string.Empty;
        public string OccurrencePath { get; set; } = string.Empty;
        public string ParentAssemblyPath { get; set; } = string.Empty;
        public string ModelState { get; set; } = string.Empty;
        public bool IsAssembly { get; set; }
        public bool IsSuppressed { get; set; }
        public bool IsMissing { get; set; }
        public bool IsSheetMetal { get; set; }
        public bool IsExternal { get; set; }
        public string IssueMessage { get; set; } = string.Empty;
    }

    public sealed class ExportScopeTraversalItem<TNode>
    {
        internal ExportScopeTraversalItem(
            TNode node,
            string documentPath,
            string occurrencePath,
            string parentAssemblyPath,
            string modelState,
            bool isExternal)
        {
            Node = node;
            DocumentPath = documentPath;
            OccurrencePath = occurrencePath;
            ParentAssemblyPath = parentAssemblyPath;
            ModelState = modelState;
            IsExternal = isExternal;
        }

        public TNode Node { get; }
        public string DocumentPath { get; }
        public string OccurrencePath { get; }
        public string ParentAssemblyPath { get; }
        public string ModelState { get; }
        public bool IsExternal { get; internal set; }
        public int Qty { get; internal set; }
        public List<string> OccurrencePaths { get; } = new List<string>();
    }

    public sealed class ExportScopeTraversalResult<TNode>
    {
        internal ExportScopeTraversalResult(
            IReadOnlyList<ExportScopeTraversalItem<TNode>> items,
            IReadOnlyList<string> issues)
        {
            Items = items;
            Issues = issues;
        }

        public IReadOnlyList<ExportScopeTraversalItem<TNode>> Items { get; }
        public IReadOnlyList<string> Issues { get; }
    }

    public sealed class ExportScopeTraversalPolicy<TNode>
    {
        private readonly ExportScopePlan _plan;
        private readonly CancellationToken _cancellationToken;
        private int _visitedNodes;
        private readonly Dictionary<string, ExportScopeTraversalItem<TNode>> _byKey;
        private readonly List<ExportScopeTraversalItem<TNode>> _items;
        private readonly List<string> _issues;
        private readonly HashSet<string> _issueSet;

        public ExportScopeTraversalPolicy(ExportScopePlan plan, CancellationToken cancellationToken = default)
        {
            _plan = plan ?? throw new ArgumentNullException(nameof(plan));
            _cancellationToken = cancellationToken;
            _byKey = new Dictionary<string, ExportScopeTraversalItem<TNode>>(StringComparer.OrdinalIgnoreCase);
            _items = new List<ExportScopeTraversalItem<TNode>>();
            _issues = new List<string>();
            _issueSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (!_plan.IsValid)
            {
                foreach (var error in _plan.Errors)
                    AddIssue(error);
            }
        }

        public void AddRoot(
            TNode root,
            Func<TNode, ExportScopeNodeSnapshot> snapshotProvider,
            Func<TNode, IEnumerable<TNode>> childrenProvider,
            string? rootFolder = null)
        {
            if (snapshotProvider is null) throw new ArgumentNullException(nameof(snapshotProvider));
            if (childrenProvider is null) throw new ArgumentNullException(nameof(childrenProvider));
            if (!_plan.IsValid) return;

            VisitCoreAsync(root, snapshotProvider, childrenProvider, 0, new HashSet<string>(StringComparer.OrdinalIgnoreCase), rootFolder ?? string.Empty, false).GetAwaiter().GetResult();
        }

        public async Task AddRootAsync(
            TNode root,
            Func<TNode, ExportScopeNodeSnapshot> snapshotProvider,
            Func<TNode, IEnumerable<TNode>> childrenProvider,
            string? rootFolder = null)
        {
            if (snapshotProvider is null) throw new ArgumentNullException(nameof(snapshotProvider));
            if (childrenProvider is null) throw new ArgumentNullException(nameof(childrenProvider));
            if (!_plan.IsValid) return;

            await VisitCoreAsync(root, snapshotProvider, childrenProvider, 0, new HashSet<string>(StringComparer.OrdinalIgnoreCase), rootFolder ?? string.Empty, true).ConfigureAwait(true);
        }

        public ExportScopeTraversalResult<TNode> Finish()
        {
            return new ExportScopeTraversalResult<TNode>(_items.AsReadOnly(), _issues.AsReadOnly());
        }

        private async Task VisitCoreAsync(
            TNode node,
            Func<TNode, ExportScopeNodeSnapshot> snapshotProvider,
            Func<TNode, IEnumerable<TNode>> childrenProvider,
            int depth,
            HashSet<string> ancestors,
            string rootFolder,
            bool allowYield)
        {
            _cancellationToken.ThrowIfCancellationRequested();
            if (allowYield && SynchronizationContext.Current is not null &&
                Interlocked.Increment(ref _visitedNodes) % 50 == 0)
            {
                await Task.Yield();
            }

            ExportScopeNodeSnapshot snapshot;
            try
            {
                snapshot = snapshotProvider(node) ?? new ExportScopeNodeSnapshot();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                AddIssue("Cannot inspect export scope node: " + ex.Message);
                return;
            }

            if (snapshot.IsSuppressed && _plan.SuppressedPolicy == ExportSuppressedPolicy.Exclude)
                return;

            var path = (snapshot.DocumentPath ?? string.Empty).Trim();
            if (snapshot.IsMissing || string.IsNullOrWhiteSpace(path))
            {
                var location = string.IsNullOrWhiteSpace(path) ? snapshot.OccurrencePath : path;
                var detail = snapshot.IssueMessage;
                var issue = "Missing or inaccessible referenced document: " + location;
                if (!string.IsNullOrWhiteSpace(snapshot.OccurrencePath) &&
                    !string.Equals(snapshot.OccurrencePath, location, StringComparison.OrdinalIgnoreCase))
                    issue += " [" + snapshot.OccurrencePath + "]";
                if (!string.IsNullOrWhiteSpace(detail))
                    issue += " (" + detail + ")";
                AddIssue(issue);
                return;
            }

            if (_plan.StopAtExternalReferences && IsExcludedProjectPath(path, rootFolder))
            {
                AddIssue("Excluded project path was skipped: " + path);
                return;
            }

            if (snapshot.IsAssembly)
            {
                if (_plan.Expansion == ExportExpansionKind.None)
                    return;
                if (_plan.StopAtExternalReferences &&
                    !IsInScope(path, rootFolder))
                {
                    AddIssue("External assembly reference was not expanded: " + path);
                    return;
                }
                if (_plan.Expansion == ExportExpansionKind.DirectComponents && depth > 0)
                    return;
                if (depth >= _plan.MaxDepth)
                    return;

                var assemblyKey = NormalizePath(path);
                if (!ancestors.Add(assemblyKey))
                {
                    AddIssue("Assembly reference cycle detected: " + path);
                    return;
                }

                try
                {
                    foreach (var child in childrenProvider(node) ?? Array.Empty<TNode>())
                        await VisitCoreAsync(child, snapshotProvider, childrenProvider, depth + 1, ancestors, rootFolder, allowYield).ConfigureAwait(true);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    AddIssue(path + ": Cannot read assembly occurrences: " + ex.Message);
                }
                finally
                {
                    ancestors.Remove(assemblyKey);
                }

                return;
            }

            if (_plan.SheetMetalOnly && !snapshot.IsSheetMetal)
                return;

            AddItem(node, snapshot, path, rootFolder);
        }

        private void AddItem(TNode node, ExportScopeNodeSnapshot snapshot, string path, string rootFolder)
        {
            var occurrencePath = string.IsNullOrWhiteSpace(snapshot.OccurrencePath) ? path : snapshot.OccurrencePath;
            if (_plan.SelectedOccurrencePaths.Count > 0 &&
                !_plan.SelectedOccurrencePaths.Any(selected => string.Equals(selected, occurrencePath, StringComparison.OrdinalIgnoreCase)))
                return;
            var modelState = snapshot.ModelState ?? string.Empty;
            var isExternal = snapshot.IsExternal || !IsInScope(path, rootFolder);

            if (_plan.OccurrencePolicy == ExportOccurrencePolicy.EveryOccurrence)
            {
                var item = new ExportScopeTraversalItem<TNode>(
                    node,
                    path,
                    occurrencePath,
                    snapshot.ParentAssemblyPath ?? string.Empty,
                    modelState,
                    isExternal)
                {
                    Qty = 1
                };
                item.OccurrencePaths.Add(occurrencePath);
                _items.Add(item);
                return;
            }

            var key = NormalizePath(path) + "::" + modelState;
            if (_byKey.TryGetValue(key, out var existing))
            {
                existing.Qty++;
                existing.IsExternal |= isExternal;
                if (!existing.OccurrencePaths.Contains(occurrencePath, StringComparer.OrdinalIgnoreCase))
                    existing.OccurrencePaths.Add(occurrencePath);
                return;
            }

            var created = new ExportScopeTraversalItem<TNode>(
                node,
                path,
                occurrencePath,
                snapshot.ParentAssemblyPath ?? string.Empty,
                modelState,
                isExternal)
            {
                Qty = 1
            };
            created.OccurrencePaths.Add(occurrencePath);
            _byKey.Add(key, created);
            _items.Add(created);
        }

        private void AddIssue(string issue)
        {
            if (string.IsNullOrWhiteSpace(issue)) return;
            if (_issueSet.Add(issue))
                _issues.Add(issue);
        }

        private bool IsInScope(string path, string rootFolder)
        {
            if (_plan.ReferenceRoots.Count > 0)
                return _plan.ReferenceRoots.Any(root => IsWithinRoot(path, root));
            return string.IsNullOrWhiteSpace(rootFolder) || IsWithinRoot(path, rootFolder);
        }

        private bool IsExcludedProjectPath(string path, string rootFolder)
        {
            if (_plan.ReferenceRoots.Count > 0)
            {
                foreach (var root in _plan.ReferenceRoots)
                {
                    if (IsWithinRoot(path, root) && ProjectScopePathPolicy.IsExcluded(path, root))
                        return true;
                }
                return false;
            }
            return !string.IsNullOrWhiteSpace(rootFolder) &&
                   IsWithinRoot(path, rootFolder) &&
                   ProjectScopePathPolicy.IsExcluded(path, rootFolder);
        }

        private static bool IsWithinRoot(string path, string rootFolder)
        {
            try
            {
                var fullPath = Path.GetFullPath(path);
                var fullRoot = Path.GetFullPath(rootFolder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                return string.Equals(fullPath, fullRoot, StringComparison.OrdinalIgnoreCase) ||
                       fullPath.StartsWith(fullRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static string NormalizePath(string path)
        {
            return path.Trim().Replace('/', '\\');
        }
    }

    public static class ExportScopeCandidatePolicy
    {
        public static bool Matches(ExportCandidate candidate, ExportScopePlan plan)
        {
            if (candidate is null || plan is null)
                return false;
            if (string.IsNullOrWhiteSpace(candidate.FullPath))
                return false;
            if (plan.ExcludeExternalReferences && candidate.IsExternalReference)
                return false;
            if (plan.ChangedOnlyAfterUtc.HasValue)
            {
                DateTime modified;
                try { modified = File.GetLastWriteTimeUtc(candidate.FullPath); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
                {
                    return false;
                }
                if (modified <= plan.ChangedOnlyAfterUtc.Value)
                    return false;
            }
            if (plan.ValidOnly && candidate.ThicknessMm <= 0)
                return false;
            if (plan.ThicknessMin.HasValue && candidate.ThicknessMm < plan.ThicknessMin.Value)
                return false;
            if (plan.ThicknessMax.HasValue && candidate.ThicknessMm > plan.ThicknessMax.Value)
                return false;
            if (!string.IsNullOrWhiteSpace(plan.Material) &&
                !string.Equals(candidate.Material?.Trim(), plan.Material.Trim(), StringComparison.OrdinalIgnoreCase))
                return false;
            return true;
        }
    }
}
