using System;

namespace InventorExport.Engines;

public static class ExportCandidatePolicy
{
    public static ExportCandidate Validate(ExportCandidate candidate, ExportFormat? format = null)
    {
        if (candidate is null)
            throw new ArgumentNullException(nameof(candidate));

        if (string.IsNullOrWhiteSpace(candidate.FullPath))
        {
            candidate.Status = ExportCandidateStatus.Error;
            candidate.StatusReason = "A source document path is required.";
            return candidate;
        }

        if (candidate.Kind == InventorDocumentKind.Unknown)
        {
            candidate.Status = ExportCandidateStatus.Error;
            candidate.StatusReason = "The document type is unknown.";
            return candidate;
        }

        if (format.HasValue && !ExportFormatCapabilities.IsSupported(candidate.Kind, format.Value))
        {
            candidate.Status = ExportCandidateStatus.Error;
            candidate.StatusReason = ExportFormatCapabilities.GetUnsupportedReason(candidate.Kind, format.Value);
            return candidate;
        }

        if (candidate.Kind == InventorDocumentKind.Part && candidate.IsSheetMetal == false)
        {
            candidate.Status = ExportCandidateStatus.Warning;
            candidate.StatusReason = "The part is not sheet metal.";
            return candidate;
        }

        candidate.Status = ExportCandidateStatus.Ok;
        candidate.StatusReason = format.HasValue
            ? "The document type and export format are supported."
            : "The document type is supported.";
        return candidate;
    }
}
