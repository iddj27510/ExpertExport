namespace InventorExport.Engines;

public sealed class ExportResult
{
    private ExportResult(bool success, string? outputPath, string? errorCode, string? errorMessage)
    {
        Success = success;
        OutputPath = outputPath;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }

    public bool Success { get; }

    public string? OutputPath { get; }

    public string? ErrorCode { get; }

    public string? ErrorMessage { get; }

    public static ExportResult Ok(string outputPath) => new(true, outputPath, null, null);

    public static ExportResult Skip(string reason) => new(false, null, "E_SKIP", reason);

    public static ExportResult Fail(string code, string message) => new(false, null, code, message);
}
