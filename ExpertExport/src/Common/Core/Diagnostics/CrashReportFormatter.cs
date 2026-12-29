using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace InventorExport.Core.Diagnostics;

/// <summary>
/// Formats the fixed local crash/error schema. The formatter is allowlist-based and
/// never accepts exception messages, stack traces, paths, names or timestamps.
/// </summary>
public static class CrashReportFormatter
{
    public const string SchemaVersion = "expert-export-crash-v2";

    public static string Format(CrashReportSnapshot snapshot)
    {
        if (snapshot is null)
            throw new ArgumentNullException(nameof(snapshot));

        var builder = new StringBuilder();
        builder.AppendLine("Expert Export local crash/error report");
        builder.AppendLine("Schema=" + SchemaVersion);
        builder.AppendLine("ApplicationVersion=" + SafeVersion(snapshot.ApplicationVersion));
        builder.AppendLine("InventorVersion=" + SafeVersion(snapshot.InventorVersion));
        builder.AppendLine("WindowsVersion=" + SafeVersion(snapshot.WindowsVersion, allowWindowsPrefix: true));
        builder.AppendLine("Source=" + Describe(snapshot.Source));
        builder.AppendLine("ErrorCategory=" + Describe(snapshot.ErrorCategory));
        builder.AppendLine("ExportErrorCategory=" + Describe(snapshot.ExportState.ErrorCategory));
        builder.AppendLine("ExportRecoveryAction=" + Describe(snapshot.ExportState.RecoveryAction));
        builder.AppendLine("ExportAttempts=" + snapshot.ExportState.Attempts.ToString(CultureInfo.InvariantCulture));
        builder.AppendLine("ExportRolledBack=" + (snapshot.ExportState.RolledBack ? "Yes" : "No"));
        builder.AppendLine("ProcessTerminating=" + (snapshot.ProcessTerminating ? "Yes" : "No"));
        builder.AppendLine("ActiveOperation=" + Describe(snapshot.State.ActiveOperation));
        builder.AppendLine("RecentActions=" + FormatActions(snapshot.State.RecentActions));
        builder.AppendLine("Screenshot=" + (snapshot.ScreenshotIncluded ? "IncludedLocally" : "NotIncluded"));
        builder.AppendLine("NetworkDelivery=Disabled");
        return builder.ToString().TrimEnd();
    }

    private static string SafeVersion(string? value, bool allowWindowsPrefix = false)
    {
        var trimmed = (value ?? string.Empty).Trim();
        if (trimmed.Length == 0 || trimmed.Length > 64)
            return "Unknown";

        var prefixLength = 0;
        if (allowWindowsPrefix && trimmed.StartsWith("Windows ", StringComparison.Ordinal))
            prefixLength = "Windows ".Length;

        var hasDigit = false;
        for (var index = prefixLength; index < trimmed.Length; index++)
        {
            var character = trimmed[index];
            var allowed = char.IsDigit(character) || character is '.' or '-' or '_';
            if (!allowed)
                return "Unknown";
            hasDigit |= char.IsDigit(character);
        }

        return hasDigit ? trimmed : "Unknown";
    }

    private static string FormatActions(IReadOnlyList<CrashReportAction> actions)
    {
        if (actions is null || actions.Count == 0)
            return "None";

        var values = new string[actions.Count];
        for (var index = 0; index < actions.Count; index++)
            values[index] = Describe(actions[index]);
        return string.Join(",", values);
    }

    private static string Describe<T>(T value) where T : struct, Enum
    {
        return Enum.IsDefined(typeof(T), value)
            ? value.ToString()
            : "Unknown";
    }
}
