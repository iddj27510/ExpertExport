using System;
using System.Collections.Generic;
using System.Linq;

namespace InventorExport.Core;

/// <summary>
/// Deterministic V1 capability catalog. FREE features are available to every user.
/// The single ProAutomation flag requires a valid local Pro licence. Planned and Later
/// capabilities stay in the master plan and are not exposed by the runtime catalog.
/// </summary>
public static class FeatureCatalog
{
    private static readonly FeatureDefinition[] Definitions =
    {
        new FeatureDefinition(Feature.Collect, Edition.Free, FeatureAvailability.Implemented, "Collect supported sheet-metal candidates."),
        new FeatureDefinition(Feature.SmartCollect, Edition.Free, FeatureAvailability.Implemented, "Collect from the active document with smart fallback."),
        new FeatureDefinition(Feature.FolderScan, Edition.Free, FeatureAvailability.Implemented, "Collect candidates from a folder."),
        new FeatureDefinition(Feature.PreFlight, Edition.Free, FeatureAvailability.Implemented, "Validate selected candidates before export."),
        new FeatureDefinition(Feature.DxfExport, Edition.Free, FeatureAvailability.Implemented, "Export selected candidates to DXF."),
        new FeatureDefinition(Feature.NamingPreview, Edition.Free, FeatureAvailability.Implemented, "Preview planned DXF filenames."),
        new FeatureDefinition(Feature.BatchFindReplace, Edition.Free, FeatureAvailability.Implemented, "Apply literal session-only batch text replacement."),
        new FeatureDefinition(Feature.Presets, Edition.Free, FeatureAvailability.Implemented, "Save, apply and delete export presets."),
        new FeatureDefinition(Feature.DxfVerify, Edition.Free, FeatureAvailability.Implemented, "Perform read-only DXF/STEP structural and geometric-sanity verification."),
        new FeatureDefinition(Feature.SessionSummary, Edition.Free, FeatureAvailability.Implemented, "Display, copy and save the session summary."),
        new FeatureDefinition(Feature.DeterministicCancel, Edition.Free, FeatureAvailability.Implemented, "Cancel batch export deterministically."),
        new FeatureDefinition(Feature.DxfLayers, Edition.Free, FeatureAvailability.Implemented, "Configure outer and interior DXF layers."),
        new FeatureDefinition(Feature.ModelStateRestore, Edition.Free, FeatureAvailability.Implemented, "Restore Inventor model state after export."),
        new FeatureDefinition(Feature.Onboarding, Edition.Free, FeatureAvailability.Implemented, "First-run onboarding."),
        new FeatureDefinition(Feature.AutomaticLanguage, Edition.Free, FeatureAvailability.Implemented, "Select language automatically from Windows UI culture."),
        new FeatureDefinition(Feature.Accessibility, Edition.Free, FeatureAvailability.Implemented, "Accessibility names and keyboard support."),
        new FeatureDefinition(Feature.HighContrast, Edition.Free, FeatureAvailability.Implemented, "High-contrast support."),
        new FeatureDefinition(Feature.DpiSupport, Edition.Free, FeatureAvailability.Implemented, "DPI-aware layout and manifest support."),
        new FeatureDefinition(Feature.LocalDiagnostics, Edition.Free, FeatureAvailability.Implemented, "Local diagnostic logs."),
        new FeatureDefinition(Feature.SupportBundle, Edition.Free, FeatureAvailability.Implemented, "User-initiated local support bundle."),
        new FeatureDefinition(Feature.PrivacyControls, Edition.Free, FeatureAvailability.Implemented, "Local privacy controls for support and feedback."),
        new FeatureDefinition(Feature.SessionHistory, Edition.Free, FeatureAvailability.Implemented, "Local session history."),
        new FeatureDefinition(Feature.ProAutomation, Edition.Paid, FeatureAvailability.Implemented, "Persistent queue, CLI submit/status/cancel and ZIP delivery.")
    };

    public static IReadOnlyList<FeatureDefinition> All { get; } = Array.AsReadOnly(Definitions);

    public static FeatureDefinition? Find(Feature feature)
    {
        return Definitions.FirstOrDefault(definition => definition.Feature == feature);
    }
}
