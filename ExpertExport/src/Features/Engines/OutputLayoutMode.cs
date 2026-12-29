namespace InventorExport.Engines;

public enum OutputLayoutMode
{
    Flat,
    MirrorSourceFolders,
    PerAssemblyFolder
}

public static class OutputLayoutExtensions
{
    public static OutputLayoutMode Parse(string? value) => (value ?? string.Empty).Trim().ToLowerInvariant() switch
    {
        "mirror source folders" or "mirrorsourcefolders" => OutputLayoutMode.MirrorSourceFolders,
        "per assembly folder" or "perassemblyfolder" => OutputLayoutMode.PerAssemblyFolder,
        _ => OutputLayoutMode.Flat
    };

    public static string ToDisplayName(OutputLayoutMode mode) => mode switch
    {
        OutputLayoutMode.MirrorSourceFolders => "Mirror source folders",
        OutputLayoutMode.PerAssemblyFolder => "Per assembly folder",
        _ => "Flat"
    };
}
