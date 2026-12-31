using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace InventorExport.Core.Telemetry;

/// <summary>
/// Immutable aggregate telemetry payload. The optional idempotency key is local-only and is never
/// serialized into the network payload. The payload has no timestamp, machine identifier, user
/// identifier, path, document name, exception text or free-form field.
/// </summary>
public sealed class TelemetryBatch
{
    public const int CurrentSchemaVersion = 4;

    public TelemetryBatch(
        TelemetryLevel level,
        TelemetryEnvironment environment,
        long exportCount,
        long successCount,
        long failureCount,
        long cancelledCount,
        long crashCount,
        long startCount,
        long documentCountTotal,
        long durationTotalMilliseconds,
        IReadOnlyDictionary<TelemetryFormat, long> formatCounts,
        IReadOnlyDictionary<string, long> documentCountBucketCounts,
        IReadOnlyDictionary<string, long> durationBucketCounts,
        IReadOnlyDictionary<TelemetryErrorCategory, long> errorCategoryCounts,
        IReadOnlyDictionary<TelemetryFeature, long>? featureCounts = null,
        IReadOnlyDictionary<TelemetryOption, long>? optionCounts = null,
        IReadOnlyDictionary<TelemetryOptionValue, long>? optionValueCounts = null,
        Guid? idempotencyKey = null)
    {
        Level = level;
        Environment = environment ?? throw new ArgumentNullException(nameof(environment));
        ExportCount = Math.Max(0, exportCount);
        SuccessCount = Math.Max(0, successCount);
        FailureCount = Math.Max(0, failureCount);
        CancelledCount = Math.Max(0, cancelledCount);
        CrashCount = Math.Max(0, crashCount);
        StartCount = Math.Max(0, startCount);
        DocumentCountTotal = Math.Max(0, documentCountTotal);
        DurationTotalMilliseconds = Math.Max(0, durationTotalMilliseconds);
        FormatCounts = Copy(formatCounts);
        DocumentCountBucketCounts = Copy(documentCountBucketCounts);
        DurationBucketCounts = Copy(durationBucketCounts);
        ErrorCategoryCounts = Copy(errorCategoryCounts);
        FeatureCounts = Copy(featureCounts ?? new Dictionary<TelemetryFeature, long>());
        OptionCounts = Copy(optionCounts ?? new Dictionary<TelemetryOption, long>());
        OptionValueCounts = Copy(optionValueCounts ?? new Dictionary<TelemetryOptionValue, long>());
        IdempotencyKey = idempotencyKey;
    }

    public int SchemaVersion => CurrentSchemaVersion;

    public TelemetryLevel Level { get; }

    public TelemetryEnvironment Environment { get; }

    public long ExportCount { get; }

    public long SuccessCount { get; }

    public long FailureCount { get; }

    public long CancelledCount { get; }

    public long CrashCount { get; }

    public long StartCount { get; }

    public long DocumentCountTotal { get; }

    public long DurationTotalMilliseconds { get; }

    public IReadOnlyDictionary<TelemetryFormat, long> FormatCounts { get; }

    public IReadOnlyDictionary<string, long> DocumentCountBucketCounts { get; }

    public IReadOnlyDictionary<string, long> DurationBucketCounts { get; }

    public IReadOnlyDictionary<TelemetryErrorCategory, long> ErrorCategoryCounts { get; }

    public IReadOnlyDictionary<TelemetryFeature, long> FeatureCounts { get; }

    public IReadOnlyDictionary<TelemetryOption, long> OptionCounts { get; }

    public IReadOnlyDictionary<TelemetryOptionValue, long> OptionValueCounts { get; }

    /// <summary>Random one-time key used only for retry deduplication. Never sent in the JSON payload.</summary>
    public Guid? IdempotencyKey { get; }

    public long FeatureUseCount => FeatureCounts.Values.Sum();

    public long OptionUseCount => OptionCounts.Values.Sum();

    public long OptionValueUseCount => OptionValueCounts.Values.Sum();

    public long EventCount => ExportCount + CrashCount + StartCount + FeatureUseCount + OptionUseCount + OptionValueUseCount;

    public bool IsStartupOnly => StartCount > 0 && EventCount == StartCount;

    private static IReadOnlyDictionary<TKey, TValue> Copy<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> source)
        where TKey : notnull
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        return new ReadOnlyDictionary<TKey, TValue>(
            source.ToDictionary(item => item.Key, item => item.Value));
    }
}
