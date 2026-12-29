using System.Collections.Generic;

namespace InventorExport.Engines.Feedback;

public sealed class FeedbackPackagePreview
{
    public List<FeedbackPackageEntry> Entries { get; } = new();
    public List<string> Warnings { get; } = new();
    public string PreviewText { get; set; } = string.Empty;
}