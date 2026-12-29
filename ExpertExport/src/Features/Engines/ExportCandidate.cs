using System;
using System.Collections.Generic;

namespace InventorExport.Engines;

public enum ExportCandidateStatus
{
    Unknown,
    Ok,
    Warning,
    Error
}

public sealed class ExportCandidate
{
    public string FullPath { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public InventorDocumentKind Kind { get; set; } = InventorDocumentKind.Unknown;
    public bool? IsSheetMetal { get; set; }
    public ExportCandidateStatus Status { get; set; } = ExportCandidateStatus.Unknown;
    public string StatusReason { get; set; } = "Not validated.";
    public bool IsEligible => Status is ExportCandidateStatus.Ok or ExportCandidateStatus.Warning;
    public double ThicknessMm { get; set; }
    public double ThicknessValue { get; set; }
    public DocumentLengthUnit LengthUnit { get; set; } = DocumentLengthUnit.Unknown;
    public string ThicknessDisplay => DocumentUnits.Format(ThicknessValue, LengthUnit);
    public string ThicknessCanonicalDisplay => DocumentUnits.Format(ThicknessMm, DocumentLengthUnit.Millimeter);
    public string Material { get; set; } = string.Empty;
    public string ModelState { get; set; } = string.Empty;
    public int Qty { get; set; } = 1;

    public string ScopeRoot { get; set; } = string.Empty;

    public string OccurrencePath { get; set; } = string.Empty;

    public string OccurrenceName
    {
        get
        {
            if (string.IsNullOrEmpty(OccurrencePath))
                return string.Empty;
            var separator = OccurrencePath.LastIndexOf('/');
            return separator < 0 ? OccurrencePath : OccurrencePath.Substring(separator + 1);
        }
    }
    public string ParentAssemblyPath { get; set; } = string.Empty;
    public bool IsExternalReference { get; set; }
    public IDictionary<string, string> Properties { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    public IDictionary<string, string> CustomProperties { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public string SheetNumber { get; set; } = string.Empty;

    public string SheetName { get; set; } = string.Empty;
}
