using System.Threading;
using System.Threading.Tasks;

namespace InventorExport.Engines;

/// <summary>Host adapter contract. Implementations containing Inventor API belong only in MainAddIn.</summary>
public interface IExportEngine
{
    Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken);
}
