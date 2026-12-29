namespace InventorExport.Engines;

public sealed class CandidateCollectionIssue
{
    public CandidateCollectionIssue(string path, string message)
    {
        Path = path;
        Message = message;
    }

    public string Path { get; }

    public string Message { get; }
}
