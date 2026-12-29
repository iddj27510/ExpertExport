using System;
using InventorExport.Core.Diagnostics;
using InventorExport.Engines;
using InventorExport.Engines.Diagnostics;

namespace InventorExport.AddIn;

internal static class AddInDiagnostics
{
    public static string LogPath => LocalLog.CurrentLogPath;

    public static bool IsEnabled => LocalLog.IsEnabled;

    public static void Configure(bool enabled, LocalLogLevel minimumLevel)
    {
        try
        {
            LocalLog.Configure(enabled, minimumLevel);
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or System.Security.SecurityException)
        {
            // Logging configuration must never prevent add-in activation.
        }
    }

    // Stable Action<string> boundary used by exception handlers and transaction helpers.
    public static void Write(string message) => WriteSource(InferLevel(message), message);

    public static void WriteSource(
        LocalLogLevel level,
        string message,
        [System.Runtime.CompilerServices.CallerFilePath] string callerFilePath = "",
        [System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "")
    {
        try
        {
            LocalLog.Write(level, message, callerFilePath, callerMemberName);
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or System.Security.SecurityException)
        {
            // Logging must never prevent add-in activation or export.
        }
    }

    public static void WriteSource(
        string message,
        [System.Runtime.CompilerServices.CallerFilePath] string callerFilePath = "",
        [System.Runtime.CompilerServices.CallerMemberName] string callerMemberName = "")
    {
        WriteSource(InferLevel(message), message, callerFilePath, callerMemberName);
    }

    private static LocalLogLevel InferLevel(string message)
    {
        var text = (message ?? string.Empty).TrimStart();
        if (text.StartsWith("FATAL", StringComparison.OrdinalIgnoreCase))
            return LocalLogLevel.Fatal;
        if (text.StartsWith("ERROR", StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("FAIL", StringComparison.OrdinalIgnoreCase) ||
            text.Contains(" FAIL", StringComparison.OrdinalIgnoreCase))
            return LocalLogLevel.Error;
        if (text.StartsWith("WARN", StringComparison.OrdinalIgnoreCase) ||
            text.Contains(" WARNING", StringComparison.OrdinalIgnoreCase))
            return LocalLogLevel.Warn;
        return LocalLogLevel.Info;
    }
}
