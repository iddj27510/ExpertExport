using InventorExport.UI.Localization;

namespace InventorExport.UI;

/// <summary>
/// Resource-backed design-time keys for XAML. Runtime language changes are applied
/// by <see cref="LocalizationService"/> to the loaded visual tree.
/// </summary>
public static class UiText
{
    public static string Apply => LocalizationService.Translate("Apply");
    public static string Delete => LocalizationService.Translate("Delete");
    public static string Refresh => LocalizationService.Translate("Refresh");
    public static string RetryFailed => LocalizationService.Translate("Retry failed exports");
    public static string SkipFailed => LocalizationService.Translate("Skip failed exports");
    public static string Pause => LocalizationService.Translate("Pause");
    public static string Resume => LocalizationService.Translate("Resume");
    public static string Copy => LocalizationService.Translate("Copy");
    public static string SaveTxt => LocalizationService.Translate("Save as TXT");
    public static string Close => LocalizationService.Translate("Close");
    public static string Cancel => LocalizationService.Translate("Cancel");
    public static string PreviewCancelled => LocalizationService.Translate("Preview cancelled.");
    public static string About => LocalizationService.Translate("About");
    public static string Format => LocalizationService.Translate("Format");
    public static string Name => LocalizationService.Translate("Name");
    public static string Material => LocalizationService.Translate("Material");
    public static string Thickness => LocalizationService.Translate("Thickness");
    public static string ThicknessMm => LocalizationService.Translate("Thickness (mm)");
    public static string CanonicalMm => LocalizationService.Translate("Canonical (mm)");
    public static string Path => LocalizationService.Translate("Path");
    public static string Subject => LocalizationService.Translate("Subject");
    public static string Recurrence => LocalizationService.Translate("Recurrence");
    public static string DxfVersion => LocalizationService.Translate("DXF version");
    public static string Subfolders => LocalizationService.Translate("Include subfolders");
    public static string IncludeSubfolders => LocalizationService.Translate("Include subfolders");
    public static string QuickStart => LocalizationService.Translate("Quick Start");
    public static string KeyboardShortcuts => LocalizationService.Translate("Keyboard Shortcuts");
    public static string Troubleshooting => LocalizationService.Translate("Troubleshooting");
    public static string OpenOutputFolder => LocalizationService.Translate("Open Output Folder");
    public static string OpenLogsFolder => LocalizationService.Translate("Open Logs Folder");
    public static string DiagnosticsSys => LocalizationService.Translate("System Diagnostics");
    public static string OpenExportOutputFolder => LocalizationService.Translate("Open export output folder");
    public static string OpenExpertExportLogsFolder => LocalizationService.Translate("Open Expert Export logs folder");
    public static string OpenAbout => LocalizationService.Translate("Open About");
    public static string MinimumCanonicalThicknessTooltip => LocalizationService.Translate("Minimum thickness in millimetres");
    public static string MaximumCanonicalThicknessTooltip => LocalizationService.Translate("Maximum thickness in millimetres");
    public static string ShowCanonicalThicknessColumnTooltip => LocalizationService.Translate("Show canonical thickness column");
    public static string Language => LocalizationService.Translate("Language");
    public static string ActiveProject => LocalizationService.Translate("Active Project");
    public static string ActiveInventorProjectHeading => LocalizationService.Translate("ACTIVE INVENTOR PROJECT");
    public static string Project => LocalizationService.Translate("Project");
    public static string ProjectFile => LocalizationService.Translate("Project file");
    public static string Workspace => LocalizationService.Translate("Workspace");
    public static string ProjectPaths => LocalizationService.Translate("Project paths");
    public static string IncludeProjectLibraries => LocalizationService.Translate("Include project library/workgroup paths");
    public static string RefreshProject => LocalizationService.Translate("Refresh project");
    public static string ActiveInventorProjectInformation => LocalizationService.Translate("Active Inventor project information");
    public static string ActiveInventorProjectStatus => LocalizationService.Translate("Active Inventor project status");
    public static string IncludeProjectLibrariesAccessible => LocalizationService.Translate("Include project library and workgroup paths");
    public static string RefreshProjectAccessible => LocalizationService.Translate("Refresh active Inventor project information");

    public static string Support => LocalizationService.Translate("Support");
    public static string Occurrence => LocalizationService.Translate("Occurrence");
    public static string StepsToReproduce => LocalizationService.Translate("Steps to reproduce");
    public static string Remove => LocalizationService.Translate("Remove");
    public static string CreateZip => LocalizationService.Translate("Create ZIP");
    public static string CrashReportTitle => LocalizationService.Translate("Expert Export - Crash / Error Report");
    public static string CrashReportHeading => LocalizationService.Translate("Crash / Error Report");
    public static string CrashReportNotice => LocalizationService.Translate("Local only. This report contains coarse technical context and no document content, paths, names or exception text. Nothing is uploaded automatically.");
    public static string Continue => LocalizationService.Translate("Continue");
    public static string CopyReport => LocalizationService.Translate("Copy Report");
    public static string CloseApplication => LocalizationService.Translate("Close Application");
    public static string AddScreenshot => LocalizationService.Translate("Add Screenshot");
    public static string RemoveScreenshot => LocalizationService.Translate("Remove Screenshot");
    public static string Screenshot => LocalizationService.Translate("Screenshot");
    public static string ScreenshotNotice => LocalizationService.Translate("A screenshot is optional and is captured only after you press Add Screenshot. Review it before sharing.");
    public static string LocalReport => LocalizationService.Translate("Local report");

    public static string ActualBehavior => LocalizationService.Translate("Actual Behavior");
    public static string ExpectedBehavior => LocalizationService.Translate("Expected Behavior");
}
