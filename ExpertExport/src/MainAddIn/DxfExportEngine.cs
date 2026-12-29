using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Inventor;
using InventorExport.Core.Platform;
using Microsoft.CSharp.RuntimeBinder;
using InventorExport.Engines;
using IOFile = System.IO.File;

namespace InventorExport.AddIn;

/// <summary>
/// Inventor-specific DXF exporter. All COM calls are made synchronously on the caller's STA thread.
/// The caller yields between items so the WPF UI can process input.
/// </summary>
internal sealed class DxfExportEngine : IExportEngine
{

    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(RuntimeLimits.DxfRetryDelayMilliseconds);
    private static readonly HashSet<string> SupportedVersions = new(
        new[] { "R12", "2000", "2004", "2007", "2010", "2013", "2018" },
        StringComparer.OrdinalIgnoreCase);

    private readonly dynamic _application;
    private readonly ExportFileVerifier _verifier = new();
#if EXPERTEXPORT_RUNTIME_ACCEPTANCE
    private static int _runtimeAcceptanceRetryInjected;
#endif

    public DxfExportEngine(dynamic application)
    {
        _application = application ?? throw new ArgumentNullException(nameof(application));
    }

    public Task<ExportResult> ExportAsync(ExportRequest request, CancellationToken cancellationToken)
    {
        // Intentionally no Task.Run: Inventor COM is STA-bound.
        return Task.FromResult(ExportCore(request, cancellationToken));
    }

    private sealed class RetryableExportException : Exception
    {
        public RetryableExportException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    private ExportResult ExportCore(ExportRequest request, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= RuntimeLimits.DxfMaxAttempts; attempt++)
        {
            try
            {
#if EXPERTEXPORT_RUNTIME_ACCEPTANCE
                if (attempt == 1 &&
                    System.IO.File.Exists(System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "ExpertExport", "runtime-acceptance-retry.flag")) &&
                    Interlocked.Exchange(ref _runtimeAcceptanceRetryInjected, 1) == 0)
                {
                    throw new RetryableExportException(
                        "Injected transient DXF failure for runtime acceptance.",
                        new IOException("Runtime acceptance fault injection."));
                }
#endif

                return ExportCoreOnce(request, cancellationToken);
            }
            catch (RetryableExportException) when (attempt < RuntimeLimits.DxfMaxAttempts)
            {
                AddInDiagnostics.WriteSource($"DXF RETRY | attempt={attempt + 1}/{RuntimeLimits.DxfMaxAttempts} | {request.FullName}");
                // Release abandoned COM wrappers before reopening the document.
                GC.Collect();
                GC.WaitForPendingFinalizers();
                Thread.Sleep(RetryDelay);
            }
            catch (RetryableExportException ex)
            {
                return ExportResult.Fail("E_DXF_EXPORT", ex.Message);
            }
        }

        return ExportResult.Fail("E_DXF_EXPORT", "DXF export failed after all retry attempts.");
    }

    private ExportResult ExportCoreOnce(ExportRequest request, CancellationToken cancellationToken)
    {
        InventorThreadGuard.Assert();
        var validation = InventorExportEngineSupport.ValidateBasicRequest(request, ExportFormat.Dxf, "DXF");
        if (validation is not null)
            return validation;
        if (!SupportedVersions.Contains(request.DxfVersion))
            return ExportResult.Fail("E_DXF_VERSION", "Unsupported DXF version: " + request.DxfVersion);
        var pathValidation = ExportFileTransaction.ValidateOutputPath(request, ExportFormat.Dxf, "DXF", out var finalPath);
        if (!pathValidation.Success)
            return pathValidation;

        cancellationToken.ThrowIfCancellationRequested();
        var staging = ExportFileTransaction.CreateStagingPath(
            finalPath, ExportFormat.Dxf, "DXF", AddInDiagnostics.Write);
        var tempPath = staging.TempPath;
        dynamic? document = null;
        dynamic? previousDocument = null;
        dynamic? definition = null;
        dynamic? flatPattern = null;
        dynamic? dataIO = null;
        var openedByEngine = false;
        var transaction = default(dynamic);
        var transactionActive = false;
        var previousModelStateName = string.Empty;
        var modelStateChanged = false;
        ModelStatePlan? modelStatePlan = null;
        var stage = "INIT";

        try
        {
            document = InventorExportEngineSupport.OpenAndActivateDocument(
                _application, request.FullName, "DXF", true, out previousDocument, out openedByEngine, ref stage);
            if (document is null)
                return ExportResult.Fail("E_OPEN", "Inventor could not open the source document.");

            stage = "DOCUMENT_TYPE";
            if ((DocumentTypeEnum)document.DocumentType != DocumentTypeEnum.kPartDocumentObject)
                return ExportResult.Fail("E_DOCUMENT_TYPE", "DXF flat-pattern export requires a part document.");

            stage = "DEPENDENCIES";
            if (!InventorDependencyGuard.Validate((object)document, "DXF", out var dependencyError))
                return ExportResult.Fail("E_MISSING_REFERENCES", dependencyError);

            var unitSnapshot = (DocumentUnitSnapshot)InventorUnitReader.Read(document);
            var sourceLengthUnit = unitSnapshot.LengthUnit;
            var unitPlan = ExportUnitPolicy.Resolve(ExportFormat.Dxf, sourceLengthUnit, request.TargetLengthUnit);
            if (!unitPlan.IsValid)
                return ExportResult.Fail("E_UNIT_OVERRIDE_UNSUPPORTED", unitPlan.Error);
            AddInDiagnostics.WriteSource($"DXF UNITS | {unitSnapshot.ToLogString()} | {unitPlan.GetSummary()}");

            if (!string.IsNullOrWhiteSpace(request.ModelState))
            {
                previousModelStateName = Convert.ToString(document.ModelStateName) ?? string.Empty;
                modelStatePlan = new ModelStatePlan(previousModelStateName, request.ModelState);
            }
            if (modelStatePlan?.RequiresActivation == true)
            {
                stage = "ACTIVATE_MODEL_STATE";
                modelStateChanged = true;
                try
                {
                    InventorExportEngineSupport.ActivateModelState(document, modelStatePlan.RequestedName!, "DXF");
                    AddInDiagnostics.WriteSource(
                        $"DXF MODEL STATE | from={modelStatePlan.CurrentName} | to={modelStatePlan.RequestedName}");
                }
                catch (Exception ex)
                {
                    AddInDiagnostics.WriteSource(
                        $"DXF MODEL STATE FAIL | requested={request.ModelState} | active={previousModelStateName} | {ex.Message}");
                    return ExportResult.Fail("E_MODEL_STATE", ex.Message);
                }
            }

            stage = "COMPONENT_DEFINITION";
            definition = document.ComponentDefinition;
            if ((ObjectTypeEnum)definition.Type != ObjectTypeEnum.kSheetMetalComponentDefinitionObject)
                return ExportResult.Fail("E_NOT_SHEET_METAL", "The selected part is not a sheet-metal document.");

            stage = "CHECK_GEOMETRY";
            dynamic? surfaceBodies = null;
            var surfaceBodyCount = -1;
            try
            {
                surfaceBodies = definition.SurfaceBodies;
                if (surfaceBodies is not null)
                    surfaceBodyCount = Convert.ToInt32(surfaceBodies.Count);
            }
            catch (Exception ex) when (ex is COMException or RuntimeBinderException or InvalidCastException)
            {
                AddInDiagnostics.WriteSource($"DXF GEOMETRY PROBE FAILED | {ex.Message}");
            }
            AddInDiagnostics.WriteSource($"DXF GEOMETRY PROBE | surface_bodies={surfaceBodyCount}");
            if (surfaceBodyCount == 0)
            {
                return ExportResult.Fail(
                    "E_DXF_NO_GEOMETRY",
                    "The sheet-metal part contains no body geometry. Open the source in Inventor and verify that its model is present before exporting DXF.");
            }

            stage = "HAS_FLAT_PATTERN";
            var hasFlatPattern = Convert.ToBoolean(definition.HasFlatPattern);
            if (!hasFlatPattern)
            {
                cancellationToken.ThrowIfCancellationRequested();
                stage = "START_UNFOLD_TRANSACTION";
                transaction = _application.TransactionManager.StartTransaction(document, "Expert Export temporary flat pattern");
                transactionActive = true;
                stage = "FIND_BASE_FACE";
                var baseFace = FindBaseFace(definition);
                stage = "UNFOLD";
                if (baseFace is not null)
                {
                    definition.Unfold2(baseFace);
                }
                else
                {
                    AddInDiagnostics.WriteSource("DXF BASE FACE | fallback=Unfold");
                    definition.Unfold();
                }
                if (!Convert.ToBoolean(definition.HasFlatPattern) || definition.FlatPattern is null)
                    throw new InvalidOperationException("Inventor did not create a usable flat pattern.");
            }

            cancellationToken.ThrowIfCancellationRequested();
            stage = "GET_FLAT_PATTERN";
            flatPattern = definition.FlatPattern;
            stage = "GET_DATA_IO";
            dataIO = flatPattern.DataIO;
            var options = DxfExportOptions.Build(request.DxfVersion, request.OuterProfileLayer, request.InteriorProfilesLayer);
            AddInDiagnostics.WriteSource(
                $"DXF START | {request.FullName} | {finalPath} | model_state={request.ModelState} | outer_layer={request.OuterProfileLayer} | interior_layer={request.InteriorProfilesLayer}");
            // Inventor DataIO expects the destination file to exist. This matches the verified diagnostic
            // and the reference FlatPatternExporter implementation.
            stage = "CREATE_TEMP_DXF";
            using (IOFile.Create(tempPath))
            {
                // Inventor requires the destination file to exist before WriteDataToFile.
            }
            stage = "WRITE_DATA_TO_FILE";
            AddInDiagnostics.WriteSource($"DXF STAGE | {stage} | {request.FullName}");
            dataIO.WriteDataToFile(options, tempPath);
            ExportFileVerifier transactionVerifier = _verifier;
            ExportStagingPath transactionStaging = staging;
            DocumentLengthUnit? transactionLengthUnit = unitPlan.EffectiveUnit == DocumentLengthUnit.Unknown ? null : unitPlan.EffectiveUnit;
            Action<string> transactionLog = AddInDiagnostics.Write;
            Action<string> transactionStage = stageValue => stage = stageValue;
            Action<string> preserveFailedTemp = failedTempPath =>
            {
                // Keep invalid DXF output for diagnosis without ever reporting it as successful.
                var failedCopy = TemporaryFilePathFactory.CreatePath(LogNames.FailedDxfPrefix, ".dxf");
                try { IOFile.Copy(failedTempPath, failedCopy, true); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                { AddInDiagnostics.WriteSource("DXF failed-output preservation failed: " + ex.Message); }
            };
            var transactionResult = ExportFileTransaction.VerifyAndCommit(
                transactionVerifier, transactionStaging, ExportFormat.Dxf, cancellationToken, "DXF", transactionLengthUnit,
                transactionLog, transactionStage, preserveFailedTemp);
            if (!transactionResult.Success)
                return transactionResult;

            if (transactionActive && transaction is not null)
            {
                if (request.KeepFlatPattern)
                {
                    transaction.Commit();
                    transactionActive = false;
                }
                else
                {
                    transaction.Abort();
                    transactionActive = false;
                }
            }

            AddInDiagnostics.WriteSource("DXF PASS | " + finalPath);
            return ExportResult.Ok(finalPath);
        }
        catch (OperationCanceledException)
        {
            return ExportResult.Fail("E_USER_CANCEL", "DXF export was cancelled.");
        }
        catch (Exception ex)
        {
            var hresult = ex.HResult;
            AddInDiagnostics.WriteSource($"DXF FAIL | stage={stage} | hresult=0x{hresult:X8} | {request.FullName} | {ex}");
            if (ex is COMException &&
                (hresult == unchecked((int)0x80040154) || hresult == unchecked((int)0x80004005)))
            {
                throw new RetryableExportException(ex.Message, ex);
            }
            return ExportResult.Fail("E_DXF_EXPORT", ex.Message);
        }
        finally
        {
            if (transactionActive && transaction is not null)
            {
                try { transaction.Abort(); }
                catch (Exception ex) { AddInDiagnostics.WriteSource("DXF transaction abort failed: " + ex.Message); }
            }

            ExportFileTransaction.CleanupStagingPath(tempPath, "DXF", AddInDiagnostics.Write);

            InventorExportEngineSupport.ReleaseComObject(dataIO, "DataIO", "DXF");
            InventorExportEngineSupport.ReleaseComObject(flatPattern, "FlatPattern", "DXF");
            InventorExportEngineSupport.ReleaseComObject(definition, "ComponentDefinition", "DXF");
            InventorExportEngineSupport.RestoreModelState(document, modelStateChanged, modelStatePlan, previousModelStateName, "DXF");
            InventorExportEngineSupport.CloseDocument(document, openedByEngine, "DXF");
            InventorExportEngineSupport.RestoreActiveDocument(previousDocument, "DXF");
            InventorExportEngineSupport.ReleaseComObject(transaction, "Transaction", "DXF");
        }
    }

    private static dynamic? FindBaseFace(dynamic definition)
    {
        // SheetMetalComponentDefinition exposes ASideFace directly. It is the face Inventor uses
        // to define the A-side of the flat pattern and is the most reliable Unfold2 base face.
        var aSideStatus = GetComProperty(definition, "ASideFaceStatus");
        var aSideFace = GetComProperty(definition, "ASideFace");
        AddInDiagnostics.WriteSource($"DXF BASE FACE PROBE | a_side_status={aSideStatus} | a_face_null={aSideFace is null}");
        if (aSideFace is not null)
        {
            try { AddInDiagnostics.WriteSource($"DXF BASE FACE PROBE | a_face_surface={aSideFace.SurfaceType}"); }
            catch (Exception ex) when (ex is COMException or RuntimeBinderException or InvalidCastException)
            { AddInDiagnostics.WriteSource("DXF BASE FACE PROBE | a_face_surface=ERROR"); }
        }
        if (aSideFace is not null && IsPlanarFace(aSideFace))
        {
            AddInDiagnostics.WriteSource($"DXF BASE FACE | source=ASideFace | status={aSideStatus}");
            return aSideFace;
        }

        // SheetMetalComponentDefinition does not list SolidBodies in its interface, but the
        // underlying COM object also implements PartComponentDefinition. Use that interface to
        // reach the solid body and its planar faces.
        PartComponentDefinition? partDefinition = null;
        try { partDefinition = (PartComponentDefinition)definition; }
        catch (InvalidCastException) { }
        catch (COMException) { }
        AddInDiagnostics.WriteSource($"DXF BASE FACE PROBE | part_definition_cast={partDefinition is not null}");

        var solidBodies = partDefinition is not null ? GetComProperty(partDefinition, "SolidBodies") : null;
        var solidBodyCount = -1;
        try { if (solidBodies is not null) solidBodyCount = Convert.ToInt32(solidBodies.Count); } catch { }
        AddInDiagnostics.WriteSource($"DXF BASE FACE PROBE | solid_bodies={solidBodyCount}");
        if (solidBodies is not null)
        {
            foreach (dynamic body in solidBodies)
            {
                var faces = GetComProperty(body, "Faces");
                var faceCount = -1;
                try { if (faces is not null) faceCount = Convert.ToInt32(faces.Count); } catch { }
                AddInDiagnostics.WriteSource($"DXF BASE FACE PROBE | solid_body_faces={faceCount}");
                if (faces is null) continue;
                foreach (dynamic face in faces)
                {
                    if (IsPlanarFace(face))
                    {
                        AddInDiagnostics.WriteSource("DXF BASE FACE | source=SolidBodies");
                        return face;
                    }
                }
            }
        }

        // Last fallback for models that expose only surface bodies.
        var bodies = GetComProperty(definition, "SurfaceBodies");
        var bodyCount = -1;
        try { if (bodies is not null) bodyCount = Convert.ToInt32(bodies.Count); } catch { }
        AddInDiagnostics.WriteSource($"DXF BASE FACE PROBE | surface_bodies={bodyCount}");
        if (bodies is not null)
        {
            foreach (dynamic body in bodies)
            {
                var faces = GetComProperty(body, "Faces");
                var faceCount = -1;
                try { if (faces is not null) faceCount = Convert.ToInt32(faces.Count); } catch { }
                AddInDiagnostics.WriteSource($"DXF BASE FACE PROBE | body_faces={faceCount}");
                if (faces is null) continue;
                foreach (dynamic face in faces)
                {
                    if (IsPlanarFace(face))
                    {
                        AddInDiagnostics.WriteSource("DXF BASE FACE | source=SurfaceBodies");
                        return face;
                    }
                }
            }
        }
        return null;
    }

    private static bool IsPlanarFace(dynamic face)
    {
        try
        {
            return (SurfaceTypeEnum)face.SurfaceType == SurfaceTypeEnum.kPlaneSurface;
        }
        catch (Exception ex) when (ex is COMException or InvalidCastException or RuntimeBinderException)
        {
            // Ignore faces whose surface type is not exposed by this Inventor version.
            return false;
        }
    }

    private static dynamic? GetComProperty(dynamic instance, string name)
    {
        if (instance is null) return null;
        try
        {
            return instance.GetType().InvokeMember(name, BindingFlags.GetProperty, null, instance, null);
        }
        catch (Exception ex) when (ex is COMException or MissingMethodException or TargetInvocationException or RuntimeBinderException or InvalidOperationException)
        {
            return null;
        }
    }

}
