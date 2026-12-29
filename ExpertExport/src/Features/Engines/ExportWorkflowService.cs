using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Core.Diagnostics;
using InventorExport.Engines.Diagnostics;

namespace InventorExport.Engines;

/// <summary>Shared per-item export workflow used by Expert Export and Quick Export automation.</summary>
public sealed class ExportWorkflowService : IExportWorkflowService
{
    private readonly IExportEngine? _engine;
    private readonly ExportRecoveryPolicy _policy;
    private readonly Action<string, Exception?> _logger;

    public ExportWorkflowService(
        IExportEngine? engine,
        ExportRecoveryPolicy? policy = null,
        Action<string, Exception?>? logger = null)
    {
        _engine = engine;
        _policy = policy ?? ExportRecoveryPolicy.Default;
        _logger = logger ?? ((message, exception) =>
            LocalLog.Write(LocalLogLevel.Error,
                message + (exception is null ? string.Empty : " | " + exception)));
    }

    public async Task<ExportWorkflowResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));
        if (_engine is null)
        {
            return Complete(ExportWorkflowResult.Failure(
                ExportResult.Fail("E_ENGINE_UNAVAILABLE", "The Inventor export engine is not loaded."),
                ExportErrorCategory.Translator,
                ExportRecoveryAction.Fail,
                0,
                null,
                false));
        }

        var lastResult = ExportResult.Fail("E_EXPORT", "Export did not run.");
        var category = ExportErrorCategory.Unknown;
        Exception? lastException = null;

        for (var attempt = 1; attempt <= _policy.MaxAttempts; attempt++)
        {
            if (cancellationToken.IsCancellationRequested)
                return Complete(ExportWorkflowResult.Cancelled(attempt - 1));

            try
            {
                var result = await _engine.ExportAsync(request, cancellationToken);
                if (result.Success)
                    return Complete(ExportWorkflowResult.Success(result, attempt));

                lastResult = result;
                lastException = null;
                category = ExportErrorTaxonomy.Categorize(result.ErrorCode, null);

                if (category == ExportErrorCategory.Cancelled || cancellationToken.IsCancellationRequested)
                    return Complete(ExportWorkflowResult.Cancelled(attempt));

                if (string.Equals(result.ErrorCode, "E_SKIP", StringComparison.OrdinalIgnoreCase))
                    return Complete(ExportWorkflowResult.Skipped(result, attempt));

                if (!_policy.ShouldRetry(category, attempt))
                {
                    var rolledBack = RollbackVerificationFailure(request, result);
                    return Complete(ExportWorkflowResult.Failure(
                        result,
                        category,
                        GetTerminalAction(category),
                        attempt,
                        null,
                        rolledBack));
                }

                var delay = _policy.GetDelay(attempt);
                Log($"RETRY | attempt={attempt} | category={category} | delay_ms={delay.TotalMilliseconds:0} | code={result.ErrorCode}");
                try { await Task.Delay(delay, cancellationToken); }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    return Complete(ExportWorkflowResult.Cancelled(attempt));
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return Complete(ExportWorkflowResult.Cancelled(attempt));
            }
            catch (Exception ex)
            {
                lastException = ex;
                category = ExportErrorTaxonomy.Categorize(null, ex);
                Log($"ERROR | attempt={attempt} | category={category} | code={lastResult.ErrorCode}", ex);

                if (!_policy.ShouldRetry(category, attempt))
                {
                    return Complete(ExportWorkflowResult.Failure(
                        ExportResult.Fail("E_EXPORT", ex.Message),
                        category,
                        GetTerminalAction(category),
                        attempt,
                        ex,
                        false));
                }

                var delay = _policy.GetDelay(attempt);
                try { await Task.Delay(delay, cancellationToken); }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    return Complete(ExportWorkflowResult.Cancelled(attempt));
                }
            }
        }

        return Complete(ExportWorkflowResult.Failure(
            lastResult,
            category,
            GetTerminalAction(category),
            _policy.MaxAttempts,
            lastException,
            false));
    }

    private bool RollbackVerificationFailure(ExportRequest request, ExportResult result)
    {
        if (result.ErrorCode is null ||
            !result.ErrorCode.StartsWith("E_VERIFY_", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(request.OutputPath) ||
            !File.Exists(request.OutputPath))
            return false;

        try
        {
            File.Delete(request.OutputPath);
            Log("ROLLBACK | deleted unverified output | " + request.OutputPath);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Log("ROLLBACK_FAIL | " + request.OutputPath, ex);
            return false;
        }
    }

    private static ExportRecoveryAction GetTerminalAction(ExportErrorCategory category) =>
        category == ExportErrorCategory.Cancelled
            ? ExportRecoveryAction.Cancel
            : ExportRecoveryAction.Fail;

    private ExportWorkflowResult Complete(ExportWorkflowResult result)
    {
        ExportDiagnosticsContext.Record(result);
        Log($"RESULT | category={result.ErrorCategory} | action={result.RecoveryAction} | attempts={result.Attempts} | rolled_back={result.RolledBack}");
        return result;
    }

    private void Log(string message, Exception? exception = null)
    {
        try { _logger(message, exception); }
        catch
        {
            // Logging must never change the export result.
        }
    }
}
