using System;
using System.Collections.Generic;

namespace InventorExport.Engines;

public sealed class SmartSourceDecision
{
    public SourceMode SourceMode { get; set; } = SourceMode.None;
    public string DocumentPath { get; set; } = string.Empty;
    public string FolderPath { get; set; } = string.Empty;
    public string ReasonCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool UsedRecentFolder { get; set; }
    public IReadOnlyList<OpenDocumentSnapshot> EligibleDocuments { get; set; } = Array.Empty<OpenDocumentSnapshot>();
    public bool FolderFallbackAvailable { get; set; }
}