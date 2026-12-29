using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core;
using InventorExport.UI.Localization;
using InventorExport.Engines;
using InventorExport.Engines.ExportScope;
using Microsoft.Win32;

namespace InventorExport.UI;

public sealed class ExportScopeOption<T>
{
    public ExportScopeOption(T value, string label)
    {
        Value = value;
        Label = label;
    }

    public T Value { get; }

    public string Label { get; }

    public override string ToString() => Label;

}

public sealed class ExportScopeViewModel : ObservableObject
{
    private readonly IDocumentCollector _collector;
    private readonly IActiveProjectStatusProvider? _projectStatusProvider;
    private ExportScopeOption<ExportRootKind>? _selectedRootOption;
    private ExportScopeOption<ExportExpansionKind>? _selectedExpansionOption;
    private ExportScopeOption<ExportOccurrencePolicy>? _selectedOccurrenceOption;
    private ExportScopeOption<ExportSuppressedPolicy>? _selectedSuppressedOption;
    private string _folderPath = string.Empty;
    private bool _includeSubfolders;
    private bool _sheetMetalOnly = true;
    private bool _validOnly;
    private bool _excludeExternalReferences;
    private bool _includeProjectLibraries;
    private InventorProjectStatus _projectStatus = new InventorProjectStatus { Message = "No active Inventor project." };
    private DateTime? _changedOnlyAfterDate;
    private string _selectedOccurrencePathsText = string.Empty;
    private string _maxDepthText = RuntimeLimits.DefaultMaxAssemblyDepth.ToString();
    private string _selectedDocumentPath = string.Empty;
    private bool _isBusy;
    private CancellationTokenSource? _previewCts;
    private string _thicknessMinMmText = string.Empty;
    private string _thicknessMaxMmText = string.Empty;
    private bool _showCanonicalThickness;
    private ThicknessRangeFilter _thicknessFilter = ThicknessRangeFilter.Empty;
    private string _summary = LocalizationService.Translate("Select a scope and click Preview.");
    private CandidateCollectionResult? _result;

    public ExportScopeViewModel(
        IDocumentCollector collector,
        UserSettings settings,
        IActiveProjectStatusProvider? projectStatusProvider = null)
    {
        _collector = collector ?? throw new ArgumentNullException(nameof(collector));
        _projectStatusProvider = projectStatusProvider;
        FolderPath = settings?.SourceFolder ?? string.Empty;

        RootOptions = new[]
        {
            new ExportScopeOption<ExportRootKind>(ExportRootKind.ActiveDocument, "Active Document"),
            new ExportScopeOption<ExportRootKind>(ExportRootKind.ActiveAssemblyTree, "Active Assembly Tree"),
            new ExportScopeOption<ExportRootKind>(ExportRootKind.OpenDocuments, "Open Documents"),
            new ExportScopeOption<ExportRootKind>(ExportRootKind.SelectedDocuments, "Selected Documents"),
            new ExportScopeOption<ExportRootKind>(ExportRootKind.Folder, "Folder"),
            new ExportScopeOption<ExportRootKind>(ExportRootKind.FolderAssemblyTrees, "Folder Assembly Trees"),
            new ExportScopeOption<ExportRootKind>(ExportRootKind.Project, LocalizationService.Translate("Active Project"))
        };
        ExpansionOptions = new[]
        {
            new ExportScopeOption<ExportExpansionKind>(ExportExpansionKind.None, "No Expansion"),
            new ExportScopeOption<ExportExpansionKind>(ExportExpansionKind.DirectComponents, "Direct Components"),
            new ExportScopeOption<ExportExpansionKind>(ExportExpansionKind.RecursiveComponents, "Recursive Components")
        };
        OccurrenceOptions = new[]
        {
            new ExportScopeOption<ExportOccurrencePolicy>(ExportOccurrencePolicy.UniqueDocuments, "Unique Documents"),
            new ExportScopeOption<ExportOccurrencePolicy>(ExportOccurrencePolicy.EveryOccurrence, "Every Occurrence")
        };
        SuppressedOptions = new[]
        {
            new ExportScopeOption<ExportSuppressedPolicy>(ExportSuppressedPolicy.Exclude, "Exclude"),
            new ExportScopeOption<ExportSuppressedPolicy>(ExportSuppressedPolicy.Include, "Include")
        };

        _selectedRootOption = RootOptions[1];
        _selectedExpansionOption = ExpansionOptions[2];
        _selectedOccurrenceOption = OccurrenceOptions[0];
        _selectedSuppressedOption = SuppressedOptions[0];

        AddDocumentsCommand = new RelayCommand(AddDocuments);
        RemoveDocumentCommand = new RelayCommand<string>(RemoveDocument);
        ClearDocumentsCommand = new RelayCommand(ClearDocuments);
        PreviewCommand = new AsyncRelayCommand(PreviewAsync);
        CancelPreviewCommand = new RelayCommand(CancelPreview, () => IsBusy);
        RefreshProjectCommand = new RelayCommand(RefreshProjectStatus);
        RefreshProjectStatus();
    }

    public IReadOnlyList<ExportScopeOption<ExportRootKind>> RootOptions { get; }

    public IReadOnlyList<ExportScopeOption<ExportExpansionKind>> ExpansionOptions { get; }

    public IReadOnlyList<ExportScopeOption<ExportOccurrencePolicy>> OccurrenceOptions { get; }

    public IReadOnlyList<ExportScopeOption<ExportSuppressedPolicy>> SuppressedOptions { get; }

    public ObservableCollection<string> SelectedDocuments { get; } = new();

    public ObservableCollection<ExportCandidate> Candidates { get; } = new();

    public string ThicknessMinMmText
    {
        get => _thicknessMinMmText;
        set
        {
            if (SetProperty(ref _thicknessMinMmText, value))
                UpdateThicknessFilter();
        }
    }

    public string ThicknessMaxMmText
    {
        get => _thicknessMaxMmText;
        set
        {
            if (SetProperty(ref _thicknessMaxMmText, value))
                UpdateThicknessFilter();
        }
    }

    public bool ShowCanonicalThickness
    {
        get => _showCanonicalThickness;
        set => SetProperty(ref _showCanonicalThickness, value);
    }

    public bool MatchesThicknessFilter(double millimeters) => _thicknessFilter.Matches(millimeters);

    private void UpdateThicknessFilter() =>
        _thicknessFilter = ThicknessRangeFilter.Parse(ThicknessMinMmText, ThicknessMaxMmText);

    public ObservableCollection<CandidateCollectionIssue> Issues { get; } = new();

    public RelayCommand AddDocumentsCommand { get; }

    public RelayCommand<string> RemoveDocumentCommand { get; }

    public RelayCommand ClearDocumentsCommand { get; }

    public AsyncRelayCommand PreviewCommand { get; }

    public RelayCommand CancelPreviewCommand { get; }

    public RelayCommand RefreshProjectCommand { get; }

    public CandidateCollectionResult? Result
    {
        get => _result;
        private set
        {
            if (SetProperty(ref _result, value))
                OnPropertyChanged(nameof(HasResult));
        }
    }

    public bool HasResult => Result is not null;

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                CancelPreviewCommand.NotifyCanExecuteChanged();
        }
    }

    public string Summary
    {
        get => _summary;
        private set => SetProperty(ref _summary, value);
    }

    public ExportScopeOption<ExportRootKind>? SelectedRootOption
    {
        get => _selectedRootOption;
        set
        {
            if (!SetProperty(ref _selectedRootOption, value))
                return;
            NormalizeScopeOptions();
            if (value?.Value == ExportRootKind.Project)
            {
                ExcludeExternalReferences = true;
                RefreshProjectStatus();
            }
        }
    }

    public ExportScopeOption<ExportExpansionKind>? SelectedExpansionOption
    {
        get => _selectedExpansionOption;
        set
        {
            if (!SetProperty(ref _selectedExpansionOption, value))
                return;
            if ((SelectedRootOption?.Value == ExportRootKind.ActiveAssemblyTree ||
                 SelectedRootOption?.Value == ExportRootKind.FolderAssemblyTrees) &&
                value == ExpansionOptions[0])
                SelectedExpansionOption = ExpansionOptions[2];
        }
    }

    public ExportScopeOption<ExportOccurrencePolicy>? SelectedOccurrenceOption
    {
        get => _selectedOccurrenceOption;
        set => SetProperty(ref _selectedOccurrenceOption, value);
    }

    public ExportScopeOption<ExportSuppressedPolicy>? SelectedSuppressedOption
    {
        get => _selectedSuppressedOption;
        set => SetProperty(ref _selectedSuppressedOption, value);
    }

    public string FolderPath
    {
        get => _folderPath;
        set => SetProperty(ref _folderPath, value);
    }

    public bool IncludeSubfolders
    {
        get => _includeSubfolders;
        set => SetProperty(ref _includeSubfolders, value);
    }

    public bool SheetMetalOnly
    {
        get => _sheetMetalOnly;
        set => SetProperty(ref _sheetMetalOnly, value);
    }

    public bool ValidOnly
    {
        get => _validOnly;
        set => SetProperty(ref _validOnly, value);
    }

    public bool ExcludeExternalReferences
    {
        get => _excludeExternalReferences;
        set => SetProperty(ref _excludeExternalReferences, value);
    }

    public bool IncludeProjectLibraries
    {
        get => _includeProjectLibraries;
        set => SetProperty(ref _includeProjectLibraries, value);
    }

    public InventorProjectStatus ProjectStatus
    {
        get => _projectStatus;
        private set => SetProperty(ref _projectStatus, value);
    }

    public DateTime? ChangedOnlyAfterDate
    {
        get => _changedOnlyAfterDate;
        set => SetProperty(ref _changedOnlyAfterDate, value);
    }

    public string SelectedOccurrencePathsText
    {
        get => _selectedOccurrencePathsText;
        set => SetProperty(ref _selectedOccurrencePathsText, value);
    }

    public string MaxDepthText
    {
        get => _maxDepthText;
        set => SetProperty(ref _maxDepthText, value);
    }

    public string SelectedDocumentPath
    {
        get => _selectedDocumentPath;
        set => SetProperty(ref _selectedDocumentPath, value);
    }

    public bool IsFolderScope => SelectedRootOption?.Value is ExportRootKind.Folder or ExportRootKind.FolderAssemblyTrees;

    public bool IsDocumentListScope => SelectedRootOption?.Value is ExportRootKind.OpenDocuments or ExportRootKind.SelectedDocuments;

    public bool IsSelectedDocumentsScope => SelectedRootOption?.Value == ExportRootKind.SelectedDocuments;

    public bool IsProjectScope => SelectedRootOption?.Value == ExportRootKind.Project;

    public bool CanExpand => SelectedRootOption?.Value is ExportRootKind.ActiveAssemblyTree or ExportRootKind.OpenDocuments or ExportRootKind.SelectedDocuments or ExportRootKind.FolderAssemblyTrees or ExportRootKind.Project;

    public bool CanChooseOccurrence => CanExpand;

    public bool CanChooseSuppressed => CanExpand;

    private void NormalizeScopeOptions()
    {
        var root = SelectedRootOption?.Value ?? ExportRootKind.Unknown;
        if (root != ExportRootKind.Folder && root != ExportRootKind.FolderAssemblyTrees && IncludeSubfolders)
            IncludeSubfolders = false;
        if (!CanExpand && SelectedExpansionOption != ExpansionOptions[0])
            SelectedExpansionOption = ExpansionOptions[0];
        if ((root == ExportRootKind.ActiveAssemblyTree || root == ExportRootKind.FolderAssemblyTrees || root == ExportRootKind.Project) && SelectedExpansionOption == ExpansionOptions[0])
            SelectedExpansionOption = ExpansionOptions[2];
        if (!CanChooseOccurrence && SelectedOccurrenceOption != OccurrenceOptions[0])
            SelectedOccurrenceOption = OccurrenceOptions[0];
        if (!CanChooseSuppressed && SelectedSuppressedOption != SuppressedOptions[0])
            SelectedSuppressedOption = SuppressedOptions[0];
        OnPropertyChanged(nameof(IsFolderScope));
        OnPropertyChanged(nameof(IsDocumentListScope));
        OnPropertyChanged(nameof(IsSelectedDocumentsScope));
        OnPropertyChanged(nameof(IsProjectScope));
        OnPropertyChanged(nameof(CanExpand));
        OnPropertyChanged(nameof(CanChooseOccurrence));
        OnPropertyChanged(nameof(CanChooseSuppressed));
    }

    private void RefreshProjectStatus()
    {
        try
        {
            ProjectStatus = _projectStatusProvider?.GetActiveProjectStatus() ??
                             new InventorProjectStatus { Message = "No active Inventor project." };
        }
        catch (Exception ex)
        {
            ProjectStatus = new InventorProjectStatus
            {
                Message = "Active Inventor project is not accessible: " + ex.Message
            };
        }
    }

    private void AddDocuments()
    {
        var dialog = new OpenFileDialog
        {
            Title = LocalizationService.Translate("Add Inventor documents to the export scope"),
            Filter = LocalizationService.Translate("Inventor documents") + " (*.ipt;*.iam)|*.ipt;*.iam|" + LocalizationService.Translate("All files") + " (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = true
        };
        if (dialog.ShowDialog() != true)
            return;
        foreach (var path in dialog.FileNames)
        {
            if (!SelectedDocuments.Contains(path, StringComparer.OrdinalIgnoreCase))
                SelectedDocuments.Add(path);
        }
    }

    private void RemoveDocument(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;
        var match = SelectedDocuments.FirstOrDefault(item => string.Equals(item, path, StringComparison.OrdinalIgnoreCase));
        if (match is not null)
            SelectedDocuments.Remove(match);
    }

    private void ClearDocuments() => SelectedDocuments.Clear();

    public void Preview() => PreviewCore(CancellationToken.None, false).GetAwaiter().GetResult();

    private async Task PreviewAsync()
    {
        if (IsBusy)
            return;

        using var cts = new CancellationTokenSource();
        _previewCts = cts;
        try
        {
            await PreviewCore(cts.Token, true).ConfigureAwait(true);
        }
        finally
        {
            _previewCts = null;
        }
    }

    private void CancelPreview() => _previewCts?.Cancel();

    private async Task PreviewCore(CancellationToken cancellationToken, bool allowAsync)
    {
        if (IsBusy)
            return;
        IsBusy = true;
        Result = null;
        Candidates.Clear();
        Issues.Clear();
        var scopeLabel = SelectedRootOption?.Label ?? string.Empty;
        var includeSubfolders = IncludeSubfolders;
        Summary = LocalizationService.Translate("Collecting export scope preview...");
        try
        {
            var request = new ExportScopeRequest
            {
                RootKind = SelectedRootOption?.Value ?? ExportRootKind.Unknown,
                Expansion = SelectedExpansionOption?.Value ?? ExportExpansionKind.None,
                IncludeSubfolders = IncludeSubfolders,
                OccurrencePolicy = SelectedOccurrenceOption?.Value ?? ExportOccurrencePolicy.UniqueDocuments,
                SuppressedPolicy = SelectedSuppressedOption?.Value ?? ExportSuppressedPolicy.Exclude,
                SheetMetalOnly = SheetMetalOnly,
                ValidOnly = ValidOnly,
                ExcludeExternalReferences = ExcludeExternalReferences,
                IncludeProjectLibraries = IncludeProjectLibraries,
                ChangedOnlyAfterUtc = ChangedOnlyAfterDate?.ToUniversalTime(),
                MaxDepth = int.TryParse(MaxDepthText, out var depth) ? depth : RuntimeLimits.DefaultMaxAssemblyDepth,
                ThicknessMin = _thicknessFilter.MinimumMm,
                ThicknessMax = _thicknessFilter.MaximumMm,
                ConfiguredFolder = FolderPath?.Trim() ?? string.Empty
            };
            foreach (var occurrencePath in (SelectedOccurrencePathsText ?? string.Empty)
                         .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                         .Select(path => path.Trim())
                         .Where(path => path.Length > 0))
            {
                request.SelectedOccurrencePaths.Add(occurrencePath);
            }
            if (request.RootKind == ExportRootKind.SelectedDocuments)
                request.SelectedDocumentPaths.AddRange(SelectedDocuments);

            var plan = ExportScopePolicy.CreatePlan(request);
            if (!plan.IsValid)
            {
                foreach (var error in plan.Errors)
                    Issues.Add(new CandidateCollectionIssue(string.Empty, error));
                Summary = LocalizationService.Translate("Preview blocked by scope validation.");
                return;
            }

            CandidateCollectionResult result;
            if (allowAsync && _collector is IAsyncDocumentCollector asyncCollector)
            {
                result = await asyncCollector.CollectAsync(
                    new CandidateCollectionOptions
                    {
                        SourceMode = SourceMode.ActiveDocument,
                        Scope = request
                    },
                    cancellationToken).ConfigureAwait(true);
            }
            else
            {
                result = _collector.Collect(new CandidateCollectionOptions
                {
                    SourceMode = SourceMode.ActiveDocument,
                    Scope = request
                });
            }

            if (cancellationToken.IsCancellationRequested)
            {
                Summary = UiText.PreviewCancelled;
                return;
            }

            var candidateIndex = 0;
            foreach (var candidate in result.Candidates)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (allowAsync && _collector is IAsyncDocumentCollector && SynchronizationContext.Current is not null && ++candidateIndex % 100 == 0)
                    await Task.Yield();
                Candidates.Add(candidate);
            }
            foreach (var issue in result.Issues)
                Issues.Add(issue);
            cancellationToken.ThrowIfCancellationRequested();
            Result = result;
            Summary = string.Format(
                "{0}: {1} | {2}: {3} | {4}: {5} | {6}: {7} | {8}: {9} | {10}: {11}",
                LocalizationService.Translate("Candidates"), result.Candidates.Count,
                LocalizationService.Translate("Total quantity"), result.Candidates.Sum(candidate => candidate.Qty),
                LocalizationService.Translate("Issues"), result.Issues.Count,
                LocalizationService.Translate("Scanned files"), result.ScannedFiles,
                LocalizationService.Translate("Scope"), scopeLabel,
                LocalizationService.Translate("Subfolders"), includeSubfolders ? LocalizationService.Translate("Yes") : LocalizationService.Translate("No"));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            Result = null;
            Candidates.Clear();
            Issues.Clear();
            Summary = UiText.PreviewCancelled;
        }
        catch (Exception ex)
        {
            Result = null;
            Candidates.Clear();
            Issues.Clear();
            Issues.Add(new CandidateCollectionIssue(string.Empty, ex.Message));
            Summary = LocalizationService.Translate("Preview failed: ") + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
