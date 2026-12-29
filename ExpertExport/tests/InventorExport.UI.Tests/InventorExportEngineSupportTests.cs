using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using InventorExport.AddIn;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class InventorExportEngineSupportTests
{
    [Fact]
    public void BasicValidationRejectsNullRequest()
    {
        var result = InventorExportEngineSupport.ValidateBasicRequest(null, ExportFormat.Pdf, "PDF");

        Assert.NotNull(result);
        Assert.Equal("E_ARGUMENT", result!.ErrorCode);
    }

    [Fact]
    public void BasicValidationRejectsWrongFormat()
    {
        var request = new ExportRequest { Format = ExportFormat.Dxf };

        var result = InventorExportEngineSupport.ValidateBasicRequest(request, ExportFormat.Pdf, "PDF");

        Assert.NotNull(result);
        Assert.Equal("E_FORMAT", result!.ErrorCode);
    }

    [Fact]
    public void BasicValidationRejectsMissingSource()
    {
        var request = new ExportRequest
        {
            Format = ExportFormat.Pdf,
            FullName = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".ipt")
        };

        var result = InventorExportEngineSupport.ValidateBasicRequest(request, ExportFormat.Pdf, "PDF");

        Assert.NotNull(result);
        Assert.Equal("E_SOURCE_MISSING", result!.ErrorCode);
    }

    [Fact]
    public void BasicValidationRejectsMissingOutputReservation()
    {
        var source = Path.GetTempFileName();
        try
        {
            var request = new ExportRequest
            {
                Format = ExportFormat.Pdf,
                FullName = source,
                OutputFolder = string.Empty,
                OutputPath = string.Empty
            };

            var result = InventorExportEngineSupport.ValidateBasicRequest(request, ExportFormat.Pdf, "PDF");

            Assert.NotNull(result);
            Assert.Equal("E_OUTPUT_PATH", result!.ErrorCode);
        }
        finally
        {
            File.Delete(source);
        }
    }

    [Fact]
    public void BasicValidationAcceptsCompleteRequest()
    {
        var source = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".ipt");
        File.WriteAllText(source, string.Empty);
        try
        {
            var request = new ExportRequest
            {
                Format = ExportFormat.Pdf,
                FullName = source,
                OutputFolder = Path.GetTempPath(),
                OutputPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".pdf")
            };

            var result = InventorExportEngineSupport.ValidateBasicRequest(request, ExportFormat.Pdf, "PDF");

            Assert.Null(result);
        }
        finally
        {
            File.Delete(source);
        }
    }

    [Fact]
    public void BasicValidationRejectsUnsupportedDocumentType()
    {
        var source = Path.GetTempFileName();
        try
        {
            var request = new ExportRequest
            {
                Format = ExportFormat.Pdf,
                FullName = source,
                OutputFolder = Path.GetTempPath(),
                OutputPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".pdf")
            };

            var result = InventorExportEngineSupport.ValidateBasicRequest(request, ExportFormat.Pdf, "PDF");

            Assert.NotNull(result);
            Assert.Equal("E_FORMAT", result!.ErrorCode);
            Assert.Contains("not supported", result.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            File.Delete(source);
        }
    }

    [Fact]
    public void FindOpenDocumentUsesCaseInsensitiveFullPathMatch()
    {
        dynamic document = new ExpandoObject();
        document.FullFileName = @"C:\Models\Part.ipt";
        dynamic application = new ExpandoObject();
        application.Documents = new List<dynamic> { document };

        var found = InventorExportEngineSupport.FindOpenDocument(application, @"c:\models\part.ipt");

        Assert.Same(document, found);
    }

    [Fact]
    public void FindOpenDocumentReturnsNullWhenNoDocumentMatches()
    {
        dynamic document = new ExpandoObject();
        document.FullFileName = @"C:\Models\Part.ipt";
        dynamic application = new ExpandoObject();
        application.Documents = new List<dynamic> { document };

        var found = InventorExportEngineSupport.FindOpenDocument(application, @"C:\Models\Other.ipt");

        Assert.Null(found);
    }

    [Fact]
    public void CloseDocumentClosesOnlyEngineOpenedDocuments()
    {
        dynamic document = new ExpandoObject();
        var closeCount = 0;
        document.Close = new Action<bool>(_ => closeCount++);

        InventorExportEngineSupport.CloseDocument(document, false, "TEST");
        Assert.Equal(0, closeCount);

        InventorExportEngineSupport.CloseDocument(document, true, "TEST");
        Assert.Equal(1, closeCount);
    }

    [Fact]
    public void RestoreActiveDocumentActivatesPreviousDocument()
    {
        dynamic document = new ExpandoObject();
        var activated = false;
        document.Activate = new Action(() => activated = true);

        InventorExportEngineSupport.RestoreActiveDocument(document, "TEST");

        Assert.True(activated);
    }
}
