using InventorExport.Core;

namespace InventorExport.Engines;

/// <summary>Canonical application folder, log and export artifact names.</summary>
public static class LogNames
{
    public const string AppDataFolderName = ApplicationPaths.ProductFolderName;
    public const string ActivateLogFileName = "ExpertExport_Activate.log";
    public const string LocalAutomationLogFileName = "ExpertExport-local-automation.log";
    public const string FeedbackLogFileName = "ExpertExport_Feedback.log";
    public const string SupportLogFileName = "ExpertExport_Support.log";
    public const string CollectLogFileName = "ExpertExport_Collect.log";
    public const string ExportLogFileName = "ExpertExport_Export.log";
    public const string VerifyLogFileName = "ExpertExport_Verify.log";
    public const string SummaryLogFileName = "ExpertExport_Summary.log";
    public const string BomLogFileName = "ExpertExport_BOM.log";
    public const string LogSearchPattern = "ExpertExport*.log";
    public const string SettingsExportPrefix = "ExpertExport-Settings";
    public const string HistoryExportPrefix = "ExpertExport-History";
    public const string SummaryExportPrefix = "ExpertExport-Summary";
    public const string BomExportPrefix = "ExpertExport-BOM";
    public const string SupportPackagePrefix = "ExpertExport-Support";
    public const string FailedDxfPrefix = "ExpertExport_LastFailedDxf-";
    public const string FeedbackPackagePrefix = "ExpertExport-Feedback";
    public const string CrashReportPrefix = "ExpertExport-Crash";
}