using System;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security;

namespace InventorExport.Engines;

public enum ExportErrorCategory
{
    Unknown = 0,
    InventorApi = 1,
    FileSystem = 2,
    Permission = 3,
    Network = 4,
    OutOfMemory = 5,
    Timeout = 6,
    Licensing = 7,
    Translator = 8,
    Cancelled = 9,
    Validation = 10,
    Output = 11,
    Verification = 12
}

public enum ExportRecoveryAction
{
    None = 0,
    Retry = 1,
    Skip = 2,
    Cancel = 3,
    Rollback = 4,
    Fail = 5
}

public static class ExportErrorTaxonomy
{
    public static ExportErrorCategory Categorize(string? errorCode, Exception? exception = null)
    {
        if (exception is OperationCanceledException)
            return ExportErrorCategory.Cancelled;
        if (exception is OutOfMemoryException)
            return ExportErrorCategory.OutOfMemory;
        if (exception is UnauthorizedAccessException or SecurityException)
            return ExportErrorCategory.Permission;
        if (exception is TimeoutException)
            return ExportErrorCategory.Timeout;
        if (exception is SocketException)
            return ExportErrorCategory.Network;
        if (exception is COMException)
            return ExportErrorCategory.InventorApi;
        if (exception is FileNotFoundException or DirectoryNotFoundException or PathTooLongException)
            return ExportErrorCategory.Validation;
        if (exception is IOException)
            return ExportErrorCategory.FileSystem;

        var code = errorCode?.Trim().ToUpperInvariant() ?? string.Empty;
        if (code.Length == 0)
            return ExportErrorCategory.Unknown;
        if (Contains(code, "CANCEL"))
            return ExportErrorCategory.Cancelled;
        if (code == "E_SKIP")
            return ExportErrorCategory.Validation;
        if (code.StartsWith("E_VERIFY_", StringComparison.Ordinal))
            return ExportErrorCategory.Verification;
        if (code.StartsWith("E_OUTPUT_", StringComparison.Ordinal))
            return ExportErrorCategory.Output;
        if (code.StartsWith("E_NAMING", StringComparison.Ordinal))
            return ExportErrorCategory.Validation;
        if (Contains(code, "LICENSE") || Contains(code, "LICENCE"))
            return ExportErrorCategory.Licensing;
        if (Contains(code, "TRANSLATOR"))
            return ExportErrorCategory.Translator;
        if (Contains(code, "PERMISSION") || Contains(code, "ACCESS_DENIED"))
            return ExportErrorCategory.Permission;
        if (Contains(code, "NETWORK") || Contains(code, "UNC"))
            return ExportErrorCategory.Network;
        if (Contains(code, "TIMEOUT"))
            return ExportErrorCategory.Timeout;
        if (Contains(code, "OUT_OF_MEMORY") || Contains(code, "OOM"))
            return ExportErrorCategory.OutOfMemory;
        if (Contains(code, "INVENTOR") || Contains(code, "COM"))
            return ExportErrorCategory.InventorApi;
        if (Contains(code, "IO") || Contains(code, "FILE"))
            return ExportErrorCategory.FileSystem;
        return ExportErrorCategory.Unknown;
    }

    public static bool IsTransient(ExportErrorCategory category) =>
        category is ExportErrorCategory.InventorApi
            or ExportErrorCategory.FileSystem
            or ExportErrorCategory.Network
            or ExportErrorCategory.Timeout;

    public static ExportRecoveryAction GetRecoveryAction(ExportErrorCategory category) =>
        category == ExportErrorCategory.Cancelled
            ? ExportRecoveryAction.Cancel
            : IsTransient(category)
                ? ExportRecoveryAction.Retry
                : ExportRecoveryAction.Fail;

    private static bool Contains(string value, string token) =>
        value.IndexOf(token, StringComparison.Ordinal) >= 0;
}
