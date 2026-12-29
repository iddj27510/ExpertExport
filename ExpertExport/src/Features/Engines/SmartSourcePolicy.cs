using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace InventorExport.Engines;

public static class SmartSourcePolicy
{
    public static SmartSourceDecision Decide(
        InventorDocumentState state,
        string? configuredFolder,
        IEnumerable<string>? recentFolders,
        Func<string, bool>? directoryExists = null)
    {
        if (state is null) throw new ArgumentNullException(nameof(state));
        var exists = directoryExists ?? Directory.Exists;
        var documents = state.Documents;
        var active = documents.FirstOrDefault(document => document.IsActive);
        var eligible = documents.Where(document => document.Kind is InventorDocumentKind.Part or InventorDocumentKind.Assembly).ToList();
        var configured = (configuredFolder ?? string.Empty).Trim().Trim('"');
        var configuredAvailable = configured.Length > 0 && exists(configured);

        if (active is not null && active.Kind is InventorDocumentKind.Part or InventorDocumentKind.Assembly)
        {
            if (!active.IsSaved)
                return None("ACTIVE_DOCUMENT_UNSAVED", "The active document is unsaved. Save it before Smart Collect can export it.");
            return new SmartSourceDecision
            {
                SourceMode = SourceMode.ActiveDocument,
                DocumentPath = active.FullPath,
                ReasonCode = active.Kind == InventorDocumentKind.Part ? "ACTIVE_PART" : "ACTIVE_ASSEMBLY",
                Message = active.Kind == InventorDocumentKind.Part
                    ? "Smart: using the active part document."
                    : "Smart: using the active assembly document."
            };
        }

        if (eligible.Count == 1)
        {
            var sole = eligible[0];
            if (!sole.IsSaved)
                return None("SOLE_DOCUMENT_UNSAVED", "The only eligible document is unsaved. Save it before Smart Collect can export it.");
            return new SmartSourceDecision
            {
                SourceMode = SourceMode.ActiveDocument,
                DocumentPath = sole.FullPath,
                ReasonCode = active is null ? "SOLE_ELIGIBLE_DOCUMENT" : "SOLE_ELIGIBLE_WITH_UNSUPPORTED_ACTIVE",
                Message = active is null
                    ? "Smart: no document is active; using the only open eligible document."
                    : "Smart: the active document is not a flat-pattern source; using the only open eligible document."
            };
        }

        if (eligible.Count > 1)
        {
            return new SmartSourceDecision
            {
                SourceMode = SourceMode.None,
                ReasonCode = "AMBIGUOUS_OPEN_DOCUMENTS",
                Message = active is null
                    ? "Smart: multiple eligible documents are open and none is active. Choose a document or activate a part/assembly."
                    : "Smart: the active document is not a flat-pattern source and multiple eligible documents are open. Choose a document or activate a part/assembly.",
                EligibleDocuments = eligible.ToArray(),
                FolderPath = configuredAvailable ? configured : string.Empty,
                FolderFallbackAvailable = configuredAvailable
            };
        }

        if (configuredAvailable)
            return new SmartSourceDecision
            {
                SourceMode = SourceMode.FolderScan,
                FolderPath = configured,
                ReasonCode = "CONFIGURED_FOLDER_FALLBACK",
                Message = "Smart: no eligible document is open; using the configured source folder."
            };

        foreach (var recent in recentFolders ?? Array.Empty<string>())
        {
            var candidate = (recent ?? string.Empty).Trim().Trim('"');
            if (candidate.Length == 0 || !exists(candidate)) continue;
            return new SmartSourceDecision
            {
                SourceMode = SourceMode.FolderScan,
                FolderPath = candidate,
                ReasonCode = "RECENT_FOLDER_FALLBACK",
                UsedRecentFolder = true,
                Message = "Smart: no eligible document or configured folder is available; using the most recent valid folder."
            };
        }

        return None(
            "NO_SOURCE_AVAILABLE",
            "Smart: no eligible document is open and no valid source folder is available. Open a part/assembly or choose a folder.");
    }

    private static SmartSourceDecision None(string code, string message) => new()
    {
        SourceMode = SourceMode.None,
        ReasonCode = code,
        Message = message
    };
}