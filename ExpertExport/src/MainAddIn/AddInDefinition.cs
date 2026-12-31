using InventorExport.Core.Platform;
using InventorExport.Engines;

namespace InventorExport.AddIn;

internal static class AddInDefinition
{
    public const string DisplayName = ProductInfo.DisplayName;
    public const string CommandInternalName = RibbonCommandCatalog.SettingsInternalName;
    public const string QuickSettingsCommandInternalName = RibbonCommandCatalog.QuickSettingsInternalName;
    public const string QuickExportCommandInternalName = RibbonCommandCatalog.QuickExportInternalName;
    public const string HelpCommandInternalName = RibbonCommandCatalog.HelpInternalName;
    public const string SupportCommandInternalName = RibbonCommandCatalog.SupportInternalName;
    public const string FeedbackCommandInternalName = RibbonCommandCatalog.FeedbackInternalName;
    public const int SettingsCommandId = RibbonCommandCatalog.SettingsCommandId;
    public const int QuickSettingsCommandId = RibbonCommandCatalog.QuickSettingsCommandId;
    public const int QuickExportCommandId = RibbonCommandCatalog.QuickExportCommandId;
    public const int HelpCommandId = RibbonCommandCatalog.HelpCommandId;
    public const int SupportCommandId = RibbonCommandCatalog.SupportCommandId;
    public const int FeedbackCommandId = RibbonCommandCatalog.FeedbackCommandId;
    public const string TabInternalName = RibbonCommandCatalog.TabInternalName;
    public const string PanelInternalName = "ExpertExport_ExportPanel";
    public const string Version = "0.10.1";
}
