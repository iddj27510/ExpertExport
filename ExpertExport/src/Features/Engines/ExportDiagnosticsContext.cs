using System;
using System.Threading;

namespace InventorExport.Engines;

/// <summary>
/// Holds only coarse, privacy-safe export outcome context for local crash and feedback reports.
/// It never stores exception messages, stack traces, paths, file names or user content.
/// </summary>
public sealed class ExportDiagnosticsSnapshot
{
    public static ExportDiagnosticsSnapshot None { get; } = new(
        false,
        ExportErrorCategory.Unknown,
        ExportRecoveryAction.None,
        0,
        false);

    public ExportDiagnosticsSnapshot(
        bool hasFailure,
        ExportErrorCategory category,
        ExportRecoveryAction recoveryAction,
        int attempts,
        bool rolledBack)
    {
        HasFailure = hasFailure;
        Category = category;
        RecoveryAction = recoveryAction;
        Attempts = attempts < 0 ? 0 : attempts;
        RolledBack = rolledBack;
    }

    public bool HasFailure { get; }

    public ExportErrorCategory Category { get; }

    public ExportRecoveryAction RecoveryAction { get; }

    public int Attempts { get; }

    public bool RolledBack { get; }
}

public static class ExportDiagnosticsContext
{
    private static ExportDiagnosticsSnapshot _last = ExportDiagnosticsSnapshot.None;

    public static ExportDiagnosticsSnapshot Capture() =>
        Volatile.Read(ref _last) ?? ExportDiagnosticsSnapshot.None;

    public static void Record(ExportWorkflowResult result)
    {
        if (result is null)
            throw new ArgumentNullException(nameof(result));

        var snapshot = result.Result.Success
            ? ExportDiagnosticsSnapshot.None
            : new ExportDiagnosticsSnapshot(
                true,
                result.ErrorCategory,
                result.RecoveryAction,
                result.Attempts,
                result.RolledBack);

        Volatile.Write(ref _last, snapshot);
    }

    public static void Clear() =>
        Volatile.Write(ref _last, ExportDiagnosticsSnapshot.None);
}
