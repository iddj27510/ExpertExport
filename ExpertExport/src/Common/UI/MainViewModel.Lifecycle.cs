using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventorExport.Core;
using InventorExport.Core.History;

using Microsoft.Win32;
using System.Windows;
using InventorExport.Engines;
using InventorExport.Engines.Diagnostics;
using InventorExport.UI.Localization;
using InventorExport.UI.Automation;

namespace InventorExport.UI;

public sealed partial class MainViewModel
{
    private void NotifyLayoutSettled()
    {
        OnPropertyChanged(nameof(IsBasicMode));
        OnPropertyChanged(nameof(IsStandardMode));
        OnPropertyChanged(nameof(IsAdvancedMode));
        OnPropertyChanged(nameof(ShowStandardWorkspace));
        OnPropertyChanged(nameof(ShowSourceSettings));
        OnPropertyChanged(nameof(ShowDxfVersion));
        OnPropertyChanged(nameof(ShowPresets));
        OnPropertyChanged(nameof(ShowAdvancedSettings));
        OnPropertyChanged(nameof(ShowStandardTools));
        OnPropertyChanged(nameof(ShowAdvancedTools));
        OnPropertyChanged(nameof(ShowQueueTools));
        OnPropertyChanged(nameof(ShowHistoryAndInsights));
        OnPropertyChanged(nameof(ShowBatchReplace));
        OnPropertyChanged(nameof(ModeDescription));
        OnPropertyChanged(nameof(QuickExportSettingsSummary));
        LayoutSettled?.Invoke();
    }


    public async Task InitializeAsync()
    {
        // Let WPF render the window before local stores and optional Inventor work begin.
        await Task.Yield();

        RefreshQueueItems();
        LoadPresets();
        RefreshHistory();
        RefreshLocalInsights();

        await Task.Delay(RuntimeLimits.InitializationYieldDelayMilliseconds);
        if (!_autoCollectEnabled)
            return;

        // Smart/Active Document must not fall back to a folder scan on the Inventor Home screen.
        // Folder Scan remains explicit and can run without an active document.
        if (SelectedSourceMode == "Folder Scan" ||
            _collector is not IActiveDocumentStatusProvider status ||
            status.HasActiveDocument)
        {
            await CollectAsync();
        }
        else
        {
            StatusText = "Ready. Open a document to auto-collect, or choose Collect to scan the configured folder.";
            StatusTone = "Info";
        }
    }

    public void RequestAutoCollect()
    {
        ScheduleAutoCollect();
    }

    private void OnAutomationWorkerStatusChanged(string status)
    {
        QueueStatusText = status;
        RefreshQueueItems();
    }

    private void OnAutomationWorkerProcessingChanged(bool processing)
    {
        _automationWorkerIsProcessing = processing;
        CancelExportCommand.NotifyCanExecuteChanged();
        CancelQueueCommand.NotifyCanExecuteChanged();
        RefreshQueueItems();
    }

    private void OnAutomationWorkerStoreChanged() => RefreshQueueItems();

    public void Shutdown()
    {
        if (_isShutdown) return;
        _telemetryDeliveryTimer.Stop();
        _telemetry.Changed -= OnTelemetryChanged;
        FlushTelemetryForShutdownAsync().GetAwaiter().GetResult();
        if (_automationWorker is not null)
        {
            _automationWorker.StatusChanged -= OnAutomationWorkerStatusChanged;
            _automationWorker.ProcessingChanged -= OnAutomationWorkerProcessingChanged;
            _automationWorker.StoreChanged -= OnAutomationWorkerStoreChanged;
        }
        _isShutdown = true;
        _scheduleTimer.Stop();
        _watchMonitor.Detected -= OnWatchFileDetected;
        _watchMonitor.Stop();
        _watchMonitor.Dispose();
        _queueWindow?.Close();
        _automationWindow?.Close();
        _queueStore.Changed -= OnQueueStoreChanged;
        _autoCollectTimer.Stop();
        _exportCts?.Cancel();
        _exportCts?.Dispose();
        _exportCts = null;
        _verifyCts?.Cancel();
        _verifyCts?.Dispose();
        _verifyCts = null;
        IsExportPaused = false;
        if (_exportPauseGate.CurrentCount == 0)
            _exportPauseGate.Release();
        _telemetryDelivery.Dispose();
    }
}
