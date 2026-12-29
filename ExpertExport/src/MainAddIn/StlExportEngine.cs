using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Inventor;
using InventorExport.Core.Platform;
using InventorExport.Engines;

namespace InventorExport.AddIn;

/// <summary>Inventor-specific binary STL exporter. All COM calls stay on the caller's STA thread.</summary>
internal sealed class StlExportEngine : IExportEngine
{
    private const string StlTranslatorId = "{533E9A98-FC3B-11D4-8E7E-0010B541CD80}";
    private readonly dynamic _application;
    private readonly ExportFileVerifier _verifier = new();

    public StlExportEngine(dynamic application)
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
        var validation = InventorExportEngineSupport.ValidateBasicRequest(request, ExportFormat.Stl, "STL");
        if (validation is not null)
            return validation;

        var pathValidation = ExportFileTransaction.ValidateOutputPath(request, ExportFormat.Stl, "STL", out var finalPath);
        if (!pathValidation.Success)
            return pathValidation;

        cancellationToken.ThrowIfCancellationRequested();
        InventorThreadGuard.Assert();
        var staging = ExportFileTransaction.CreateStagingPath(finalPath, ExportFormat.Stl, "STL", AddInDiagnostics.Write);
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
                _application, request.FullName, "STL", false, out previousDocument, out openedByEngine, ref stage);
            if (document is null)
                return ExportResult.Fail("E_OPEN", "Inventor could not open the source document.");

            stage = "DOCUMENT_TYPE";
            var documentType = (DocumentTypeEnum)document.DocumentType;
            if (documentType is not (DocumentTypeEnum.kPartDocumentObject or DocumentTypeEnum.kAssemblyDocumentObject))
                return ExportResult.Fail("E_DOCUMENT_TYPE", "STL export requires a part or assembly document.");

            stage = "DEPENDENCIES";
            if (!InventorDependencyGuard.Validate((object)document, "STL", out var dependencyError))
                return ExportResult.Fail("E_MISSING_REFERENCES", dependencyError);

            var unitSnapshot = (DocumentUnitSnapshot)InventorUnitReader.Read(document);
            var unitPlan = ExportUnitPolicy.Resolve(ExportFormat.Stl, unitSnapshot.LengthUnit, request.TargetLengthUnit);
            if (!unitPlan.IsValid)
                return ExportResult.Fail("E_UNIT_OVERRIDE_UNSUPPORTED", unitPlan.Error);
            AddInDiagnostics.WriteSource($"STL UNITS | {unitSnapshot.ToLogString()} | {unitPlan.GetSummary()} | binary=true | resolution=high");
            if (!string.IsNullOrWhiteSpace(request.ModelState))
            {
                previousModelStateName = Convert.ToString(document.ModelStateName) ?? string.Empty;
                modelStatePlan = new ModelStatePlan(previousModelStateName, request.ModelState);
            }
            if (modelStatePlan?.RequiresActivation == true)
            {
                stage = "ACTIVATE_MODEL_STATE";
                modelStateChanged = true;
                InventorExportEngineSupport.ActivateModelState(document, modelStatePlan.RequestedName!, "STL");
                AddInDiagnostics.WriteSource($"STL MODEL STATE | from={modelStatePlan.CurrentName} | to={modelStatePlan.RequestedName}");
            }

            cancellationToken.ThrowIfCancellationRequested();
            stage = "GET_STL_TRANSLATOR";
            translator = _application.ApplicationAddIns.ItemById(StlTranslatorId);
            if (translator is null)
                return ExportResult.Fail("E_STL_TRANSLATOR", "The Inventor STL translator add-in is unavailable.");

            stage = "CREATE_TRANSLATION_CONTEXT";
            context = _application.TransientObjects.CreateTranslationContext();
            context.Type = IOMechanismEnum.kFileBrowseIOMechanism;
            stage = "CREATE_STL_OPTIONS";
            options = _application.TransientObjects.CreateNameValueMap();
            if (!Convert.ToBoolean(translator.HasSaveCopyAsOptions(document, context, options)))
                return ExportResult.Fail("E_STL_OPTIONS", "The STL translator did not expose save-copy options.");
            options.set_Value("OutputFileType", StlExportOptions.BinaryOutput);
            options.set_Value("ExportUnits", StlExportOptions.GetExportUnits(unitPlan.EffectiveUnit));
            options.set_Value("ExportFileStructure", StlExportOptions.OneFile);
            options.set_Value("Resolution", StlExportOptions.HighResolution);
            options.set_Value("ExportColor", StlExportOptions.ExportColor);

            stage = "CREATE_DATA_MEDIUM";
            dataMedium = _application.TransientObjects.CreateDataMedium();
            dataMedium.FileName = tempPath;
            AddInDiagnostics.WriteSource($"STL START | binary | {DocumentUnits.GetSymbol(unitPlan.EffectiveUnit)} | high | {request.FullName} | {finalPath} | model_state={request.ModelState}");
            stage = "SAVE_COPY_AS";
            translator.SaveCopyAs(document, context, options, dataMedium);

            var transactionResult = ExportFileTransaction.VerifyAndCommit(
                _verifier, staging, ExportFormat.Stl, cancellationToken, "STL", null,
                AddInDiagnostics.Write, stageValue => stage = stageValue);
            if (!transactionResult.Success)
                return transactionResult;

            AddInDiagnostics.WriteSource("STL PASS | " + finalPath);
            return ExportResult.Ok(finalPath);
        }
        catch (OperationCanceledException)
        {
            return ExportResult.Fail("E_USER_CANCEL", "STL export was cancelled.");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource($"STL FAIL | stage={stage} | hresult=0x{ex.HResult:X8} | {request.FullName} | {ex}");
            return ExportResult.Fail("E_STL_EXPORT", ex.Message);
        }
        finally
        {
            InventorExportEngineSupport.RestoreModelState(document, modelStateChanged, modelStatePlan, previousModelStateName, "STL");
            ExportFileTransaction.CleanupStagingPath(tempPath, "STL", AddInDiagnostics.Write);

            InventorExportEngineSupport.ReleaseComObject(dataMedium, "DataMedium", "STL");
            InventorExportEngineSupport.ReleaseComObject(options, "STL options", "STL");
            InventorExportEngineSupport.ReleaseComObject(context, "TranslationContext", "STL");
            InventorExportEngineSupport.ReleaseComObject(translator, "STL translator", "STL");
            InventorExportEngineSupport.CloseDocument(document, openedByEngine, "STL");
            InventorExportEngineSupport.RestoreActiveDocument(previousDocument, "STL");
        }
    }
}
