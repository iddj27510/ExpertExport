using System;

namespace InventorExport.Core.Automation;

/// <summary>
/// Formats engine failures without discarding the detailed message needed for diagnosis.
/// </summary>
public static class AutomationErrorFormatter
{
    public static string Format(string? errorCode, string? errorMessage)
    {
        var code = errorCode?.Trim();
        var message = errorMessage?.Trim();
        if (string.IsNullOrEmpty(code))
            return string.IsNullOrEmpty(message) ? "Export failed." : message!;
        if (string.IsNullOrEmpty(message) || string.Equals(code, message, StringComparison.OrdinalIgnoreCase))
            return code!;
        return code + ": " + message;
    }
}
