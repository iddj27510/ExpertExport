using InventorExport.Engines.ExportScope;

namespace InventorExport.Engines;

public sealed class CandidateCollectionOptions
{
    public SourceMode SourceMode { get; set; } = SourceMode.ActiveDocument;

    public string SourceFolder { get; set; } = string.Empty;

    public bool IncludeSubfolders { get; set; }

    public bool IncludeAssemblies { get; set; }

    public int MaxDepth { get; set; } = RuntimeLimits.DefaultMaxAssemblyDepth;

    public ExportScopeRequest? Scope { get; set; }
}
