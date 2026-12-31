using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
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
            "No telemetry is collected. Existing local aggregates are cleared."),
        new TelemetryLevelOption(
            TelemetryLevel.EssentialAnonymous,
            "Essential anonymous",
            "ON by default for new installations. Existing Off choices are preserved. Collects anonymous startup, export and crash counts, formats, coarse timing/document-count buckets, coarse versions, plus anonymous counts of feature use and allowlisted option values. No click sequence, identifiers, paths, document data, exception text or event timestamps. You can switch to Off at any time; existing local aggregates are then cleared. When delivery is enabled, offline aggregates are saved locally and retried."),
        new TelemetryLevelOption(
            TelemetryLevel.DetailedOptIn,
            "Detailed opt-in",
            "Requires explicit opt-in. Essential anonymous aggregates plus broad error-category counts. When delivery is enabled, offline aggregates are saved locally and retried; they are cleared after delivery or when telemetry is disabled. Still no click sequence, identifiers, paths, document data, exception text or timestamps.")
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

    public AsyncRelayCommand SendTelemetryNowCommand { get; }

    private void RecordTelemetryFeature(TelemetryFeature feature) => _telemetry.RecordFeatureUse(feature);

    private void RecordTelemetryOption(TelemetryOption option, string? value) => _telemetry.RecordOptionValue(option, value);

    private RelayCommand CreateTrackedCommand(Action execute, TelemetryFeature feature, Func<bool>? canExecute = null)
        => canExecute is null
            ? new RelayCommand(() =>
            {
                RecordTelemetryFeature(feature);
                execute();
            })
            : new RelayCommand(() =>
            {
                RecordTelemetryFeature(feature);
                execute();
            }, canExecute);

    private AsyncRelayCommand CreateTrackedAsyncCommand(Func<Task> execute, TelemetryFeature feature, Func<bool>? canExecute = null)
        => canExecute is null
            ? new AsyncRelayCommand(async () =>
            {
                RecordTelemetryFeature(feature);
                await execute();
            })
            : new AsyncRelayCommand(async () =>
            {
                RecordTelemetryFeature(feature);
                await execute();
            }, canExecute);

    private void ApplyTelemetryLevel(TelemetryLevel level)
    {
        _telemetry.SetLevel(level);
        _telemetryDelivery.Reset();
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

    private async Task SendTelemetryNowAsync()
    {
        try
        {
            var result = await _telemetryDelivery.FlushAsync(manual: true);
            TelemetryStatus = GetDeliveryStatus(result);
        }
        catch (OperationCanceledException)
        {
            TelemetryStatus = "Telemetry send was cancelled.";
        }
        catch (Exception ex) when (ex is System.IO.IOException or InvalidOperationException)
        {
            TelemetryStatus = "Telemetry send failed: " + ex.Message;
        }
        RefreshTelemetrySummary();
    }

    private async Task FlushTelemetryAutomaticAsync()
    {
        if (_isShutdown)
            return;
        try
        {
            var onlinePoll = _telemetry.IsPersistenceEnabled &&
                             System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable();
            var result = await _telemetryDelivery.FlushAsync(manual: onlinePoll);
            if (result != TelemetryTransportResult.NotConfigured)
                TelemetryStatus = GetDeliveryStatus(result);
        }
        catch (OperationCanceledException)
        {
            // Automatic delivery never interrupts the export workflow.
        }
        catch
        {
            // Automatic delivery failures are contained and retried by the coordinator.
        }
    }

    internal async Task FlushTelemetryForShutdownAsync()
    {
        if (!_telemetry.IsTransportConfigured || !_telemetry.TryCreateTransportBatch(out _))
            return;
        using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        try { await _telemetryDelivery.FlushAsync(manual: true, cancellation.Token); }
        catch (OperationCanceledException) { }
        catch { }
    }

    private static string GetDeliveryStatus(TelemetryTransportResult result) => result switch
    {
        TelemetryTransportResult.Delivered => "Anonymous aggregate delivered.",
        TelemetryTransportResult.Offline => "Offline. Anonymous aggregates remain saved locally and will be retried.",
        TelemetryTransportResult.RetryLater => "Receiver busy. Anonymous aggregates remain saved locally and will be retried.",
        TelemetryTransportResult.Rejected => "Receiver rejected the batch. The batch was discarded.",
        TelemetryTransportResult.Failed => "Telemetry delivery failed. Anonymous aggregates remain saved locally.",
        _ => "Network delivery is not configured or no batch is ready."
    };

    private void ClearTelemetryData()
    {
        _telemetry.Clear();
        TelemetryStatus = "Local telemetry aggregates cleared.";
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
        var nextAttempt = _telemetryDelivery.NextAttemptUtc;
        var deliveryState = "Last delivery: " + _telemetryDelivery.LastResult +
                            " | Next attempt: " + (nextAttempt?.ToString("u") ?? "none");
        TelemetrySummary = _telemetry.CreateSummary() + deliveryState;
        OnPropertyChanged(nameof(SelectedTelemetryDescription));
        CopyTelemetrySummaryCommand.NotifyCanExecuteChanged();
        ClearTelemetryDataCommand.NotifyCanExecuteChanged();
        SendTelemetryNowCommand.NotifyCanExecuteChanged();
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
