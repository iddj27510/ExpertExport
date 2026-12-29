namespace InventorExport.Core.History;

public sealed class SessionHistoryOperationResult
{
    private SessionHistoryOperationResult(bool success, string code, string message)
    {
        Success = success;
        Code = code;
        Message = message;
    }

    public bool Success { get; }
    public string Code { get; }
    public string Message { get; }

    public static SessionHistoryOperationResult Ok(string code = "OK", string message = "") => new(true, code, message);
    public static SessionHistoryOperationResult Denied(string message = "Session history is not available.") => new(false, "UNAVAILABLE", message);
    public static SessionHistoryOperationResult Failed(string message) => new(false, "HISTORY_ERROR", message);
}
