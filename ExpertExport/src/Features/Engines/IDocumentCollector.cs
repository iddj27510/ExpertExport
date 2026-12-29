using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace InventorExport.Engines;

public interface IDocumentCollector
{
    CandidateCollectionResult Collect(CandidateCollectionOptions options);
    CandidateCollectionResult CollectSmart(CandidateCollectionOptions options, IEnumerable<string>? recentFolders = null);
    CandidateCollectionResult CollectDocumentByPath(string fullPath, CandidateCollectionOptions options);
}

public interface IAsyncDocumentCollector : IDocumentCollector
{
    Task<CandidateCollectionResult> CollectAsync(CandidateCollectionOptions options, CancellationToken cancellationToken = default);
}

public interface IActiveDocumentStatusProvider
{
    bool HasActiveDocument { get; }
}