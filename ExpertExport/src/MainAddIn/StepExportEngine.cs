using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Inventor;
using InventorExport.Core.Platform;
using InventorExport.Engines;

namespace InventorExport.AddIn;

/// <summary>Inventor-specific STEP AP214 exporter. All COM calls stay on the caller's STA thread.</summary>
internal sealed class StepExportEngine : IExportEngine
{
    private const string StepTranslatorId = "{90AF7F40-0C01-11D5-8E83-0010B541CD80}";
    private readonly dynamic _application;
    private readonly ExportFileVerifier _verifier = new();

    public StepExportEngine(dynamic application)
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
        var validation = InventorExportEngineSupport.ValidateBasicRequest(request, ExportFormat.Step, "STEP");
        if (validation is not null)
            return validation;

        var pathValidation = ExportFileTransaction.ValidateOutputPath(request, ExportFormat.Step, "STEP", out var finalPath);
        if (!pathValidation.Success)
            return pathValidation;

        cancellationToken.ThrowIfCancellationRequested();
        var staging = ExportFileTransaction.CreateStagingPath(
            finalPath, ExportFormat.Step, "STEP", AddInDiagnostics.Write);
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
                _application, request.FullName, "STEP", false, out previousDocument, out openedByEngine, ref stage);
            if (document is null)
                return ExportResult.Fail("E_OPEN", "Inventor could not open the source document.");

            stage = "DOCUMENT_TYPE";
            var documentType = (DocumentTypeEnum)document.DocumentType;
            if (documentType is not (DocumentTypeEnum.kPartDocumentObject or DocumentTypeEnum.kAssemblyDocumentObject))
                return ExportResult.Fail("E_DOCUMENT_TYPE", "STEP export requires a part or assembly document.");

            stage = "DEPENDENCIES";
            if (!InventorDependencyGuard.Validate((object)document, "STEP", out var dependencyError))
                return ExportResult.Fail("E_MISSING_REFERENCES", dependencyError);

            var unitSnapshot = (DocumentUnitSnapshot)InventorUnitReader.Read(document);
            var sourceLengthUnit = unitSnapshot.LengthUnit;
            var unitPlan = ExportUnitPolicy.Resolve(ExportFormat.Step, sourceLengthUnit, request.TargetLengthUnit);
            if (!unitPlan.IsValid)
                return ExportResult.Fail("E_UNIT_OVERRIDE_UNSUPPORTED", unitPlan.Error);
            AddInDiagnostics.WriteSource($"STEP UNITS | {unitSnapshot.ToLogString()} | {unitPlan.GetSummary()}");

            if (!string.IsNullOrWhiteSpace(request.ModelState))
            {
                previousModelStateName = Convert.ToString(document.ModelStateName) ?? string.Empty;
                modelStatePlan = new ModelStatePlan(previousModelStateName, request.ModelState);
            }
            if (modelStatePlan?.RequiresActivation == true)
            {
                stage = "ACTIVATE_MODEL_STATE";
                modelStateChanged = true;
                InventorExportEngineSupport.ActivateModelState(document, modelStatePlan.RequestedName!, "STEP");
                AddInDiagnostics.WriteSource($"STEP MODEL STATE | from={modelStatePlan.CurrentName} | to={modelStatePlan.RequestedName}");
            }

            cancellationToken.ThrowIfCancellationRequested();
            stage = "GET_STEP_TRANSLATOR";
            translator = _application.ApplicationAddIns.ItemById(StepTranslatorId);
            if (translator is null)
                return ExportResult.Fail("E_STEP_TRANSLATOR", "The Inventor STEP translator add-in is unavailable.");

            stage = "CREATE_TRANSLATION_CONTEXT";
            context = _application.TransientObjects.CreateTranslationContext();
            context.Type = IOMechanismEnum.kFileBrowseIOMechanism;
            stage = "CREATE_STEP_OPTIONS";
            options = _application.TransientObjects.CreateNameValueMap();
            if (!Convert.ToBoolean(translator.HasSaveCopyAsOptions(document, context, options)))
                return ExportResult.Fail("E_STEP_OPTIONS", "The STEP translator did not expose save-copy options.");
            options.set_Value("ApplicationProtocolType", StepExportOptions.Ap214);

            stage = "CREATE_DATA_MEDIUM";
            dataMedium = _application.TransientObjects.CreateDataMedium();
            dataMedium.FileName = tempPath;
            AddInDiagnostics.WriteSource($"STEP START | AP214 | {request.FullName} | {finalPath} | model_state={request.ModelState}");
            stage = "SAVE_COPY_AS";
            translator.SaveCopyAs(document, context, options, dataMedium);

            ExportFileVerifier transactionVerifier = _verifier;
            ExportStagingPath transactionStaging = staging;
            DocumentLengthUnit? transactionLengthUnit = unitPlan.EffectiveUnit == DocumentLengthUnit.Unknown ? null : unitPlan.EffectiveUnit;
            Action<string> transactionLog = AddInDiagnostics.Write;
            Action<string> transactionStage = stageValue => stage = stageValue;
            var transactionResult = ExportFileTransaction.VerifyAndCommit(
                transactionVerifier, transactionStaging, ExportFormat.Step, cancellationToken, "STEP", transactionLengthUnit,
                transactionLog, transactionStage);
            if (!transactionResult.Success)
                return transactionResult;

            AddInDiagnostics.WriteSource("STEP PASS | " + finalPath);
            return ExportResult.Ok(finalPath);
        }
        catch (OperationCanceledException)
        {
            return ExportResult.Fail("E_USER_CANCEL", "STEP export was cancelled.");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource($"STEP FAIL | stage={stage} | hresult=0x{ex.HResult:X8} | {request.FullName} | {ex}");
            return ExportResult.Fail("E_STEP_EXPORT", ex.Message);
        }
        finally
        {
            InventorExportEngineSupport.RestoreModelState(document, modelStateChanged, modelStatePlan, previousModelStateName, "STEP");
            ExportFileTransaction.CleanupStagingPath(tempPath, "STEP", AddInDiagnostics.Write);

            InventorExportEngineSupport.ReleaseComObject(dataMedium, "DataMedium", "STEP");
            InventorExportEngineSupport.ReleaseComObject(options, "STEP options", "STEP");
            InventorExportEngineSupport.ReleaseComObject(context, "TranslationContext", "STEP");
            InventorExportEngineSupport.ReleaseComObject(translator, "STEP translator", "STEP");
            InventorExportEngineSupport.CloseDocument(document, openedByEngine, "STEP");
            InventorExportEngineSupport.RestoreActiveDocument(previousDocument, "STEP");
        }
    }

}
