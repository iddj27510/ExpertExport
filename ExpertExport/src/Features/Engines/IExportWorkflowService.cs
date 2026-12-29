using System;
using System.Threading;
using System.Threading.Tasks;

namespace InventorExport.Engines;

public interface IExportWorkflowService
{
    Task<ExportWorkflowResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken);
}

public sealed class ExportWorkflowResult
{
    private ExportWorkflowResult(
        ExportResult result,
        ExportErrorCategory errorCategory,
        ExportRecoveryAction recoveryAction,
        int attempts,
        Exception? exception,
        bool rolledBack)
    {
        Result = result;
        ErrorCategory = errorCategory;
        RecoveryAction = recoveryAction;
        Attempts = attempts;
        Exception = exception;
        RolledBack = rolledBack;
    }

    public ExportResult Result { get; }

    public ExportErrorCategory ErrorCategory { get; }

    public ExportRecoveryAction RecoveryAction { get; }

    public int Attempts { get; }

    public Exception? Exception { get; }

    public bool RolledBack { get; }

    public static ExportWorkflowResult Success(ExportResult result, int attempts) =>
        new(result, ExportErrorCategory.Unknown, ExportRecoveryAction.None, attempts, null, false);

    public static ExportWorkflowResult Failure(
        ExportResult result,
        ExportErrorCategory errorCategory,
        ExportRecoveryAction recoveryAction,
        int attempts,
        Exception? exception,
        bool rolledBack) =>
        new(result, errorCategory, recoveryAction, attempts, exception, rolledBack);

    public static ExportWorkflowResult Skipped(ExportResult result, int attempts) =>
        new(result, ExportErrorCategory.Validation, ExportRecoveryAction.Skip, attempts, null, false);

    public static ExportWorkflowResult Cancelled(int attempts) =>
        new(ExportResult.Fail("E_USER_CANCEL", "Cancelled."),
            ExportErrorCategory.Cancelled, ExportRecoveryAction.Cancel, attempts, null, false);
}
