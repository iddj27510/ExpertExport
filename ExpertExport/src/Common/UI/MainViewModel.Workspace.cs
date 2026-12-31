using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core;
using InventorExport.Core.History;
using InventorExport.Core.Telemetry;
using InventorExport.Engines;
using InventorExport.UI.Localization;

namespace InventorExport.UI;

public sealed partial class MainViewModel
{
    public IReadOnlyList<UserLevel> Levels { get; } = new[]
    {
        UserLevel.Basic,
        UserLevel.Standard,
        UserLevel.Advanced
    };
    public IReadOnlyList<string> SourceModes { get; } = new[]
    {
        "Smart",
        "Active Document",
        "Folder Scan"
    };

    public IReadOnlyList<string> CollisionModes { get; } = new[] { "Version", "Skip" };

    public IReadOnlyList<string> OutputLayoutModes { get; } = new[] { "Flat", "Mirror source folders", "Per assembly folder" };

    public IReadOnlyList<string> ZipCompressionModes { get; } = new[]
    {
        ZipCompressionMode.Optimal.ToDisplayName(),
        ZipCompressionMode.Fastest.ToDisplayName(),
        ZipCompressionMode.None.ToDisplayName()
    };

    public ObservableCollection<ExportPreset> Presets { get; } = new();

    public ExportPreset? SelectedPreset
    {
        get => _selectedPreset;
        set
        {
            if (!SetProperty(ref _selectedPreset, value))
                return;
            PresetName = value?.Name ?? string.Empty;
            ApplyPresetCommand.NotifyCanExecuteChanged();
            DeletePresetCommand.NotifyCanExecuteChanged();
        }
    }

    public string PresetName
    {
        get => _presetName;
        set
        {
            if (SetProperty(ref _presetName, value))
                SavePresetCommand.NotifyCanExecuteChanged();
        }
    }

    public IReadOnlyList<string> DxfVersions { get; } = new[]
    {
        "R12", "2000", "2004", "2007", "2010", "2013", "2018"
    };
    public IReadOnlyList<string> ExportFormats { get; private set; } = new[] { "DXF", "STEP AP214", "PDF", "STL" };

    public IReadOnlyList<string> TargetLengthUnits { get; } = new[]
    {
        "Document units", "Millimeter", "Centimeter", "Meter", "Inch", "Foot"
    };

    public EntitlementService Entitlements => _entitlements;
    public string EditionSummary => (_entitlements.EffectiveEdition == Edition.Paid ? "Pro" : "Free") + " | " + _entitlements.Status;
    public string FormatCapabilitySummary => TranslatorCapabilityService.Current.IsCaptured
        ? string.Join(", ", TranslatorCapabilityService.Current.GetAvailableFormats().Select(format => format.ToDisplayName()))
        : "Runtime format capabilities have not captured.";

    private IReadOnlyList<string> BuildAvailableExportFormats()
    {
        IEnumerable<ExportFormat> formats = ExportFormatCapabilities.V1Formats;
        var paths = Candidates
            .Select(candidate => candidate.FullPath)
            .Where(path => !string.IsNullOrWhiteSpace(path))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (paths.Length > 0)
            formats = formats.Where(format => paths.All(path => ExportFormatCapabilities.IsSupported(path, format)));

        var snapshot = TranslatorCapabilityService.Current;
        if (snapshot.IsCaptured)
            formats = formats.Where(snapshot.IsAvailable);

        return formats.Select(format => format.ToDisplayName()).ToArray();
    }

    private void RefreshAvailableExportFormats()
    {
        ExportFormats = BuildAvailableExportFormats();
        OnPropertyChanged(nameof(ExportFormats));
        if (ExportFormats.Count > 0 &&
            !ExportFormats.Contains(SelectedExportFormat, StringComparer.OrdinalIgnoreCase))
            SelectedExportFormat = ExportFormats[0];
    }

    private void OnEntitlementsChanged(object? sender, EventArgs e)
    {
        OnPropertyChanged(nameof(EditionSummary));
        OnPropertyChanged(nameof(CanUseProAutomation));
        OnPropertyChanged(nameof(CanUseWatchFolder));
        OnPropertyChanged(nameof(CanUseAutomation));
        OnPropertyChanged(nameof(CanUseScheduling));
        OpenAutomationCommand?.NotifyCanExecuteChanged();
        PackageQueueOutputsCommand?.NotifyCanExecuteChanged();
        StartWatchCommand?.NotifyCanExecuteChanged();
        if (!CanUseWatchFolder && IsWatchRunning)
            StopWatch();
    }

    public void RefreshEntitlements()
    {
        _entitlements.Refresh();
        OnPropertyChanged(nameof(EditionSummary));
    }

    public string ExportActionText => LocalizationService.Format("Export {0}", SelectedExportFormat);
    public string VerifyActionText => LocalizationService.Format("Verify {0}", SelectedExportFormat);

    public bool IsDxfSelected => string.Equals(SelectedExportFormat, "DXF", StringComparison.OrdinalIgnoreCase);

    public ObservableCollection<PreFlightCandidate> Candidates { get; } = new();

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
        set
        {
            if (SetProperty(ref _showCanonicalThickness, value))
                RecordTelemetryOption(TelemetryOption.ShowCanonicalThickness, value.ToString());
        }
    }

    public bool MatchesThicknessFilter(double millimeters) => _thicknessFilter.Matches(millimeters);

    private void UpdateThicknessFilter() =>
        _thicknessFilter = ThicknessRangeFilter.Parse(ThicknessMinMmText, ThicknessMaxMmText);

    public ObservableCollection<CandidateCollectionIssue> Issues { get; } = new();

    public ObservableCollection<SmartDocumentOption> SmartEligibleDocuments { get; } = new();

    public bool HasAmbiguousSmartSource
    {
        get => _hasAmbiguousSmartSource;
        private set => SetProperty(ref _hasAmbiguousSmartSource, value);
    }

    public bool CanScanConfiguredFolder
    {
        get => _canScanConfiguredFolder;
        private set => SetProperty(ref _canScanConfiguredFolder, value);
    }

    public string SmartSourceMessage
    {
        get => _smartSourceMessage;
        private set => SetProperty(ref _smartSourceMessage, value);
    }

    public SmartDocumentOption? SelectedSmartDocument
    {
        get => _selectedSmartDocument;
        set => SetProperty(ref _selectedSmartDocument, value);
    }

    public ICommand UseSelectedSmartDocumentCommand { get; }

    public ICommand ScanConfiguredFolderCommand { get; }

    public bool IsBasicMode => SelectedLevel == UserLevel.Basic;
    public bool IsStandardMode => SelectedLevel == UserLevel.Standard;
    public bool IsAdvancedMode => SelectedLevel == UserLevel.Advanced;
    public bool ShowStandardWorkspace => !IsBasicMode;
    public bool ShowSourceSettings => !IsBasicMode;
    public bool ShowDxfVersion => !IsBasicMode;
    public bool ShowPresets => !IsBasicMode;
    public bool ShowAdvancedSettings => IsAdvancedMode;
    public bool ShowStandardTools => !IsBasicMode;
    public bool ShowAdvancedTools => IsAdvancedMode;
    public bool ShowQueueTools => IsAdvancedMode;
    public bool ShowHistoryAndInsights => IsAdvancedMode;
    public bool ShowBatchReplace => IsAdvancedMode && IsBatchReplaceExpanded;
    public string ModeDescription => SelectedLevel switch
    {
        UserLevel.Basic => LocalizationService.Translate("Basic: essential output settings with refresh, export, cancel and verify."),
        UserLevel.Standard => LocalizationService.Translate("Standard: source selection, presets, naming, validation and retry controls."),
        UserLevel.Advanced => LocalizationService.Translate("Advanced: batch/folder, Pro queue, ZIP delivery and history tools."),
        _ => LocalizationService.Translate("Choose the workspace mode that fits the current task.")
    };
    public string QuickExportSettingsSummary =>
        LocalizationService.Format("Quick Export uses these Expert Export settings: {0} | {1} | {2} | {3}",
            SelectedExportFormat, OutputFolder, FileNameTemplate, SelectedCollisionMode);

    public string IssuesHeader => LocalizationService.Format("Issues ({0})", IssueCount);


    public UserLevel SelectedLevel
    {
        get => _selectedLevel;
        set
        {
            if (!SetProperty(ref _selectedLevel, value))
                return;
            RecordTelemetryOption(TelemetryOption.WorkspaceLevel, value.ToString());
            _settings.SetUserLevel(value.ToString().ToUpperInvariant());
            _settings.Save();
            NotifyLayoutSettled();
        }
    }

    public string SelectedSourceMode
    {
        get => _selectedSourceMode;
        set
        {
            if (SetProperty(ref _selectedSourceMode, value))
            {
                RecordTelemetryOption(TelemetryOption.SourceMode, value);
                ScheduleAutoCollect();
            }
        }
    }

    public string SourceFolder
    {
        get => _sourceFolder;
        set
        {
            if (SetProperty(ref _sourceFolder, value))
                ScheduleAutoCollect();
        }
    }

    public string SelectedOutputLayout
    {
        get => _selectedOutputLayout;
        set
        {
            if (!SetProperty(ref _selectedOutputLayout, value))
                return;
            RecordTelemetryOption(TelemetryOption.OutputLayout, value);
            _settings.SetValue("User", "OutputLayoutMode", value);
            _settings.Save();
            RefreshNamingPreview();
        }
    }

    public string OutputFolder
    {
        get => _outputFolder;
        set
        {
            if (SetProperty(ref _outputFolder, value))
            {
                RefreshNamingPreview();
                NotifyLayoutSettled();
            }
        }
    }

    public string FileNameTemplate
    {
        get => _fileNameTemplate;
        set
        {
            if (SetProperty(ref _fileNameTemplate, value))
            {
                RefreshNamingPreview();
                NotifyLayoutSettled();
            }
        }
    }

    public string OuterProfileLayer
    {
        get => _outerProfileLayer;
        set
        {
            if (SetProperty(ref _outerProfileLayer, value))
                NotifyLayoutSettled();
        }
    }

    public string InteriorProfilesLayer
    {
        get => _interiorProfilesLayer;
        set
        {
            if (SetProperty(ref _interiorProfilesLayer, value))
                NotifyLayoutSettled();
        }
    }

    public string SelectedCollisionMode
    {
        get => _selectedCollisionMode;
        set
        {
            if (SetProperty(ref _selectedCollisionMode, value))
            {
                RecordTelemetryOption(TelemetryOption.CollisionMode, value);
                RefreshNamingPreview();
                NotifyLayoutSettled();
            }
        }
    }

    public string NamingPreviewSummary
    {
        get => _namingPreviewSummary;
        private set => SetProperty(ref _namingPreviewSummary, value);
    }

    public string BatchFindText
    {
        get => _batchFindText;
        set => SetProperty(ref _batchFindText, value);
    }

    public string BatchReplaceText
    {
        get => _batchReplaceText;
        set => SetProperty(ref _batchReplaceText, value);
    }

    public bool BatchApplyToCandidateNames
    {
        get => _batchApplyToCandidateNames;
        set
        {
            if (SetProperty(ref _batchApplyToCandidateNames, value))
                RecordTelemetryOption(TelemetryOption.BatchApplyToCandidateNames, value.ToString());
        }
    }

    public bool BatchApplyToOutputTemplate
    {
        get => _batchApplyToOutputTemplate;
        set
        {
            if (SetProperty(ref _batchApplyToOutputTemplate, value))
                RecordTelemetryOption(TelemetryOption.BatchApplyToOutputTemplate, value.ToString());
        }
    }

    public bool BatchCaseSensitive
    {
        get => _batchCaseSensitive;
        set
        {
            if (SetProperty(ref _batchCaseSensitive, value))
                RecordTelemetryOption(TelemetryOption.BatchCaseSensitive, value.ToString());
        }
    }

    public bool IsBatchReplaceExpanded
    {
        get => _isBatchReplaceExpanded;
        set => SetProperty(ref _isBatchReplaceExpanded, value);
    }

    public string BatchRenameSummary
    {
        get => _batchRenameSummary;
        private set => SetProperty(ref _batchRenameSummary, value);
    }

    public string SelectedDxfVersion
    {
        get => _selectedDxfVersion;
        set
        {
            if (SetProperty(ref _selectedDxfVersion, value))
                RecordTelemetryOption(TelemetryOption.DxfVersion, value);
        }
    }
    public string SelectedExportFormat
    {
        get => _selectedExportFormat;
        set
        {
            if (!SetProperty(ref _selectedExportFormat, value))
                return;
            RecordTelemetryOption(TelemetryOption.ExportFormat, value);
            OnPropertyChanged(nameof(IsDxfSelected));
            OnPropertyChanged(nameof(ExportActionText));
            OnPropertyChanged(nameof(VerifyActionText));
            OnPropertyChanged(nameof(UnitOverrideSummary));
            RefreshNamingPreview();
            NotifyLayoutSettled();
        }
    }

    public string SelectedTargetLengthUnit
    {
        get => _selectedTargetLengthUnit;
        set
        {
            if (SetProperty(ref _selectedTargetLengthUnit, value))
            {
                RecordTelemetryOption(TelemetryOption.TargetLengthUnit, value);
                OnPropertyChanged(nameof(UnitOverrideSummary));
            }
        }
    }

    public DocumentLengthUnit? TargetLengthUnit => ExportUnitPolicy.ParseTargetUnit(SelectedTargetLengthUnit);

    public string UnitOverrideSummary
    {
        get
        {
            var format = ExportFormatExtensions.Parse(SelectedExportFormat);
            var target = TargetLengthUnit;
            if (target is null)
                return format switch
                {
                    ExportFormat.Stl => "Units: STL is unitless; numeric coordinates default to millimetres.",
                    ExportFormat.Pdf => "Units: PDF is visual; source units and drawing scale are preserved.",
                    _ => "Units: DXF and STEP preserve source document units."
                };
            return format switch
            {
                ExportFormat.Stl => "Units: STL numeric coordinates will use " + DocumentUnits.GetSymbol(target.Value) + "; STL remains unitless.",
                ExportFormat.Pdf => "Units: PDF remains visual; the requested unit does not rescale geometry.",
                _ => "Units: DXF/STEP target override is allowed only when it matches the source unit."
            };
        }
    }

    public string SelectedZipCompression
    {
        get => _selectedZipCompression;
        set
        {
            if (SetProperty(ref _selectedZipCompression, value))
            {
                RecordTelemetryOption(TelemetryOption.ZipCompression, value);
                NotifyLayoutSettled();
            }
        }
    }

    public ZipCompressionMode SelectedZipCompressionMode => SelectedZipCompression switch
    {
        "Fast" => ZipCompressionMode.Fastest,
        "No compression" => ZipCompressionMode.None,
        _ => ZipCompressionMode.Optimal
    };

    public bool KeepFlatPattern
    {
        get => _keepFlatPattern;
        set
        {
            if (SetProperty(ref _keepFlatPattern, value))
                RecordTelemetryOption(TelemetryOption.KeepFlatPattern, value.ToString());
        }
    }

    public bool IncludeSubfolders
    {
        get => _includeSubfolders;
        set
        {
            if (SetProperty(ref _includeSubfolders, value))
            {
                RecordTelemetryOption(TelemetryOption.IncludeSubfolders, value.ToString());
                ScheduleAutoCollect();
            }
        }
    }

    public bool IncludeAssemblies
    {
        get => _includeAssemblies;
        set
        {
            if (SetProperty(ref _includeAssemblies, value))
            {
                RecordTelemetryOption(TelemetryOption.IncludeAssemblies, value.ToString());
                ScheduleAutoCollect();
            }
        }
    }

    public bool AutoCollectEnabled
    {
        get => _autoCollectEnabled;
        set
        {
            if (!SetProperty(ref _autoCollectEnabled, value))
                return;
            RecordTelemetryOption(TelemetryOption.AutoCollect, value.ToString());
            _settings.SetValue("User", "AutoCollect", value);
            _settings.Save();
            if (value)
                ScheduleAutoCollect();
            else
                _autoCollectTimer.Stop();
        }
    }

}
