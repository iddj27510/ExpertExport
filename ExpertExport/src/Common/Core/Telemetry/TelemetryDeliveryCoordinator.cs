using System;
using System.Threading;
using System.Threading.Tasks;

namespace InventorExport.Core.Telemetry;

/// <summary>
/// Sends anonymous aggregates when the normal minimum is met, or when a batch contains only startup
/// counts, and the retry window allows it. Offline and transient failures keep the aggregate and use
/// bounded exponential backoff.
/// </summary>
public sealed class TelemetryDeliveryCoordinator : IDisposable
{
    public static readonly TimeSpan AutomaticFlushInterval = TimeSpan.FromHours(6);
    public static readonly TimeSpan MinimumRetryDelay = TimeSpan.FromMinutes(1);
    public static readonly TimeSpan MaximumRetryDelay = TimeSpan.FromHours(24);
    private static readonly TimeSpan StartupDelay = TimeSpan.FromSeconds(30);

    private readonly TelemetryService _service;
    private readonly Func<DateTimeOffset> _utcNow;
    private readonly SemaphoreSlim _flushGate = new(1, 1);
    private readonly object _statusSync = new();
    private DateTimeOffset _nextAttemptUtc;
    private DateTimeOffset? _lastAttemptUtc;
    private TelemetryTransportResult _lastResult = TelemetryTransportResult.NotConfigured;
    private int _consecutiveFailures;
    private bool _disposed;

    public TelemetryDeliveryCoordinator(TelemetryService service, Func<DateTimeOffset>? utcNow = null)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _utcNow = utcNow ?? (() => DateTimeOffset.UtcNow);
        _nextAttemptUtc = _utcNow().Add(StartupDelay);
    }

    public TelemetryTransportResult LastResult
    {
        get { lock (_statusSync) return _lastResult; }
    }

    public DateTimeOffset? LastAttemptUtc
    {
        get { lock (_statusSync) return _lastAttemptUtc; }
    }

    public DateTimeOffset? NextAttemptUtc
    {
        get { lock (_statusSync) return _nextAttemptUtc; }
    }

    public bool IsDue
    {
        get
        {
            lock (_statusSync)
                return _utcNow() >= _nextAttemptUtc;
        }
    }

    public async Task<TelemetryTransportResult> FlushAsync(
        bool manual = false,
        CancellationToken cancellationToken = default)
    {
        if (_disposed)
            return TelemetryTransportResult.NotConfigured;
        if (!_service.TryCreateTransportBatch(out _))
            return TelemetryTransportResult.NotConfigured;
        if (!manual && !IsDue)
            return LastResult;
        if (!await _flushGate.WaitAsync(0, cancellationToken).ConfigureAwait(false))
            return LastResult;

        try
        {
            var result = await _service.FlushAsync(cancellationToken).ConfigureAwait(false);
            UpdateStatus(result);
            return result;
        }
        finally
        {
            try { _flushGate.Release(); }
            catch (ObjectDisposedException) { }
        }
    }

    public void Reset()
    {
        lock (_statusSync)
        {
            _consecutiveFailures = 0;
            _lastResult = TelemetryTransportResult.NotConfigured;
            _lastAttemptUtc = null;
            _nextAttemptUtc = _utcNow().Add(StartupDelay);
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        _flushGate.Dispose();
    }

    private void UpdateStatus(TelemetryTransportResult result)
    {
        lock (_statusSync)
        {
            var now = _utcNow();
            _lastAttemptUtc = now;
            _lastResult = result;
            switch (result)
            {
                case TelemetryTransportResult.Delivered:
                case TelemetryTransportResult.Rejected:
                    _consecutiveFailures = 0;
                    _nextAttemptUtc = now.Add(AutomaticFlushInterval);
                    break;
                case TelemetryTransportResult.NotConfigured:
                    _consecutiveFailures = 0;
                    _nextAttemptUtc = now.Add(AutomaticFlushInterval);
                    break;
                default:
                    _consecutiveFailures = Math.Min(_consecutiveFailures + 1, 16);
                    _nextAttemptUtc = now.Add(GetRetryDelay(_consecutiveFailures));
                    break;
            }
        }
    }

    private static TimeSpan GetRetryDelay(int consecutiveFailures)
    {
        var minutes = Math.Pow(2, Math.Max(0, consecutiveFailures - 1));
        var delay = TimeSpan.FromMinutes(minutes);
        return delay < MinimumRetryDelay
            ? MinimumRetryDelay
            : delay > MaximumRetryDelay
                ? MaximumRetryDelay
                : delay;
    }
}
