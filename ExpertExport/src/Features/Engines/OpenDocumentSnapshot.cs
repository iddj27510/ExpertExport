namespace InventorExport.Engines;

public sealed class OpenDocumentSnapshot
{
    public string FullPath { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public InventorDocumentKind Kind { get; set; } = InventorDocumentKind.Unknown;
    public bool IsActive { get; set; }
    public bool IsSaved { get; set; } = true;
}