namespace InventorExport.Engines.Feedback;

public sealed class FeedbackPackageEntry
{
    public string RelativePath { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public long Length { get; set; }
}