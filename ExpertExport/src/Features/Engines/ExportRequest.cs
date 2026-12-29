namespace InventorExport.Engines;

public sealed class ExportRequest
{
    public string FullName { get; set; } = string.Empty;

    public string OutputFolder { get; set; } = string.Empty;

    /// <summary>Exact path reserved by OutputPathPlanner. Prevents a second name-resolution pass during export.</summary>
    public string OutputPath { get; set; } = string.Empty;

    public string FileNameTemplate { get; set; } = "{doc:Name}";

    public ExportFormat Format { get; set; } = ExportFormat.Pdf;

    /// <summary>Null preserves document/source units, except STL which defaults to millimetres.</summary>
    public DocumentLengthUnit? TargetLengthUnit { get; set; }

    public CollisionMode CollisionMode { get; set; } = CollisionMode.Version;

    public bool KeepFlatPattern { get; set; }

    public string DxfVersion { get; set; } = "2018";

    /// <summary>Inventor model state to activate before export. Empty means the current state.</summary>
    public string ModelState { get; set; } = string.Empty;

    public string OuterProfileLayer { get; set; } = "0";

    public string InteriorProfilesLayer { get; set; } = "0";
}
