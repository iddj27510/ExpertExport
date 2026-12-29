namespace InventorExport.Engines.Feedback;

public sealed class FeedbackAttachmentValidation
{
    private FeedbackAttachmentValidation(bool success, string code, string message)
    {
        Success = success;
        Code = code;
        Message = message;
    }

    public bool Success { get; }
    public string Code { get; }
    public string Message { get; }

    public static FeedbackAttachmentValidation Ok() => new(true, "OK", string.Empty);
    public static FeedbackAttachmentValidation Fail(string code, string message) => new(false, code, message);
}