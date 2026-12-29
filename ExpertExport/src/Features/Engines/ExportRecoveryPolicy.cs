using System;

namespace InventorExport.Engines;

public sealed class ExportRecoveryPolicy
{
    public ExportRecoveryPolicy(int maxAttempts, TimeSpan baseDelay, TimeSpan maxDelay)
    {
        if (maxAttempts < 1)
            throw new ArgumentOutOfRangeException(nameof(maxAttempts));
        if (baseDelay < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(baseDelay));
        if (maxDelay < baseDelay)
            throw new ArgumentOutOfRangeException(nameof(maxDelay));

        MaxAttempts = maxAttempts;
        BaseDelay = baseDelay;
        MaxDelay = maxDelay;
    }

    public int MaxAttempts { get; }

    public TimeSpan BaseDelay { get; }

    public TimeSpan MaxDelay { get; }

    public static ExportRecoveryPolicy Default { get; } = new(
        RuntimeLimits.ExportRecoveryMaxAttempts,
        TimeSpan.FromMilliseconds(RuntimeLimits.ExportRecoveryBaseDelayMilliseconds),
        TimeSpan.FromMilliseconds(RuntimeLimits.ExportRecoveryMaxDelayMilliseconds));

    public bool ShouldRetry(ExportErrorCategory category, int attempt) =>
        attempt >= 1 && attempt < MaxAttempts && ExportErrorTaxonomy.IsTransient(category);

    public TimeSpan GetDelay(int attempt)
    {
        if (attempt < 1)
            throw new ArgumentOutOfRangeException(nameof(attempt));

        var multiplier = Math.Pow(2, attempt - 1);
        var milliseconds = Math.Min(BaseDelay.TotalMilliseconds * multiplier, MaxDelay.TotalMilliseconds);
        return TimeSpan.FromMilliseconds(milliseconds);
    }
}
