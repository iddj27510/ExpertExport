using System;
using System.Threading;
using InventorExport.Core.Platform;
using InventorExport.Engines;

namespace InventorExport.AddIn;

/// <summary>Stops exports with known missing dependencies while keeping old Inventor fallbacks usable.</summary>
internal static class InventorDependencyGuard
{
    private static readonly TimeSpan ProbeRetryDelay = TimeSpan.FromMilliseconds(RuntimeLimits.DependencyProbeRetryDelayMilliseconds);

    public static bool Validate(dynamic document, string format, out string error)
    {
        var snapshot = InspectWithTransientRetry(document, format);

        if (!snapshot.RequiresAttention)
        {
            error = string.Empty;
            return true;
        }

        error = snapshot.HasMissingReferences == true
            ? "The source document has missing references. Resolve them in Inventor before export."
            : "One or more referenced documents could not be resolved. Resolve them in Inventor before export.";
        return false;
    }

    private static InventorDependencySnapshot InspectWithTransientRetry(dynamic document, string format)
    {
        InventorDependencySnapshot snapshot = null!;
        for (var attempt = 1; attempt <= RuntimeLimits.DependencyProbeMaxAttempts; attempt++)
        {
            snapshot = InventorDependencyInspector.Inspect((object)document);
            LogSnapshot(format, snapshot);

            if (snapshot.HasDependencySignal ||
                snapshot.HasMissingReferences == true ||
                snapshot.DescriptorMissingCount > 0 ||
                snapshot.UnresolvedReferenceCount > 0)
            {
                return snapshot;
            }

            if (attempt == RuntimeLimits.DependencyProbeMaxAttempts)
                return snapshot;

            AddInDiagnostics.WriteSource(
                $"DEPENDENCIES RETRY | format={format} | attempt={attempt + 1}/{RuntimeLimits.DependencyProbeMaxAttempts} | no dependency API signal");
            try
            {
                InventorDocumentUpdater.Update(
                    (object)document,
                    api => AddInDiagnostics.WriteSource($"DEPENDENCIES UPDATE | format={format} | api={api}"));
            }
            catch (Exception ex)
            {
                AddInDiagnostics.WriteSource(
                    $"DEPENDENCIES UPDATE WARNING | format={format} | {ex.GetType().Name}: {ex.Message}");
            }
            Thread.Sleep(ProbeRetryDelay);
        }

        return snapshot;
    }

    private static void LogSnapshot(string format, InventorDependencySnapshot snapshot)
    {
        AddInDiagnostics.WriteSource(
            $"DEPENDENCIES | format={format} | recursiveApi={snapshot.UsedRecursiveApi}" +
            $" | fallbackTraversal={snapshot.UsedFallbackTraversal}" +
            $" | descriptorApi={snapshot.UsedReferencedFileDescriptors}" +
            $" | referencedFilesApi={snapshot.UsedReferencedFiles}" +
            $" | documentDescriptorsApi={snapshot.UsedReferencedDocumentDescriptors}" +
            $" | descriptorReferences={snapshot.DescriptorReferenceCount}" +
            $" | descriptorMissing={snapshot.DescriptorMissingCount}" +
            $" | references={snapshot.ReferencedDocumentPaths.Count}" +
            $" | unresolved={snapshot.UnresolvedReferenceCount}" +
            $" | missingKnown={snapshot.MissingReferencesKnown}" +
            $" | missing={snapshot.HasMissingReferences}");
        foreach (var warning in snapshot.Warnings)
            AddInDiagnostics.WriteSource("DEPENDENCIES WARNING | " + warning);
    }
}
