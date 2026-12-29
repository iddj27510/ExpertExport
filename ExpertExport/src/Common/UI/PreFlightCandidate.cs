using CommunityToolkit.Mvvm.ComponentModel;
using InventorExport.Engines;

namespace InventorExport.UI;

public sealed class PreFlightCandidate : ObservableObject
{
    private bool _isSelected = true;
    private string _exportStatus = "Ready";
    private string _exportMessage = string.Empty;
    private string _outputPath = string.Empty;
    private string _verifyStatus = "Not verified";
    private string _verifyMessage = string.Empty;
    private string _previewStatus = "Not generated";
    private string _previewOutputPath = string.Empty;
    private string _previewMessage = string.Empty;
    private bool _previewChanged;
    private int _previewMatchCount;
    private string _previewOriginalPath = string.Empty;
    private string _previewEffectiveTemplate = string.Empty;
    private ExportDiffKind _previewDiffKind = ExportDiffKind.Unknown;

    public PreFlightCandidate(ExportCandidate candidate)
    {
        Model = candidate;
    }

    public ExportCandidate Model { get; }

    public string DisplayName => Model.DisplayName;

    public string Material => Model.Material;

    public double ThicknessMm => Model.ThicknessMm;

    public string ThicknessDisplay => Model.ThicknessDisplay;

    public string ThicknessCanonicalDisplay => DocumentUnits.Format(ThicknessMm, DocumentLengthUnit.Millimeter);

    public string ThicknessTooltip => $"Document unit: {ThicknessDisplay}\nCanonical: {ThicknessCanonicalDisplay}";

    public int Qty => Model.Qty;

    public string ModelState => Model.ModelState;

    public string FullPath => Model.FullPath;

    public InventorDocumentKind Kind => Model.Kind;

    public string DocumentKind => Kind.ToString();

    public ExportCandidateStatus EligibilityStatus => Model.Status;

    public string EligibilityStatusDisplay => EligibilityStatus.ToString().ToUpperInvariant();

    public string EligibilityReason => Model.StatusReason;

    public bool IsEligible => Model.IsEligible;

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public string ExportStatus
    {
        get => _exportStatus;
        set => SetProperty(ref _exportStatus, value);
    }

    public string ExportMessage
    {
        get => _exportMessage;
        set => SetProperty(ref _exportMessage, value);
    }

    public string OutputPath
    {
        get => _outputPath;
        set => SetProperty(ref _outputPath, value);
    }

    public string VerifyStatus
    {
        get => _verifyStatus;
        set => SetProperty(ref _verifyStatus, value);
    }

    public string VerifyMessage
    {
        get => _verifyMessage;
        set => SetProperty(ref _verifyMessage, value);
    }

    public string PreviewStatus
    {
        get => _previewStatus;
        set
        {
            if (SetProperty(ref _previewStatus, value))
                OnPropertyChanged(nameof(NamingPreviewText));
        }
    }

    public string PreviewOutputPath
    {
        get => _previewOutputPath;
        set
        {
            if (SetProperty(ref _previewOutputPath, value))
                OnPropertyChanged(nameof(NamingPreviewText));
        }
    }

    public string PreviewMessage
    {
        get => _previewMessage;
        set
        {
            if (SetProperty(ref _previewMessage, value))
                OnPropertyChanged(nameof(PreviewChangeDetails));
        }
    }

    public bool PreviewChanged
    {
        get => _previewChanged;
        set
        {
            if (SetProperty(ref _previewChanged, value))
            {
                OnPropertyChanged(nameof(PreviewChangeLabel));
                OnPropertyChanged(nameof(NamingPreviewText));
                OnPropertyChanged(nameof(PreviewChangeDetails));
            }
        }
    }

    public int PreviewMatchCount
    {
        get => _previewMatchCount;
        set
        {
            if (SetProperty(ref _previewMatchCount, value))
            {
                OnPropertyChanged(nameof(PreviewChangeLabel));
                OnPropertyChanged(nameof(PreviewChangeDetails));
            }
        }
    }

    public string PreviewOriginalPath
    {
        get => _previewOriginalPath;
        set
        {
            if (SetProperty(ref _previewOriginalPath, value))
                OnPropertyChanged(nameof(PreviewChangeDetails));
        }
    }

    public string PreviewEffectiveTemplate
    {
        get => _previewEffectiveTemplate;
        set => SetProperty(ref _previewEffectiveTemplate, value);
    }

    public ExportDiffKind PreviewDiffKind
    {
        get => _previewDiffKind;
        set
        {
            if (SetProperty(ref _previewDiffKind, value))
                OnPropertyChanged(nameof(NamingPreviewText));
        }
    }

    public string PreviewChangeLabel => PreviewChanged ? $"Changed ({PreviewMatchCount})" : "-";

    public string PreviewChangeDetails => PreviewChanged
        ? $"Original: {PreviewOriginalPath}\nEffective template: {PreviewEffectiveTemplate}\nMatches: {PreviewMatchCount}"
        : PreviewMessage;

    public string NamingPreviewText => PreviewStatus switch
    {
        "Planned" => "[" + ExportDiffService.Describe(PreviewDiffKind) + "] " + (PreviewChanged ? "* " : string.Empty) + PreviewOutputPath,
        "Skipped" => "- skipped -",
        "Error" => "- error -",
        _ => "-"
    };
}
