using System.Collections.Generic;
using System.Linq;

namespace InventorExport.Engines;

public sealed class CandidateCollectionResult
{
    public CandidateCollectionResult(
        IEnumerable<ExportCandidate> candidates,
        IEnumerable<CandidateCollectionIssue> issues,
        int scannedFiles,
        SmartSourceDecision? decision = null)
    {
        Candidates = candidates.ToList().AsReadOnly();
        Issues = issues.ToList().AsReadOnly();
        ScannedFiles = scannedFiles;
        Decision = decision;
    }

    public IReadOnlyList<ExportCandidate> Candidates { get; }
    public IReadOnlyList<CandidateCollectionIssue> Issues { get; }
    public int ScannedFiles { get; }
    public SmartSourceDecision? Decision { get; }
}