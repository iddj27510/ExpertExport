namespace InventorExport.Engines.Feedback;

public sealed class FeedbackPackageResult
{
    public string ZipPath { get; set; } = string.Empty;
    public string Sha256 { get; set; } = string.Empty;
    public string EmailDraft { get; set; } = string.Empty;
    public FeedbackPackagePreview Preview { get; set; } = new();
}