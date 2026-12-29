namespace InventorExport.Core.History;

public sealed class SessionHistoryOutput
{
    public int Ordinal { get; set; }
    public string SourcePath { get; set; } = string.Empty;
    public string OutputPath { get; set; } = string.Empty;
    public string ExportStatus { get; set; } = string.Empty;
    public string VerifyStatus { get; set; } = string.Empty;
}