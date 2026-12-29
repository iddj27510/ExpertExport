using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using Inventor;
using InventorExport.Core.Platform;
using Application = Inventor.Application;

namespace InventorExport.AddIn;

/// <summary>Builds the standard Expert Export ribbon by using the newest API available at runtime.</summary>
internal sealed class RibbonBuilder : IDisposable
{
    private static readonly string[] LegacyStaleSuffixes = { "_v2" };
    private readonly ApplicationAddInSite _site;
    private readonly Application _application;
    private readonly RibbonCommandDefinition _commandDefinition;
    private readonly Action _execute;
    private readonly InventorCapabilities _capabilities;
    private readonly List<(object Control, EventInfo Event, Delegate Handler)> _legacyEvents = new();
    private readonly List<object> _ribbonControls = new();
    private readonly object _sync = new();
    private ButtonDefinition? _button;
    private Command? _command;
    private UserInputEvents? _userInputEvents;
    private long _lastExecutionTimestamp;

    public RibbonBuilder(
        ApplicationAddInSite site,
        RibbonCommandDefinition commandDefinition,
        Action execute,
        InventorCapabilities? capabilities = null)
    {
        InventorThreadGuard.Assert();
        _site = site ?? throw new ArgumentNullException(nameof(site));
        _application = site.Application;
        _commandDefinition = commandDefinition ?? throw new ArgumentNullException(nameof(commandDefinition));
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _capabilities = capabilities ?? InventorCapabilities.ForVersion(InventorVersionInfo.Parse());
    }

    public int CommandId { get; private set; }

    public void Build()
    {
        InventorThreadGuard.Assert();
        var validationErrors = RibbonCommandCatalog.Validate();
        if (validationErrors.Count > 0)
            throw new InvalidOperationException(string.Join(System.Environment.NewLine, validationErrors));

        _command = CreateCommand();
        var definitions = (ControlDefinitions)_application.CommandManager.ControlDefinitions;
        RemoveStaleDefinitions(definitions);
        _button = FindOrCreateButton(definitions);
        CommandId = _command?.Id ?? _button.Id;
        UpdateModernCommand();

        _userInputEvents = _application.CommandManager.UserInputEvents;
        _userInputEvents.OnActivateCommand += OnActivateCommand;
        if (_command is null)
            SubscribeLegacyEvent(_button);

        foreach (var ribbonName in RibbonCommandCatalog.RibbonNames)
        {
            RemoveLegacyPanelIfOwned(ribbonName);
            AddToRibbon(ribbonName, _button);
        }

        AddInDiagnostics.WriteSource(
            "Ribbon: command=" + _commandDefinition.InternalName +
            "; id=" + CommandId +
            "; shortcut=" + _commandDefinition.Shortcut +
            "; icon=" + _commandDefinition.IconResourceName);
    }

    public bool Execute(int commandId)
    {
        if (commandId != CommandId)
            return false;
        ExecuteOnce();
        return true;
    }

    public void Dispose()
    {
        foreach (var item in _legacyEvents)
        {
            try { item.Event.RemoveEventHandler(item.Control, item.Handler); }
            catch (COMException) { }
            catch (ArgumentException) { }
        }
        _legacyEvents.Clear();

        if (_userInputEvents is not null)
            _userInputEvents.OnActivateCommand -= OnActivateCommand;
        _userInputEvents = null;

        foreach (var control in _ribbonControls.AsEnumerable().Reverse())
        {
            try { control.GetType().GetMethod("Delete", Type.EmptyTypes)?.Invoke(control, null); }
            catch (TargetInvocationException ex) when (ex.InnerException is COMException or ArgumentException) { }
        }
        _ribbonControls.Clear();

        TryDelete(_command);
        TryDelete(_button);
        _command = null;
        _button = null;
    }

    private Command? CreateCommand()
    {
        if (!_capabilities.ModernCommandApi)
            return null;

        var method = typeof(ApplicationAddInSite).GetMethods()
            .FirstOrDefault(item => item.Name == "CreateCommand" && item.GetParameters().Length == 3);
        if (method is null)
            return null;

        return (Command?)InvokeNamed(method, _site, new Dictionary<string, object?>
        {
            ["CommandName"] = AddInDefinition.DisplayName + " - " + _commandDefinition.DisplayName,
            ["CommandID"] = _commandDefinition.Id,
            ["InstallInTools"] = false
        });
    }

    private ButtonDefinition FindOrCreateButton(ControlDefinitions definitions)
    {
        var existing = FindDefinition(definitions, _commandDefinition.InternalName);
        if (existing is ButtonDefinition button)
        {
            UpdateButtonDefinition(button);
            return button;
        }

        var method = typeof(ControlDefinitions).GetMethods()
            .Where(item => item.Name == "AddButtonDefinition")
            .OrderByDescending(item => item.GetParameters().Length)
            .FirstOrDefault() ?? throw new PlatformNotSupportedException("AddButtonDefinition is unavailable.");

        var result = InvokeNamed(method, definitions, new Dictionary<string, object?>
        {
            ["DisplayName"] = _commandDefinition.DisplayName,
            ["InternalName"] = _commandDefinition.InternalName,
            ["Classification"] = CommandTypesEnum.kNonShapeEditCmdType,
            ["ClientId"] = AddInGuid.Value,
            ["DescriptionText"] = _commandDefinition.Description,
            ["ToolTipText"] = _commandDefinition.GetToolTip(InventorRibbonContext.Part),
            ["ButtonDisplay"] = ButtonDisplayEnum.kAlwaysDisplayText
        });

        var created = result as ButtonDefinition
            ?? throw new InvalidOperationException("Inventor did not create the button definition.");
        UpdateButtonDefinition(created);
        return created;
    }

    private void UpdateButtonDefinition(ButtonDefinition button)
    {
        TrySetProperty("DescriptionText", () => button.DescriptionText = _commandDefinition.Description);
        TrySetProperty("ToolTipText", () => button.ToolTipText = _commandDefinition.GetToolTip(InventorRibbonContext.Part));
        TrySetProperty("OverrideShortcut", () => button.OverrideShortcut = _commandDefinition.Shortcut);

        var standardIcon = LoadIcon(_commandDefinition.IconResourceName, 16);
        if (standardIcon is not null)
            TrySetProperty("StandardIcon", () => SetIconProperty(button, "StandardIcon", standardIcon));

        var largeIcon = LoadIcon(_commandDefinition.IconResourceName, 32);
        if (largeIcon is not null)
            TrySetProperty("LargeIcon", () => SetIconProperty(button, "LargeIcon", largeIcon));
    }

    private static void SetIconProperty(ButtonDefinition button, string propertyName, object icon)
    {
        // The native OleCreatePictureIndirect result is a real stdole.IPictureDisp.
        // Assign it through the typed Inventor property so COM marshaling is deterministic.
        var picture = (stdole.IPictureDisp)icon;
        object? readBack;
        if (string.Equals(propertyName, "StandardIcon", StringComparison.OrdinalIgnoreCase))
        {
            button.StandardIcon = picture;
            readBack = button.StandardIcon;
        }
        else if (string.Equals(propertyName, "LargeIcon", StringComparison.OrdinalIgnoreCase))
        {
            button.LargeIcon = picture;
            readBack = button.LargeIcon;
        }
        else
        {
            throw new ArgumentException("Unsupported icon property: " + propertyName, nameof(propertyName));
        }

        AddInDiagnostics.WriteSource(
            $"Ribbon icon assigned: {propertyName}; type={picture.Type}; width={picture.Width}; height={picture.Height}; readback={readBack is not null}");
    }

    private void UpdateModernCommand()
    {
        if (_command is null)
            return;
        TrySetProperty("Command.Caption", () => _command.Caption = _commandDefinition.DisplayName);
        TrySetProperty("Command.DescriptionText", () => _command.DescriptionText = _commandDefinition.Description);
        TrySetProperty("Command.ToolTipText", () => _command.ToolTipText = _commandDefinition.GetToolTip(InventorRibbonContext.Part));
        TrySetProperty("Command.Enabled", () => _command.Enabled = true);
        TrySetProperty("Command.Visible", () => _command.Visible = true);
    }

    private void AddToRibbon(string ribbonName, ButtonDefinition button)
    {
        var context = RibbonCommandCatalog.ResolveContext(ribbonName);
        if (!_commandDefinition.Supports(context))
            return;

        var ribbon = FindRibbon(ribbonName);
        if (ribbon is null)
            return;

        var tab = FindOrCreateTab(ribbon);
        var panelDefinition = RibbonCommandCatalog.GetPanel(_commandDefinition.Panel);
        var panelInternalName = RibbonCommandCatalog.GetPanelInternalName(panelDefinition.Kind, context);
        var panel = FindOrCreatePanel(tab, panelDefinition, panelInternalName, context);
        var controls = panel.CommandControls;
        var existingControl = FindControl(controls, _commandDefinition.InternalName);
        if (existingControl is not null)
        {
            UpdateControl(existingControl);
            _ribbonControls.Add(existingControl);
            return;
        }

        var targetPanel = RibbonCommandCatalog.Panels
            .Where(item => item.Order < panelDefinition.Order)
            .OrderByDescending(item => item.Order)
            .Select(item => RibbonCommandCatalog.GetPanelInternalName(item.Kind, context))
            .FirstOrDefault(name => FindPanel(tab.RibbonPanels, name) is not null)
            ?? string.Empty;

        var method = typeof(CommandControls).GetMethods()
            .Where(item => item.Name == "AddButton")
            .OrderByDescending(item => item.GetParameters().Length)
            .FirstOrDefault() ?? throw new PlatformNotSupportedException("AddButton is unavailable.");
        var control = (CommandControl)(InvokeNamed(method, controls, new Dictionary<string, object?>
        {
            ["ButtonDefinition"] = button,
            ["UseLargeIcon"] = _commandDefinition.UseLargeIcon,
            ["ShowText"] = true,
            ["TargetControlInternalName"] = string.Empty,
            ["InsertBeforeTargetControl"] = false
        }) ?? throw new InvalidOperationException("Inventor did not create the ribbon button."));

        UpdateControl(control);
        _ribbonControls.Add(control);

        // Keep panel order deterministic even when commands are activated in a different order.
        if (!string.IsNullOrWhiteSpace(targetPanel))
            panel.Reposition(targetPanel, false);
    }

    private RibbonTab FindOrCreateTab(Ribbon ribbon)
    {
        var tabs = ribbon.RibbonTabs;
        var existing = FindTab(tabs, RibbonCommandCatalog.TabInternalName);
        if (existing is not null)
            return existing;

        var method = typeof(RibbonTabs).GetMethods()
            .Where(item => item.Name == "Add")
            .OrderByDescending(item => item.GetParameters().Length)
            .FirstOrDefault() ?? throw new PlatformNotSupportedException("RibbonTabs.Add is unavailable.");
        var tab = (RibbonTab)(InvokeNamed(method, tabs, new Dictionary<string, object?>
        {
            ["DisplayName"] = RibbonCommandCatalog.TabDisplayName,
            ["InternalName"] = RibbonCommandCatalog.TabInternalName,
            ["ClientId"] = RibbonCommandCatalog.TabClientId,
            ["TargetTabInternalName"] = string.Empty,
            ["InsertBeforeTargetTab"] = false,
            ["Contextual"] = false
        }) ?? throw new InvalidOperationException("Inventor did not create the ribbon tab."));

        TrySetProperty("Tab.KeyTip", () => tab.KeyTip = RibbonCommandCatalog.TabKeyTip);
        TrySetProperty("Tab.Contextual", () => tab.Contextual = false);
        TrySetProperty("Tab.Visible", () => tab.Visible = true);
        return tab;
    }

    private RibbonPanel FindOrCreatePanel(
        RibbonTab tab,
        RibbonPanelDefinition definition,
        string internalName,
        InventorRibbonContext context)
    {
        var panels = tab.RibbonPanels;
        var existing = FindPanel(panels, internalName);
        if (existing is not null)
        {
            TrySetProperty("Panel.SlideOutKeyTip", () => existing.SlideOutKeyTip = definition.KeyTip);
            TrySetProperty("Panel.Visible", () => existing.Visible = true);
            return existing;
        }

        var targetPanel = RibbonCommandCatalog.Panels
            .Where(item => item.Order < definition.Order)
            .OrderByDescending(item => item.Order)
            .Select(item => RibbonCommandCatalog.GetPanelInternalName(item.Kind, context))
            .FirstOrDefault(name => FindPanel(panels, name) is not null)
            ?? string.Empty;

        var method = typeof(RibbonPanels).GetMethods()
            .Where(item => item.Name == "Add")
            .OrderByDescending(item => item.GetParameters().Length)
            .FirstOrDefault() ?? throw new PlatformNotSupportedException("RibbonPanels.Add is unavailable.");
        var panel = (RibbonPanel)(InvokeNamed(method, panels, new Dictionary<string, object?>
        {
            ["DisplayName"] = definition.DisplayName,
            ["InternalName"] = internalName,
            ["ClientId"] = RibbonCommandCatalog.TabClientId,
            ["TargetPanelInternalName"] = targetPanel,
            ["InsertBeforeTargetPanel"] = false
        }) ?? throw new InvalidOperationException("Inventor did not create the ribbon panel."));

        TrySetProperty("Panel.SlideOutKeyTip", () => panel.SlideOutKeyTip = definition.KeyTip);
        TrySetProperty("Panel.Visible", () => panel.Visible = true);
        return panel;
    }

    private void UpdateControl(CommandControl control)
    {
        TrySetProperty("Control.KeyTip", () => control.KeyTip = _commandDefinition.KeyTip);
        TrySetProperty("Control.UseLargeIcon", () => control.UseLargeIcon = _commandDefinition.UseLargeIcon);
        TrySetProperty("Control.ShowText", () => control.ShowText = true);
        TrySetProperty("Control.Visible", () => control.Visible = true);
    }

    private static void TrySetProperty(string propertyName, Action setter)
    {
        try
        {
            setter();
        }
        catch (COMException ex)
        {
            AddInDiagnostics.WriteSource(
                "Ribbon property unavailable: " + propertyName +
                "; hresult=0x" + ex.HResult.ToString("X8") +
                "; " + ex.Message);
        }
        catch (ArgumentException ex)
        {
            AddInDiagnostics.WriteSource("Ribbon property rejected: " + propertyName + "; " + ex.Message);
        }
        catch (TargetInvocationException ex) when (
            ex.InnerException is COMException or ArgumentException or InvalidCastException)
        {
            AddInDiagnostics.WriteSource("Ribbon property unavailable: " + propertyName + "; " + ex.InnerException.Message);
        }
        catch (InvalidCastException ex)
        {
            AddInDiagnostics.WriteSource("Ribbon property type rejected: " + propertyName + "; " + ex.Message);
        }
    }

    private Ribbon? FindRibbon(string ribbonName)
    {
        dynamic ribbons = _application.UserInterfaceManager.Ribbons;
        foreach (dynamic candidate in ribbons)
        {
            if (string.Equals((string?)candidate.InternalName, ribbonName, StringComparison.OrdinalIgnoreCase))
                return (Ribbon)candidate;
        }
        return null;
    }

    private static ControlDefinition? FindDefinition(ControlDefinitions definitions, string internalName)
    {
        foreach (dynamic candidate in EnumerateComCollection(definitions))
        {
            if (string.Equals((string?)candidate.InternalName, internalName, StringComparison.OrdinalIgnoreCase))
                return candidate as ControlDefinition;
        }
        return null;
    }

    private static RibbonTab? FindTab(object tabs, string internalName)
    {
        foreach (dynamic candidate in EnumerateComCollection(tabs))
        {
            if (string.Equals((string?)candidate.InternalName, internalName, StringComparison.OrdinalIgnoreCase))
                return candidate as RibbonTab;
        }
        return null;
    }

    private static RibbonPanel? FindPanel(object panels, string internalName)
    {
        foreach (dynamic candidate in EnumerateComCollection(panels))
        {
            if (string.Equals((string?)candidate.InternalName, internalName, StringComparison.OrdinalIgnoreCase))
                return candidate as RibbonPanel;
        }
        return null;
    }

    private static CommandControl? FindControl(object controls, string internalName)
    {
        foreach (dynamic candidate in EnumerateComCollection(controls))
        {
            if (string.Equals((string?)candidate.InternalName, internalName, StringComparison.OrdinalIgnoreCase))
                return candidate as CommandControl;
        }
        return null;
    }

    private static IEnumerable<object> EnumerateComCollection(object collection)
    {
        dynamic comCollection = collection;
        var count = Convert.ToInt32(comCollection.Count);
        for (var index = 1; index <= count; index++)
            yield return (object)comCollection.Item(index);
    }

    private void RemoveLegacyPanelIfOwned(string ribbonName)
    {
        var ribbon = FindRibbon(ribbonName);
        if (ribbon is null)
            return;
        var tab = FindTab(ribbon.RibbonTabs, RibbonCommandCatalog.TabInternalName);
        if (tab is null)
            return;
        var legacyPanel = FindPanel(tab.RibbonPanels, AddInDefinition.PanelInternalName);
        if (legacyPanel is null)
            return;

        var controls = legacyPanel.CommandControls;
        var owned = EnumerateComCollection(controls).All(control =>
            ((string?)((dynamic)control).InternalName)?.StartsWith("ExpertExport_", StringComparison.OrdinalIgnoreCase) == true);
        if (owned)
            TryDelete(legacyPanel);
    }

    private void SubscribeLegacyEvent(ButtonDefinition button)
    {
        var eventInfo = typeof(ButtonDefinition).GetEvent("OnExecute");
        if (eventInfo is null)
            return;
        if (eventInfo.EventHandlerType is not { } handlerType)
            throw new PlatformNotSupportedException("OnExecute has no event handler type.");

        var handler = Delegate.CreateDelegate(handlerType, this,
            typeof(RibbonBuilder).GetMethod(nameof(OnLegacyExecute), BindingFlags.Instance | BindingFlags.NonPublic)!);
        eventInfo.AddEventHandler(button, handler);
        _legacyEvents.Add((button, eventInfo, handler));
    }

    private void OnActivateCommand(string commandInternalName, NameValueMap context)
    {
        if (string.Equals(commandInternalName, _commandDefinition.InternalName, StringComparison.OrdinalIgnoreCase))
            ExecuteOnce();
    }

    private void OnLegacyExecute(object sender, EventArgs e) => ExecuteOnce();

    private void ExecuteOnce()
    {
        lock (_sync)
        {
            var now = System.Diagnostics.Stopwatch.GetTimestamp();
            if (_lastExecutionTimestamp != 0 &&
                now - _lastExecutionTimestamp < System.Diagnostics.Stopwatch.Frequency / 2)
                return;
            _lastExecutionTimestamp = now;
        }
        _execute();
    }

    private static object? LoadIcon(string resourceName, int size)
    {
        try
        {
            var assembly = typeof(RibbonBuilder).Assembly;
            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream is null)
            {
                AddInDiagnostics.WriteSource("Ribbon icon missing: " + resourceName);
                return null;
            }
            using var bitmap = new Bitmap(stream);
            return BitmapPictureDisp.Create(bitmap, size);
        }
        catch (Exception ex) when (ex is IOException or ArgumentException or COMException or ExternalException or InvalidCastException or TargetInvocationException)
        {
            AddInDiagnostics.WriteSource("Ribbon icon fallback: " + resourceName + "; " + ex);
            return null;
        }
    }

    private static void RemoveStaleDefinitions(ControlDefinitions definitions)
    {
        foreach (var command in RibbonCommandCatalog.Commands)
        {
            foreach (var suffix in LegacyStaleSuffixes)
            {
                var name = command.InternalName + suffix;
                var existing = FindDefinition(definitions, name);
                if (existing is not null)
                    TryDelete(existing);
            }
        }
    }

    private static object? InvokeNamed(
        MethodInfo method,
        object target,
        IReadOnlyDictionary<string, object?> values)
    {
        var parameters = method.GetParameters();
        var args = new object?[parameters.Length];
        for (var i = 0; i < parameters.Length; i++)
        {
            var parameter = parameters[i];
            if (values.TryGetValue(parameter.Name ?? string.Empty, out var value))
            {
                args[i] = value;
                continue;
            }

            if (parameter.HasDefaultValue)
                args[i] = parameter.DefaultValue;
            else
                args[i] = Type.Missing;
        }
        return method.Invoke(target, args);
    }

    private static void TryDelete(object? instance)
    {
        if (instance is null)
            return;
        try { instance.GetType().GetMethod("Delete", Type.EmptyTypes)?.Invoke(instance, null); }
        catch (TargetInvocationException ex) when (ex.InnerException is COMException or ArgumentException) { }
    }
}
