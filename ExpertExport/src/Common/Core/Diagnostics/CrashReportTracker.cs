using System;
using System.Collections.Generic;
using System.Threading;

namespace InventorExport.Core.Diagnostics;

/// <summary>
/// Keeps only bounded, coarse operation context for local crash/error reports.
/// It never accepts paths, names, exception text or other free-form values.
/// </summary>
public sealed class CrashReportTracker
{
    public const int RecentActionCapacity = 12;

    public static CrashReportTracker Default { get; } = new();

    private readonly object _sync = new();
    private readonly Queue<CrashReportAction> _recentActions = new();
    private CrashReportOperation _activeOperation;

    public void RecordAction(CrashReportAction action)
    {
        if (!Enum.IsDefined(typeof(CrashReportAction), action))
            action = CrashReportAction.Unknown;

        lock (_sync)
        {
            _recentActions.Enqueue(action);
            while (_recentActions.Count > RecentActionCapacity)
                _recentActions.Dequeue();
        }
    }

    public IDisposable BeginOperation(CrashReportOperation operation)
    {
        if (!Enum.IsDefined(typeof(CrashReportOperation), operation))
            operation = CrashReportOperation.Unknown;

        lock (_sync)
            _activeOperation = operation;

        return new OperationScope(this, operation);
    }

    public CrashReportState CaptureState()
    {
        lock (_sync)
        {
            return new CrashReportState(
                _activeOperation,
                new List<CrashReportAction>(_recentActions).ToArray());
        }
    }

    public void Reset()
    {
        lock (_sync)
        {
            _activeOperation = CrashReportOperation.Unknown;
            _recentActions.Clear();
        }
    }

    private void EndOperation(CrashReportOperation operation)
    {
        lock (_sync)
        {
            if (_activeOperation == operation)
                _activeOperation = CrashReportOperation.Unknown;
        }
    }

    private sealed class OperationScope : IDisposable
    {
        private readonly CrashReportTracker _owner;
        private readonly CrashReportOperation _operation;
        private int _disposed;

        public OperationScope(CrashReportTracker owner, CrashReportOperation operation)
        {
            _owner = owner;
            _operation = operation;
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
                return;

            _owner.EndOperation(_operation);
        }
    }
}
