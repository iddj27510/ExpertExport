using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core.Telemetry;
using InventorExport.Engines;

namespace InventorExport.UI;

/// <summary>Display option for the telemetry level selector.</summary>
public sealed class TelemetryLevelOption
{
    public TelemetryLevelOption(TelemetryLevel level, string displayName, string description)
    {
        Level = level;
        DisplayName = displayName;
        Description = description;
    }

    public TelemetryLevel Level { get; }

    public string DisplayName { get; }

    public string Description { get; }
}

public sealed partial class MainViewModel
{
    private readonly Dispatcher _telemetryDispatcher = Dispatcher.CurrentDispatcher;

    public IReadOnlyList<TelemetryLevelOption> TelemetryLevelOptions { get; } = new[]
    {
        new TelemetryLevelOption(
            TelemetryLevel.Disabled,
            "Off",
            "No telemetry is collected. Existing in-memory aggregates are cleared."),
        new TelemetryLevelOption(
            TelemetryLevel.EssentialAnonymous,
            "Essential anonymous",
            "Optional and OFF by default. Aggregate export and crash counts, formats, coarse timing/document-count buckets and coarse versions. In-memory only. No identifiers, paths, document data, exception text or timestamps."),
        new TelemetryLevelOption(
            TelemetryLevel.DetailedOptIn,
            "Detailed opt-in",
            "Requires explicit opt-in. Essential anonymous aggregates plus broad error-category counts. In-memory only. Still no identifiers, paths, document data, exception text or timestamps.")
    };

    public TelemetryLevelOption SelectedTelemetryLevelOption
    {
        get => TelemetryLevelOptions.FirstOrDefault(option => option.Level == _telemetry.Level)
               ?? TelemetryLevelOptions[0];
        set
        {
            if (value is null)
                return;
            if (!SetProperty(ref _selectedTelemetryLevelOption, value))
                return;
            ApplyTelemetryLevel(value.Level);
        }
    }

    public string TelemetrySummary
    {
        get => _telemetrySummary;
        private set => SetProperty(ref _telemetrySummary, value);
    }

    public string SelectedTelemetryDescription => SelectedTelemetryLevelOption.Description;

    public string TelemetryStatus
    {
        get => _telemetryStatus;
        private set => SetProperty(ref _telemetryStatus, value);
    }

    public RelayCommand CopyTelemetrySummaryCommand { get; }

    public RelayCommand ClearTelemetryDataCommand { get; }

    private void ApplyTelemetryLevel(TelemetryLevel level)
    {
        _telemetry.SetLevel(level);
        _settings.SetValue("User", "TelemetryLevel", level.ToString());
        try
        {
            _settings.Save();
            TelemetryStatus = "Telemetry setting saved.";
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            TelemetryStatus = "Telemetry setting could not be saved: " + ex.Message;
        }
        RefreshTelemetrySummary();
    }

    private void CopyTelemetrySummary()
    {
        try
        {
            Clipboard.SetText(_telemetry.CreateSummary());
            TelemetryStatus = "Anonymous telemetry summary copied to the clipboard.";
        }
        catch (Exception ex)
        {
            TelemetryStatus = "Telemetry summary could not be copied: " + ex.Message;
        }
    }

    private void ClearTelemetryData()
    {
        _telemetry.Clear();
        TelemetryStatus = "In-memory telemetry aggregates cleared.";
        RefreshTelemetrySummary();
    }

    private void OnTelemetryChanged(object? sender, EventArgs e)
    {
        var dispatcher = _telemetryDispatcher;
        if (dispatcher.CheckAccess())
        {
            RefreshTelemetrySummary();
            return;
        }
        dispatcher.BeginInvoke(new Action(RefreshTelemetrySummary));
    }

    private void RefreshTelemetrySummary()
    {
        TelemetrySummary = _telemetry.CreateSummary();
        OnPropertyChanged(nameof(SelectedTelemetryDescription));
        CopyTelemetrySummaryCommand.NotifyCanExecuteChanged();
        ClearTelemetryDataCommand.NotifyCanExecuteChanged();
    }

    private void RecordExportTelemetry(
        ExportFormat format,
        bool success,
        int documentCount,
        TimeSpan duration,
        bool cancelled,
        bool failed)
    {
        _telemetry.RecordExport(
            ToTelemetryFormat(format),
            success,
            documentCount,
            duration,
            cancelled ? TelemetryErrorCategory.Cancelled : failed ? TelemetryErrorCategory.Export : TelemetryErrorCategory.None,
            cancelled);
        RefreshTelemetrySummary();
    }

    private static TelemetryFormat ToTelemetryFormat(ExportFormat format)
    {
        return format switch
        {
            ExportFormat.Dxf => TelemetryFormat.Dxf,
            ExportFormat.Step => TelemetryFormat.Step,
            ExportFormat.Pdf => TelemetryFormat.Pdf,
            ExportFormat.Stl => TelemetryFormat.Stl,
            _ => TelemetryFormat.Unknown
        };
    }
}
