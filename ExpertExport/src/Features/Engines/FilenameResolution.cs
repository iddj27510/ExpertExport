namespace InventorExport.Engines;

public sealed class FilenameResolution
{
    public FilenameResolution(string fileName, int unresolvedTokenCount, bool usedDocumentFallback)
    {
        FileName = fileName;
        UnresolvedTokenCount = unresolvedTokenCount;
        UsedDocumentFallback = usedDocumentFallback;
    }

    public string FileName { get; }

    public int UnresolvedTokenCount { get; }

    public bool UsedDocumentFallback { get; }
}
