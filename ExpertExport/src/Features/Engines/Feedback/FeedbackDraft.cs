namespace InventorExport.Engines.Feedback;

public sealed class FeedbackDraft
{
    public FeedbackCategory Category { get; set; } = FeedbackCategory.Bug;
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StepsToReproduce { get; set; } = string.Empty;
    public string ExpectedBehavior { get; set; } = string.Empty;
    public string ActualBehavior { get; set; } = string.Empty;
    public FeedbackSeverity Severity { get; set; } = FeedbackSeverity.Medium;
    public string OptionalEmail { get; set; } = string.Empty;
    public bool OptionalContactConsent { get; set; }
    public bool IncludeDiagnostics { get; set; }
    public bool PrivacyConsent { get; set; }
    public string DiagnosticsText { get; set; } = string.Empty;
    public ExportErrorCategory? ExportErrorCategory { get; set; }
    public ExportRecoveryAction? ExportRecoveryAction { get; set; }
    public int ExportAttempts { get; set; }
    public bool ExportRolledBack { get; set; }
}