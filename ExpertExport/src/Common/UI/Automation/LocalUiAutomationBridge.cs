using System;
using System.IO;
using System.IO.Pipes;
using System.Threading;
using System.Windows.Threading;
using InventorExport.Core.Diagnostics;
using InventorExport.Engines;
using InventorExport.Engines.Diagnostics;

namespace InventorExport.UI.Automation;

internal static class LocalUiAutomationBridge
{
    private const string PipeName = "ExpertExport.LocalUiAutomation.v1";
    private static readonly object Sync = new();
    private static MainWindow? _window;
    private static bool _started;

    public static void Start(MainWindow window)
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("EXPERTEXPORT_ENABLE_LOCAL_AUTOMATION"), "1", StringComparison.Ordinal))
            return;

        lock (Sync)
        {
            _window = window;
            if (_started) return;
            _started = true;
            Log("Bridge started.");
            var listener = new Thread(ListenLoop)
            {
                IsBackground = true,
                Name = "ExpertExport Local UI Automation"
            };
            listener.Start();
        }
    }

    public static void Detach(MainWindow window)
    {
        lock (Sync)
        {
            if (ReferenceEquals(_window, window)) _window = null;
        }
    }

    private static void Log(string message)
    {
        try
        {
            LocalLog.Write(LocalLogLevel.Debug, message);
        }
        catch
        {
            // Automation diagnostics must never terminate the bridge thread.
        }
    }

    private static void ListenLoop()
    {
        while (true)
        {
            try
            {
                using var server = new NamedPipeServerStream(
                    PipeName,
                    PipeDirection.InOut,
                    1,
                    PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous);

                server.WaitForConnection();
                using var reader = new StreamReader(server);
                string? command = reader.ReadLine();
                Log("Command received: " + command);

                MainWindow? window;
                lock (Sync) window = _window;

                if (window is null)
                {
                    Log("No main window is registered.");
                    using var noWindowWriter = new StreamWriter(server) { AutoFlush = true };
                    noWindowWriter.WriteLine("ERROR: no main window");
                    continue;
                }

                using (var writer = new StreamWriter(server) { AutoFlush = true })
                {
                    writer.WriteLine("OK");
                }

                window.Dispatcher.Invoke(new Action(() =>
                {
                    try
                    {
                        window.ExecuteLocalAutomationCommand(command ?? string.Empty);
                    }
                    catch (Exception ex)
                    {
                        Log("Command failed: " + command + Environment.NewLine + ex);
                    }
                }));
            }
            catch (Exception ex)
            {
                Log("Bridge loop error: " + ex);
                Thread.Sleep(RuntimeLimits.LocalUiAutomationPollDelayMilliseconds);
            }
        }
    }
}