using System;
using System.IO;
using System.Runtime.InteropServices;
using InventorExport.Core.Platform;
using InventorExport.Engines;
using IOFile = System.IO.File;

namespace InventorExport.AddIn;

/// <summary>Shared request, document-lifetime and COM-release operations for Inventor export engines.</summary>
internal static class InventorExportEngineSupport
{
    public static ExportResult? ValidateBasicRequest(ExportRequest? request, ExportFormat format, string formatName)
    {
        if (request is null)
            return ExportResult.Fail("E_ARGUMENT", "Export request is required.");
        if (request.Format != format)
            return ExportResult.Fail("E_FORMAT", $"This engine supports {formatName} only.");
        if (string.IsNullOrWhiteSpace(request.FullName) || !IOFile.Exists(request.FullName))
            return ExportResult.Fail("E_SOURCE_MISSING", "Source document does not exist.");
        if (string.IsNullOrWhiteSpace(request.OutputPath) || string.IsNullOrWhiteSpace(request.OutputFolder))
            return ExportResult.Fail("E_OUTPUT_PATH", "An output folder and a path reserved by OutputPathPlanner are required.");
        if (!ExportFormatCapabilities.IsSupported(request.FullName, format))
            return ExportResult.Fail("E_FORMAT", ExportFormatCapabilities.GetUnsupportedReason(request.FullName, format));
        return null;
    }

    public static dynamic? FindOpenDocument(dynamic application, string fullPath)
    {
        dynamic documents = application.Documents;
        foreach (dynamic document in documents)
        {
            if (string.Equals(Convert.ToString(document.FullFileName), fullPath, StringComparison.OrdinalIgnoreCase))
                return document;
        }

        return null;
    }

    public static dynamic? OpenAndActivateDocument(
        dynamic application,
        string fullPath,
        string formatName,
        bool writeDetailedStages,
        out dynamic? previousDocument,
        out bool openedByEngine,
        ref string stage)
    {
        previousDocument = null;
        openedByEngine = false;
        stage = "ACTIVE_DOCUMENT";
        previousDocument = application.ActiveDocument;
        stage = "FIND_OPEN_DOCUMENT";
        var document = FindOpenDocument(application, fullPath);
        if (document is null)
        {
            stage = "OPEN_DOCUMENT";
            if (writeDetailedStages)
                AddInDiagnostics.WriteSource($"{formatName} STAGE | {stage} | {fullPath}");
            // Inventor 2027 fails Document.Activate() with 0x80004005 when the document was opened invisible.
            // Open visibly so the subsequent Activate() and DataIO calls are valid.
            document = application.Documents.Open(fullPath, true);
            openedByEngine = true;
        }

        if (document is null)
            return null;

        stage = "ACTIVATE_DOCUMENT";
        try
        {
            document.Activate();
        }
        catch (COMException ex) when (ex.HResult == unchecked((int)0x80004005))
        {
            if (!openedByEngine)
            {
                AddInDiagnostics.WriteSource($"{formatName} ACTIVATE SKIPPED | existing open document | {fullPath}");
            }
            else
            {
                stage = "REOPEN_DOCUMENT_VISIBLE";
                if (writeDetailedStages)
                    AddInDiagnostics.WriteSource($"{formatName} VISIBLE REOPEN | {fullPath}");

                // Inventor 2027 does not expose Document.Visible on the COM object.
                // An invisible document must be closed and opened visibly before activation.
                DocumentReopenSafety.EnsureSafeToReopen(() => (bool)document.Modified, formatName);

                document.Close(false);
                document = application.Documents.Open(fullPath, true);
                openedByEngine = true;
                document.Activate();
            }
        }

        return document;
    }

    public static void ActivateModelState(dynamic document, string modelStateName, string formatName)
    {
        dynamic definition = document.ComponentDefinition;
        dynamic? modelStates = null;
        dynamic? target = null;
        try
        {
            modelStates = definition.ModelStates;
            foreach (dynamic state in modelStates)
            {
                if (!string.Equals(Convert.ToString(state.Name), modelStateName, StringComparison.OrdinalIgnoreCase))
                    continue;
                target = state;
                break;
            }

            if (target is null)
                throw new InvalidOperationException($"Inventor model state was not found: {modelStateName}");

            target.Activate();
            try
            {
                InventorDocumentUpdater.Update((object)document, message => AddInDiagnostics.WriteSource(formatName + " " + message));
            }
            catch (Exception ex)
            {
                AddInDiagnostics.WriteSource($"{formatName} model state update failed: " + ex.Message);
            }

            var activeName = Convert.ToString(document.ModelStateName) ?? string.Empty;
            if (!string.Equals(activeName, modelStateName, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"Inventor did not activate model state '{modelStateName}'. Active model state is '{activeName}'.");
        }
        finally
        {
            ReleaseComObject(target, "ModelState", formatName);
            ReleaseComObject(modelStates, "ModelStates", formatName);
            ReleaseComObject(definition, "ModelState ComponentDefinition", formatName);
        }
    }

    public static void RestoreModelState(
        dynamic? document,
        bool modelStateChanged,
        ModelStatePlan? modelStatePlan,
        string previousModelStateName,
        string formatName)
    {
        if (!modelStateChanged || modelStatePlan?.RequiresRestore != true || document is null)
            return;

        try
        {
            ActivateModelState(document, previousModelStateName, formatName);
            AddInDiagnostics.WriteSource($"{formatName} MODEL STATE RESTORE | state={previousModelStateName}");
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource($"{formatName} MODEL STATE RESTORE FAIL | state={previousModelStateName} | {ex.Message}");
        }
    }

    public static void CloseDocument(dynamic? document, bool openedByEngine, string formatName)
    {
        try
        {
            if (openedByEngine && document is not null)
                document.Close(false);
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource($"{formatName} document close failed: " + ex.Message);
        }
        finally
        {
            ReleaseComObject(document, "Document", formatName);
        }
    }

    public static void RestoreActiveDocument(dynamic? previousDocument, string formatName)
    {
        try
        {
            if (previousDocument is not null)
                previousDocument.Activate();
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource($"{formatName} active-document restore failed: " + ex.Message);
        }
        finally
        {
            ReleaseComObject(previousDocument, "PreviousDocument", formatName);
        }
    }

    public static void ReleaseComObject(object? value, string label, string formatName)
    {
        if (value is null || !Marshal.IsComObject(value))
            return;
        try
        {
            Marshal.ReleaseComObject(value);
        }
        catch (Exception ex)
        {
            AddInDiagnostics.WriteSource($"{formatName} COM release failed | {label} | {ex.Message}");
        }
    }
}
