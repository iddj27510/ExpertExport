namespace InventorExport.Engines;

/// <summary>
/// Session-only literal find/replace options used by naming preview and export.
/// The find text is never interpreted as a regular expression.
/// </summary>
public sealed class BatchRenameOptions
{
    public BatchRenameOptions(string find, string? replace, bool applyToCandidateNames,
        bool applyToOutputTemplate, bool caseSensitive)
    {
        Find = find ?? string.Empty;
        Replace = replace ?? string.Empty;
        ApplyToCandidateNames = applyToCandidateNames;
        ApplyToOutputTemplate = applyToOutputTemplate;
        CaseSensitive = caseSensitive;
    }

    public string Find { get; }

    public string Replace { get; }

    public bool ApplyToCandidateNames { get; }

    public bool ApplyToOutputTemplate { get; }

    public bool CaseSensitive { get; }

    public bool IsActive =>
        Find.Length > 0 && (ApplyToCandidateNames || ApplyToOutputTemplate);
}
