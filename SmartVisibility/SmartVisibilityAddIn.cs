using System;
using System.IO;
using System.Runtime.InteropServices;
using Inventor;
using SmartVisibility.Constants;
using SmartVisibility.Internal.Commands;
using LoggerNamespace = InventorAddins.Core.Logger;

namespace SmartVisibility;

[Guid("A1B2C3D4-E5F6-7890-ABCD-EF1234567890")]
[ComVisible(true)]
public sealed class SmartVisibilityAddIn : ApplicationAddInServer
{
    private Inventor.Application? _app;
    private VisibilityCommands? _commands;

    public void Activate(ApplicationAddInSite addInSiteObject, bool firstTime)
    {
        try
        {
            var logDir = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "InventorAddins", "Logs");
            System.IO.Directory.CreateDirectory(logDir);
            var logFile = System.IO.Path.Combine(logDir, "SmartVisibility_" + DateTime.Now.ToString("yyyyMMdd") + ".log");
            System.IO.File.AppendAllText(logFile, "[" + DateTime.UtcNow.ToString("O") + "] Activate called, firstTime=" + firstTime + "\n");

            _app = addInSiteObject.Application ?? throw new InvalidOperationException("Application is null");
            System.IO.File.AppendAllText(logFile, "[" + DateTime.UtcNow.ToString("O") + "] Application acquired\n");

            var logger = new LoggerNamespace.SmartLogger("SmartVisibility");
            _commands = new VisibilityCommands(_app, logger);
            System.IO.File.AppendAllText(logFile, "[" + DateTime.UtcNow.ToString("O") + "] Commands created\n");

            _commands.CreateRibbonUI();
            System.IO.File.AppendAllText(logFile, "[" + DateTime.UtcNow.ToString("O") + "] Ribbon UI created\n");
        }
        catch (Exception ex)
        {
            try
            {
                var logDir = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "InventorAddins", "Logs");
                System.IO.Directory.CreateDirectory(logDir);
                var logFile = System.IO.Path.Combine(logDir, "SmartVisibility_" + DateTime.Now.ToString("yyyyMMdd") + ".log");
                System.IO.File.AppendAllText(logFile, "[" + DateTime.UtcNow.ToString("O") + "] ERROR: " + ex + "\n");
            }
            catch { }
        }
    }

    public void Deactivate()
    {
        _commands?.Dispose();
        _app = null;
    }

    public void ExecuteCommand(int commandId) { }
    public object Automation => null!;
}
