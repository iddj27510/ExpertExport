namespace InventorExport.Engines.Feedback;

public sealed class FeedbackAttachment
{
    public string OriginalFileName { get; set; } = string.Empty;
    public string NeutralFileName { get; set; } = string.Empty;
    public byte[] Content { get; set; } = System.Array.Empty<byte>();
    public string Sha256 { get; set; } = string.Empty;
    public int PixelWidth { get; set; }
    public int PixelHeight { get; set; }
    public bool WasResized { get; set; }
    public bool MetadataStripped { get; set; }
}