namespace InventorExport.Engines;

/// <summary>One non-mutating filename reservation result.</summary>
public sealed class NamingPreviewItem
{
    public string SourcePath { get; set; } = string.Empty;

    public string OriginalDisplayName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string OriginalOutputPath { get; set; } = string.Empty;

    public string OutputPath { get; set; } = string.Empty;

    public string OriginalTemplate { get; set; } = string.Empty;

    public string EffectiveTemplate { get; set; } = string.Empty;

    public int MatchCount { get; set; }

    public bool WasRenamed { get; set; }

    public bool IsSkipped { get; set; }

    public string Message { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public ExportDiffKind DiffKind { get; set; } = ExportDiffKind.Unknown;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
}
