using System;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines;

namespace InventorExport.AddIn;

/// <summary>Routes export requests to the supported Inventor-specific engine.</summary>
internal sealed class FormatExportEngine : IExportEngine
{
    private readonly DxfExportEngine _dxf;
    private readonly StepExportEngine _step;
    private readonly StlExportEngine _stl;
    private readonly PdfExportEngine _pdf;

    public FormatExportEngine(dynamic application)
    {
        _dxf = new DxfExportEngine(application);
        _step = new StepExportEngine(application);
        _stl = new StlExportEngine(application);
        _pdf = new PdfExportEngine(application);
    }

    public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
    {
        if (request is null)
            return Task.FromResult(ExportResult.Fail("E_ARGUMENT", "Export request is required."));
        return request.Format switch
        {
            ExportFormat.Dxf => _dxf.ExportAsync(request, cancellationToken),
            ExportFormat.Step => _step.ExportAsync(request, cancellationToken),
            ExportFormat.Stl => _stl.ExportAsync(request, cancellationToken),
            ExportFormat.Pdf => _pdf.ExportAsync(request, cancellationToken),
            _ => Task.FromResult(ExportResult.Fail("E_FORMAT", "Unsupported export format. V1 supports PDF, DXF, STEP AP214 and STL."))
        };
    }
}