using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Inventor;
using InventorExport.Core.Platform;
using InventorExport.Engines;

namespace InventorExport.AddIn;

/// <summary>Inventor-specific PDF exporter. All COM calls stay on the caller's STA thread.</summary>
internal sealed class PdfExportEngine : IExportEngine
{
    private const string PdfTranslatorId = "{0AC6FD96-2F4D-42CE-8BE0-8AEA580399E4}";
    private readonly dynamic _application;
    private readonly ExportFileVerifier _verifier = new();

    public PdfExportEngine(dynamic application)
    {
        _application = application ?? throw new ArgumentNullException(nameof(application));
    }

    public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
    {
        // Intentionally no Task.Run: Inventor COM is STA-bound.
        return Task.FromResult(ExportCore(request, cancellationToken));
    }

    private ExportResult ExportCore(ExportRequest request, CancellationToken cancellationToken)
    {
        InventorThreadGuard.Assert();
        var validation = InventorExportEngineSupport.ValidateBasicRequest(request, ExportFormat.Pdf, "PDF");
        if (validation is not null)
            return validation;

        var pathValidation = ExportFileTransaction.ValidateOutputPath(request, ExportFormat.Pdf, "PDF", out var finalPath);
        if (!pathValidation.Success)
            return pathValidation;

        cancellationToken.ThrowIfCancellationRequested();
        var staging = ExportFileTransaction.CreateStagingPath(
            finalPath, ExportFormat.Pdf, "PDF", AddInDiagnostics.Write);
        var tempPath = staging.TempPath;
        dynamic? document = null;
        dynamic? previousDocument = null;
        dynamic? translator = null;
        dynamic? context = null;
        Inventor.NameValueMap? options = null;
        dynamic? dataMedium = null;
        var openedByEngine = false;
        var previousModelStateName = string.Empty;
        var modelStateChanged = false;
        ModelStatePlan? modelStatePlan = null;
        var stage = "INIT";

        try
        {
            document = InventorExportEngineSupport.OpenAndActivateDocument(
                _application, request.FullName, "PDF", false, out previousDocument, out openedByEngine, ref stage);
            if (document is null)
                return ExportResult.Fail("E_OPEN", "Inventor could not open the source document.");

            stage = "DOCUMENT_TYPE";
            var documentType = (DocumentTypeEnum)document.DocumentType;
            if (documentType is not (DocumentTypeEnum.kPartDocumentObject or
                                     DocumentTypeEnum.kAssemblyDocumentObject or
                                     DocumentTypeEnum.kDrawingDocumentObject or
                                     DocumentTypeEnum.kPresentationDocumentObject))
                return ExportResult.Fail("E_DOCUMENT_TYPE", "PDF export requires a part, assembly, drawing or presentation document.");

            stage = "DEPENDENCIES";
            if (!InventorDependencyGuard.Validate((object)document, "PDF", out var dependencyError))
                return ExportResult.Fail("E_MISSING_REFERENCES", dependencyError);

            var unitSnapshot = (DocumentUnitSnapshot)InventorUnitReader.Read(document);
            var unitPlan = ExportUnitPolicy.Resolve(ExportFormat.Pdf, unitSnapshot.LengthUnit, request.TargetLengthUnit);
            if (!unitPlan.IsValid)
                return ExportResult.Fail("E_UNIT_OVERRIDE_UNSUPPORTED", unitPlan.Error);
            AddInDiagnostics.WriteSource($"PDF UNITS | {unitSnapshot.ToLogString()} | {unitPlan.GetSummary()}");

            if (!string.IsNullOrWhiteSpace(request.ModelState))
            {
                if (documentType is not (DocumentTypeEnum.kPartDocumentObject or DocumentTypeEnum.kAssemblyDocumentObject))
                    return ExportResult.Fail("E_MODEL_STATE", "PDF Model State export requires a part or assembly document.");
                previousModelStateName = Convert.ToString(document.ModelStateName) ?? string.Empty;
                modelStatePlan = new ModelStatePlan(previousModelStateName, request.ModelState);
            }
            if (modelStatePlan?.RequiresActivation == true)
            {
                stage = "ACTIVATE_MODEL_STATE";
                modelStateChanged = true;
                InventorExportEngineSupport.ActivateModelState(document, modelStatePlan.RequestedName!, "PDF");
                AddInDiagnostics.WriteSource($"PDF MODEL STATE | from={modelStatePlan.CurrentName} | to={modelStatePlan.RequestedName}");
            }

            cancellationToken.ThrowIfCancellationRequested();
            stage = "GET_PDF_TRANSLATOR";
            translator = _application.ApplicationAddIns.ItemById(PdfTranslatorId);
            if (translator is null)
                return ExportResult.Fail("E_PDF_TRANSLATOR", "The Inventor PDF translator add-in is unavailable.");

            stage = "CREATE_TRANSLATION_CONTEXT";
            context = _application.TransientObjects.CreateTranslationContext();
            context.Type = IOMechanismEnum.kFileBrowseIOMechanism;
            stage = "CREATE_PDF_OPTIONS";
            options = _application.TransientObjects.CreateNameValueMap();
            if (documentType == DocumentTypeEnum.kDrawingDocumentObject &&
                Convert.ToBoolean(translator.HasSaveCopyAsOptions(document, context, options)))
            {
                options.set_Value("All_Color_AS_Black", 0);
                options.set_Value("Vector_Resolution", 400);
                options.set_Value("Sheet_Range", PrintRangeEnum.kPrintAllSheets);
            }

            stage = "CREATE_DATA_MEDIUM";
            dataMedium = _application.TransientObjects.CreateDataMedium();
            dataMedium.FileName = tempPath;
            AddInDiagnostics.WriteSource($"PDF START | {request.FullName} | {finalPath} | model_state={request.ModelState}");
            stage = "SAVE_COPY_AS";
            translator.SaveCopyAs(document, context, options, dataMedium);

            ExportFileVerifier transactionVerifier = _verifier;
            ExportStagingPath transactionStaging = staging;
            Action<string> transactionLog = AddInDiagnostics.Write;
            Action<string> transactionStage = stageValue => stage = stageValue;
            var transactionResult = ExportFileTransaction.VerifyAndCommit(
                transactionVerifier, transactionStaging, ExportFormat.Pdf, cancellationToken, "PDF", null,
                transactionLog, transactionStage);
            if (!transactionResult.Success)
                return transactionResult;

            AddInDiagnostics.WriteSource("PDF PASS | " + finalPath);
            return ExportResult.Ok(finalPath);
        }
        catch (OperationCanceledException)
        {
            return ExportResult.Fail("E_USER_CANCEL", "PDF export was cancelled.");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource($"PDF FAIL | stage={stage} | hresult=0x{ex.HResult:X8} | {request.FullName} | {ex}");
            return ExportResult.Fail("E_PDF_EXPORT", ex.Message);
        }
        finally
        {
            InventorExportEngineSupport.RestoreModelState(document, modelStateChanged, modelStatePlan, previousModelStateName, "PDF");
            ExportFileTransaction.CleanupStagingPath(tempPath, "PDF", AddInDiagnostics.Write);

            InventorExportEngineSupport.ReleaseComObject(dataMedium, "DataMedium", "PDF");
            InventorExportEngineSupport.ReleaseComObject(options, "PDF options", "PDF");
            InventorExportEngineSupport.ReleaseComObject(context, "TranslationContext", "PDF");
            InventorExportEngineSupport.ReleaseComObject(translator, "PDF translator", "PDF");
            InventorExportEngineSupport.CloseDocument(document, openedByEngine, "PDF");
            InventorExportEngineSupport.RestoreActiveDocument(previousDocument, "PDF");
        }
    }
}
