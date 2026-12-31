using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace InventorExport.Core.Platform;

public enum InventorRibbonContext
{
    Unknown = 0,
    ZeroDoc = 1,
    Part = 2,
    Assembly = 3,
    Drawing = 4,
    Presentation = 5
}

public enum ExpertExportRibbonPanel
{
    Export = 0,
    Help = 1,
    Feedback = 2
}

public sealed class RibbonPanelDefinition
{
    public RibbonPanelDefinition(
        ExpertExportRibbonPanel kind,
        string displayName,
        string internalName,
        string keyTip,
        int order)
    {
        Kind = kind;
        DisplayName = displayName;
        InternalName = internalName;
        KeyTip = keyTip;
        Order = order;
    }

    public ExpertExportRibbonPanel Kind { get; }
    public string DisplayName { get; }
    public string InternalName { get; }
    public string KeyTip { get; }
    public int Order { get; }
}

public sealed class RibbonCommandDefinition
{
    public RibbonCommandDefinition(
        int id,
        string internalName,
        string displayName,
        string description,
        ExpertExportRibbonPanel panel,
        string keyTip,
        string shortcut,
        string iconResourceName,
        bool useLargeIcon,
        IReadOnlyList<InventorRibbonContext> supportedContexts)
    {
        Id = id;
        InternalName = internalName;
        DisplayName = displayName;
        Description = description;
        Panel = panel;
        KeyTip = keyTip;
        Shortcut = shortcut;
        IconResourceName = iconResourceName;
        UseLargeIcon = useLargeIcon;
        SupportedContexts = supportedContexts;
    }

    public int Id { get; }
    public string InternalName { get; }
    public string DisplayName { get; }
    public string Description { get; }
    public ExpertExportRibbonPanel Panel { get; }
    public string KeyTip { get; }
    public string Shortcut { get; }
    public string IconResourceName { get; }
    public bool UseLargeIcon { get; }
    public IReadOnlyList<InventorRibbonContext> SupportedContexts { get; }

    public bool Supports(InventorRibbonContext context) =>
        context != InventorRibbonContext.Unknown && SupportedContexts.Contains(context);

    public string GetToolTip(InventorRibbonContext context)
    {
        var contextText = context switch
        {
            InventorRibbonContext.Part => "active part",
            InventorRibbonContext.Assembly => "active assembly",
            InventorRibbonContext.Drawing => "active drawing",
            InventorRibbonContext.Presentation => "active presentation",
            InventorRibbonContext.ZeroDoc => "current Inventor session",
            _ => "current Inventor context"
        };

        var description = InternalName == RibbonCommandCatalog.QuickExportInternalName
            ? "Export the " + contextText + " by using the saved Expert Export settings."
            : Description;

        return string.IsNullOrWhiteSpace(Shortcut)
            ? description
            : description + " (" + Shortcut + ").";
    }
}

public static class RibbonCommandCatalog
{
    public const string TabInternalName = "ExpertExportTab";
    public const string TabDisplayName = "Expert Export";
    public const string TabKeyTip = "X";
    public const string TabClientId = "8F3C1A24-6B7E-4D19-9C0A-2E5F7B1D4A11";

    public const string SettingsInternalName = "ExpertExport_RunBtn";
    public const string QuickSettingsInternalName = "ExpertExport_QuickSettingsBtn";
    public const string QuickExportInternalName = "ExpertExport_QuickExportBtn";
    public const string HelpInternalName = "ExpertExport_HelpBtn";
    public const string SupportInternalName = "ExpertExport_SupportBtn";
    public const string FeedbackInternalName = "ExpertExport_FeedbackBtn";

    public const int SettingsCommandId = 28999;
    public const int QuickSettingsCommandId = 29004;
    public const int QuickExportCommandId = 29000;
    public const int HelpCommandId = 29001;
    public const int SupportCommandId = 29002;
    public const int FeedbackCommandId = 29003;

    private static readonly InventorRibbonContext[] DocumentContexts =
    {
        InventorRibbonContext.Part,
        InventorRibbonContext.Assembly,
        InventorRibbonContext.Drawing
    };

    private static readonly InventorRibbonContext[] AllContexts =
    {
        InventorRibbonContext.ZeroDoc,
        InventorRibbonContext.Part,
        InventorRibbonContext.Assembly,
        InventorRibbonContext.Drawing,
        InventorRibbonContext.Presentation
    };

    public static IReadOnlyList<RibbonPanelDefinition> Panels { get; } = new[]
    {
        new RibbonPanelDefinition(ExpertExportRibbonPanel.Export, "Export", "ExpertExport_ExportPanel", "E", 0),
        new RibbonPanelDefinition(ExpertExportRibbonPanel.Help, "Help", "ExpertExport_HelpPanel", "L", 1),
        new RibbonPanelDefinition(ExpertExportRibbonPanel.Feedback, "Feedback", "ExpertExport_FeedbackPanel", "F", 2)
    };

    public static IReadOnlyList<RibbonCommandDefinition> Commands { get; } = new[]
    {
        new RibbonCommandDefinition(
            QuickExportCommandId,
            QuickExportInternalName,
            "Quick Export",
            "Export the active document by using the saved Expert Export settings.",
            ExpertExportRibbonPanel.Export,
            "Q",
            "Ctrl+Alt+Shift+E",
            "InventorExport.AddIn.Ribbon.QuickExport.png",
            true,
            AllContexts),
        new RibbonCommandDefinition(
            SettingsCommandId,
            SettingsInternalName,
            "Expert Export",
            "Open Expert Export settings and batch export workspace.",
            ExpertExportRibbonPanel.Export,
            "O",
            "Ctrl+Alt+Shift+O",
            "InventorExport.AddIn.Ribbon.Settings.png",
            true,
            AllContexts),
        new RibbonCommandDefinition(
            QuickSettingsCommandId,
            QuickSettingsInternalName,
            "Quick Settings",
            "Open Quick Settings for the current Inventor session.",
            ExpertExportRibbonPanel.Export,
            "T",
            "Ctrl+Alt+Shift+T",
            "InventorExport.AddIn.Ribbon.QuickSettings.png",
            true,
            AllContexts),
        new RibbonCommandDefinition(
            HelpCommandId,
            HelpInternalName,
            "Help",
            "Open Expert Export documentation and keyboard shortcuts.",
            ExpertExportRibbonPanel.Help,
            "H",
            "Ctrl+Alt+Shift+H",
            "InventorExport.AddIn.Ribbon.Help.png",
            false,
            AllContexts),
        new RibbonCommandDefinition(
            SupportCommandId,
            SupportInternalName,
            "Support",
            "Create a local support bundle for diagnostics.",
            ExpertExportRibbonPanel.Help,
            "S",
            "Ctrl+Alt+Shift+S",
            "InventorExport.AddIn.Ribbon.Support.png",
            false,
            AllContexts),
        new RibbonCommandDefinition(
            FeedbackCommandId,
            FeedbackInternalName,
            "Feedback",
            "Send bugs, suggestions, praise or feature requests with optional screenshots.",
            ExpertExportRibbonPanel.Feedback,
            "B",
            "Ctrl+Alt+Shift+F",
            "InventorExport.AddIn.Ribbon.Feedback.png",
            false,
            AllContexts)
    };

    public static RibbonCommandDefinition Settings => Get(SettingsInternalName);
    public static RibbonCommandDefinition QuickSettings => Get(QuickSettingsInternalName);

    public static RibbonCommandDefinition QuickExport => Get(QuickExportInternalName);

    public static RibbonCommandDefinition Help => Get(HelpInternalName);

    public static RibbonCommandDefinition Support => Get(SupportInternalName);

    public static RibbonCommandDefinition Feedback => Get(FeedbackInternalName);

    public static IEnumerable<string> RibbonNames { get; } = new[]
    {
        "ZeroDoc",
        "Part",
        "Assembly",
        "Drawing",
        "Presentation"
    };

    public static RibbonPanelDefinition GetPanel(ExpertExportRibbonPanel panel) =>
        Panels.First(item => item.Kind == panel);

    public static RibbonCommandDefinition Get(string internalName) =>
        Commands.First(item => string.Equals(item.InternalName, internalName, StringComparison.OrdinalIgnoreCase));

    public static bool TryGet(string internalName, out RibbonCommandDefinition command)
    {
        command = Commands.FirstOrDefault(item =>
            string.Equals(item.InternalName, internalName, StringComparison.OrdinalIgnoreCase))!;
        return command is not null;
    }

    public static InventorRibbonContext ResolveContext(string ribbonInternalName) =>
        ribbonInternalName?.Trim().ToLowerInvariant() switch
        {
            "zerodoc" => InventorRibbonContext.ZeroDoc,
            "part" => InventorRibbonContext.Part,
            "assembly" => InventorRibbonContext.Assembly,
            "drawing" => InventorRibbonContext.Drawing,
            "presentation" => InventorRibbonContext.Presentation,
            _ => InventorRibbonContext.Unknown
        };

    public static string GetPanelInternalName(ExpertExportRibbonPanel panel, InventorRibbonContext context)
    {
        var safeContext = context == InventorRibbonContext.Unknown ? InventorRibbonContext.ZeroDoc : context;
        return GetPanel(panel).InternalName + "_" + safeContext;
    }

    public static IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        var ids = new HashSet<int>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var keyTips = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var shortcuts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var command in Commands)
        {
            if (!ids.Add(command.Id)) errors.Add("Duplicate command id: " + command.Id);
            if (!names.Add(command.InternalName)) errors.Add("Duplicate command name: " + command.InternalName);
            if (!keyTips.Add(command.KeyTip)) errors.Add("Duplicate KeyTip: " + command.KeyTip);
            if (!shortcuts.Add(command.Shortcut)) errors.Add("Duplicate shortcut: " + command.Shortcut);
            if (command.SupportedContexts.Count == 0) errors.Add("No supported contexts: " + command.InternalName);
            if (string.IsNullOrWhiteSpace(command.IconResourceName)) errors.Add("Missing icon: " + command.InternalName);
            if (!Regex.IsMatch(command.Shortcut, @"^(Ctrl|Alt|Shift)(\+(Ctrl|Alt|Shift))*\+[A-Z0-9]$", RegexOptions.CultureInvariant))
                errors.Add("Invalid shortcut: " + command.Shortcut);
        }

        if (Commands.Count(item => item.Panel == ExpertExportRibbonPanel.Export && item.UseLargeIcon) > 3)
            errors.Add("Export panel contains too many large buttons.");

        return errors;
    }
}
