using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace InventorExport.Core.Telemetry;

/// <summary>
/// Thread-safe aggregate telemetry collector with optional atomic local persistence. It never accepts
/// free-form text and never creates a persistent or per-install identifier.
/// </summary>
public sealed class TelemetryService
{
    public const int MinimumTransportEventCount = 10;
    public const long MaximumDurationMilliseconds = 24L * 60L * 60L * 1000L;

    private const int DocumentCountSmallMax = 5;
    private const int DocumentCountMediumMax = 20;
    private const int DocumentCountLargeMax = 100;
    private const double DurationShortMaxSeconds = 1;
    private const double DurationMediumMaxSeconds = 10;
    private const double DurationLongMaxSeconds = 60;
    private const double DurationVeryLongMaxSeconds = 300;

    private readonly object _sync = new();
    private readonly TelemetryEnvironment _environment;
    private readonly ITelemetryTransport _transport;
    private readonly TelemetryStateStore? _stateStore;
    private TelemetryEnvironment _batchEnvironment;
    private TelemetryLevel _level;
    private long _revision;
    private long _exportCount;
    private long _successCount;
    private long _failureCount;
    private long _cancelledCount;
    private long _crashCount;
    private long _documentCountTotal;
    private long _durationTotalMilliseconds;
    private readonly Dictionary<TelemetryFormat, long> _formatCounts = new();
    private readonly Dictionary<string, long> _documentCountBucketCounts = new(StringComparer.Ordinal);
    private readonly Dictionary<string, long> _durationBucketCounts = new(StringComparer.Ordinal);
    private readonly Dictionary<TelemetryErrorCategory, long> _errorCategoryCounts = new();
    private readonly Dictionary<TelemetryFeature, long> _featureCounts = new();
    private readonly Dictionary<TelemetryOption, long> _optionCounts = new();

    public TelemetryService(
        TelemetryEnvironment environment,
        TelemetryLevel level = TelemetryLevel.Disabled,
        ITelemetryTransport? transport = null,
        TelemetryStateStore? stateStore = null)
    {
        _environment = environment ?? throw new ArgumentNullException(nameof(environment));
        if (!Enum.IsDefined(typeof(TelemetryLevel), level))
            throw new ArgumentOutOfRangeException(nameof(level));
        _level = level;
        _transport = transport ?? new NullTelemetryTransport();
        _stateStore = stateStore;
        _batchEnvironment = _environment;
        lock (_sync)
        {
            if (_level == TelemetryLevel.Disabled)
                _stateStore?.Clear();
            else
                LoadPersistedCore();
        }
    }

    public TelemetryLevel Level
    {
        get { lock (_sync) return _level; }
    }

    public event EventHandler? Changed;

    public long EventCount
    {
        get { lock (_sync) return _exportCount + _crashCount + _featureCounts.Values.Sum() + _optionCounts.Values.Sum(); }
    }

    public bool IsTransportConfigured => _transport is not NullTelemetryTransport;

    public bool IsPersistenceEnabled => _stateStore is not null;

    public void SetLevel(TelemetryLevel level)
    {
        if (!Enum.IsDefined(typeof(TelemetryLevel), level))
            throw new ArgumentOutOfRangeException(nameof(level));

        lock (_sync)
        {
            if (_level == level)
                return;
            _level = level;
            ClearCore();
        }
        NotifyChanged();
    }

    public void RecordExport(
        TelemetryFormat format,
        bool success,
        int documentCount,
        TimeSpan duration,
        TelemetryErrorCategory errorCategory = TelemetryErrorCategory.None,
        bool cancelled = false)
    {
        if (documentCount < 0)
            throw new ArgumentOutOfRangeException(nameof(documentCount));
                if (duration < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration));
        if (!Enum.IsDefined(typeof(TelemetryFormat), format))
            format = TelemetryFormat.Unknown;
        if (!Enum.IsDefined(typeof(TelemetryErrorCategory), errorCategory))
            errorCategory = TelemetryErrorCategory.Other;

        lock (_sync)
        {
            if (_level == TelemetryLevel.Disabled)
                return;

            _exportCount++;
            if (cancelled)
                _cancelledCount++;
            else if (success)
                _successCount++;
            else
                _failureCount++;

            _documentCountTotal = SaturatingAdd(_documentCountTotal, documentCount);
            var milliseconds = (long)Math.Min(MaximumDurationMilliseconds, duration.TotalMilliseconds);
            _durationTotalMilliseconds = SaturatingAdd(_durationTotalMilliseconds, milliseconds);
            Increment(_formatCounts, format);
            Increment(_documentCountBucketCounts, GetDocumentCountBucket(documentCount));
            Increment(_durationBucketCounts, GetDurationBucket(duration));
            if (_level == TelemetryLevel.DetailedOptIn && errorCategory != TelemetryErrorCategory.None)
                Increment(_errorCategoryCounts, errorCategory);
            _revision++;
            PersistCore();
        }
        NotifyChanged();
    }

    public void RecordCrash(TelemetryErrorCategory category = TelemetryErrorCategory.Other)
    {
        if (category == TelemetryErrorCategory.None || !Enum.IsDefined(typeof(TelemetryErrorCategory), category))
            category = TelemetryErrorCategory.Other;

        lock (_sync)
        {
            if (_level == TelemetryLevel.Disabled)
                return;
            _crashCount++;
            if (_level == TelemetryLevel.DetailedOptIn)
                Increment(_errorCategoryCounts, category);
            _revision++;
            PersistCore();
        }
        NotifyChanged();
    }

    public void RecordFeatureUse(TelemetryFeature feature)
    {
        if (!Enum.IsDefined(typeof(TelemetryFeature), feature))
            feature = TelemetryFeature.Unknown;

        lock (_sync)
        {
            if (_level == TelemetryLevel.Disabled)
                return;
            Increment(_featureCounts, feature);
            _revision++;
            PersistCore();
        }
        NotifyChanged();
    }

    public void RecordOptionUse(TelemetryOption option)
    {
        if (!Enum.IsDefined(typeof(TelemetryOption), option))
            option = TelemetryOption.Unknown;

        lock (_sync)
        {
            if (_level == TelemetryLevel.Disabled)
                return;
            Increment(_optionCounts, option);
            _revision++;
            PersistCore();
        }
        NotifyChanged();
    }

    public TelemetryBatch Snapshot()
    {
        lock (_sync)
        {
            return new TelemetryBatch(
                _level,
                _batchEnvironment,
                _exportCount,
                _successCount,
                _failureCount,
                _cancelledCount,
                _crashCount,
                _documentCountTotal,
                _durationTotalMilliseconds,
                _formatCounts,
                _documentCountBucketCounts,
                _durationBucketCounts,
                _errorCategoryCounts,
                _featureCounts,
                _optionCounts);
        }
    }

    public bool TryCreateTransportBatch(out TelemetryBatch batch)
    {
        lock (_sync)
        {
            var candidate = CreateBatchCore();
            if (_level == TelemetryLevel.Disabled || candidate.EventCount < MinimumTransportEventCount)
            {
                batch = candidate;
                return false;
            }

            batch = candidate;
            return true;
        }
    }

    public async Task<TelemetryTransportResult> FlushAsync(CancellationToken cancellationToken = default)
    {
        TelemetryBatch batch;
        long revision;
        lock (_sync)
        {
            if (_level == TelemetryLevel.Disabled)
                return TelemetryTransportResult.NotConfigured;
            var candidate = CreateBatchCore();
            if (candidate.EventCount < MinimumTransportEventCount)
                return TelemetryTransportResult.NotConfigured;
            batch = candidate;
            revision = _revision;
        }

        TelemetryTransportResult result;
        try
        {
            result = await _transport.SendAsync(batch, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            return TelemetryTransportResult.Failed;
        }

        if (result is TelemetryTransportResult.Delivered or TelemetryTransportResult.Rejected)
        {
            lock (_sync)
            {
                if (_revision == revision)
                    ClearCore();
                else
                    SubtractBatchCore(batch);
                PersistCore();
            }
            NotifyChanged();
        }
        return result;
    }

    public void Clear()
    {
        lock (_sync)
            ClearCore();
        NotifyChanged();
    }

    public string CreateSummary()
    {
        var batch = Snapshot();
        var builder = new StringBuilder();
        builder.AppendLine("Expert Export anonymous telemetry");
        builder.AppendLine("Level: ").AppendLine(batch.Level.ToString());
        builder.AppendLine("Events: ").AppendLine(batch.EventCount.ToString(CultureInfo.InvariantCulture));
        builder.AppendLine("Exports: ").Append(batch.ExportCount.ToString(CultureInfo.InvariantCulture))
            .Append(" | success: ").Append(batch.SuccessCount.ToString(CultureInfo.InvariantCulture))
            .Append(" | failed: ").Append(batch.FailureCount.ToString(CultureInfo.InvariantCulture))
            .Append(" | cancelled: ").AppendLine(batch.CancelledCount.ToString(CultureInfo.InvariantCulture));
        builder.AppendLine("Crashes: ").AppendLine(batch.CrashCount.ToString(CultureInfo.InvariantCulture));
        builder.AppendLine("Feature uses: ").AppendLine(batch.FeatureUseCount.ToString(CultureInfo.InvariantCulture));
        builder.AppendLine("Option changes/uses: ").AppendLine(batch.OptionUseCount.ToString(CultureInfo.InvariantCulture));
        builder.AppendLine("Documents represented: ").AppendLine(batch.DocumentCountTotal.ToString(CultureInfo.InvariantCulture));
        builder.AppendLine("Export duration total (ms): ").AppendLine(batch.DurationTotalMilliseconds.ToString(CultureInfo.InvariantCulture));
        builder.AppendLine("Network delivery: ").AppendLine(IsTransportConfigured ? "transport available" : "not configured");
        builder.AppendLine("Offline persistence: ").AppendLine(IsPersistenceEnabled ? "local aggregate state enabled" : "in-memory only");
        builder.AppendLine("No user, machine, file, path, document, content, exception, click-sequence or event timestamp data is collected.");
        return builder.ToString();
    }

    public static string GetDocumentCountBucket(int documentCount)
    {
        if (documentCount < 0)
            throw new ArgumentOutOfRangeException(nameof(documentCount));
        return documentCount switch
        {
            0 => "0",
            1 => "1",
            >= 2 and <= DocumentCountSmallMax => "2-5",
            >= 6 and <= DocumentCountMediumMax => "6-20",
            >= 21 and <= DocumentCountLargeMax => "21-100",
            _ => "101+"
        };
    }

    public static string GetDurationBucket(TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration));
        var totalSeconds = duration.TotalSeconds;
        return totalSeconds switch
        {
            < DurationShortMaxSeconds => "<1s",
            < DurationMediumMaxSeconds => "1-10s",
            < DurationLongMaxSeconds => "10-60s",
            < DurationVeryLongMaxSeconds => "1-5m",
            _ => ">5m"
        };
    }

    private void NotifyChanged()
    {
        try
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }
        catch
        {
            // Telemetry observers must never break export or exception handling.
        }
    }

    private TelemetryBatch CreateBatchCore()
    {
        return new TelemetryBatch(
            _level,
            _batchEnvironment,
            _exportCount,
            _successCount,
            _failureCount,
            _cancelledCount,
            _crashCount,
            _documentCountTotal,
            _durationTotalMilliseconds,
            _formatCounts,
            _documentCountBucketCounts,
            _durationBucketCounts,
            _errorCategoryCounts,
            _featureCounts,
            _optionCounts);
    }

    private void ClearCore()
    {
        _exportCount = 0;
        _successCount = 0;
        _failureCount = 0;
        _cancelledCount = 0;
        _crashCount = 0;
        _documentCountTotal = 0;
        _durationTotalMilliseconds = 0;
        _formatCounts.Clear();
        _documentCountBucketCounts.Clear();
        _durationBucketCounts.Clear();
        _errorCategoryCounts.Clear();
        _featureCounts.Clear();
        _optionCounts.Clear();
        _batchEnvironment = _environment;
        _revision++;
        _stateStore?.Clear();
    }

    private void LoadPersistedCore()
    {
        var persisted = _stateStore?.Load();
        if (persisted is null || persisted.Level == TelemetryLevel.Disabled || persisted.EventCount <= 0)
            return;

        _exportCount = persisted.ExportCount;
        _successCount = persisted.SuccessCount;
        _failureCount = persisted.FailureCount;
        _cancelledCount = persisted.CancelledCount;
        _crashCount = persisted.CrashCount;
        _documentCountTotal = persisted.DocumentCountTotal;
        _durationTotalMilliseconds = persisted.DurationTotalMilliseconds;
        _batchEnvironment = persisted.Environment;
        AddDictionary(_formatCounts, persisted.FormatCounts);
        AddDictionary(_documentCountBucketCounts, persisted.DocumentCountBucketCounts);
        AddDictionary(_durationBucketCounts, persisted.DurationBucketCounts);
        if (_level == TelemetryLevel.DetailedOptIn)
            AddDictionary(_errorCategoryCounts, persisted.ErrorCategoryCounts);
        AddDictionary(_featureCounts, persisted.FeatureCounts);
        AddDictionary(_optionCounts, persisted.OptionCounts);
        _revision++;
    }

    private void PersistCore()
    {
        if (_stateStore is null)
            return;
        try
        {
            if (_exportCount == 0 && _crashCount == 0 &&
                _featureCounts.Count == 0 && _optionCounts.Count == 0)
                _stateStore.Clear();
            else
                _stateStore.Save(CreateBatchCore());
        }
        catch
        {
            // Telemetry persistence is best-effort and must never break export or crash handling.
        }
    }

    private static void AddDictionary<TKey>(Dictionary<TKey, long> target, IReadOnlyDictionary<TKey, long> source)
        where TKey : notnull
    {
        foreach (var pair in source)
            target[pair.Key] = SaturatingAdd(target.TryGetValue(pair.Key, out var current) ? current : 0, pair.Value);
    }

    private static void Increment<TKey>(Dictionary<TKey, long> source, TKey key)
        where TKey : notnull
    {
        source.TryGetValue(key, out var current);
        source[key] = current + 1;
    }

    private void SubtractBatchCore(TelemetryBatch batch)
    {
        _exportCount = SaturatingSubtract(_exportCount, batch.ExportCount);
        _successCount = SaturatingSubtract(_successCount, batch.SuccessCount);
        _failureCount = SaturatingSubtract(_failureCount, batch.FailureCount);
        _cancelledCount = SaturatingSubtract(_cancelledCount, batch.CancelledCount);
        _crashCount = SaturatingSubtract(_crashCount, batch.CrashCount);
        _documentCountTotal = SaturatingSubtract(_documentCountTotal, batch.DocumentCountTotal);
        _durationTotalMilliseconds = SaturatingSubtract(_durationTotalMilliseconds, batch.DurationTotalMilliseconds);
        SubtractDictionary(_formatCounts, batch.FormatCounts);
        SubtractDictionary(_documentCountBucketCounts, batch.DocumentCountBucketCounts);
        SubtractDictionary(_durationBucketCounts, batch.DurationBucketCounts);
        SubtractDictionary(_errorCategoryCounts, batch.ErrorCategoryCounts);
        SubtractDictionary(_featureCounts, batch.FeatureCounts);
        SubtractDictionary(_optionCounts, batch.OptionCounts);
        _revision++;
    }

    private static void SubtractDictionary<TKey>(Dictionary<TKey, long> target, IReadOnlyDictionary<TKey, long> source)
        where TKey : notnull
    {
        foreach (var pair in source)
        {
            target.TryGetValue(pair.Key, out var current);
            var remaining = SaturatingSubtract(current, pair.Value);
            if (remaining > 0)
                target[pair.Key] = remaining;
            else
                target.Remove(pair.Key);
        }
    }

    private static long SaturatingSubtract(long left, long right)
    {
        if (left <= right)
            return 0;
        return left - right;
    }

    private static long SaturatingAdd(long left, long right)
    {
        if (left > long.MaxValue - right)
            return long.MaxValue;
        return left + right;
    }
}
