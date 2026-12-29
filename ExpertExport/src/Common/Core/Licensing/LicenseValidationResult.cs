using System;
using Newtonsoft.Json;

namespace InventorExport.Core;

/// <summary>Result of parsing and validating one licence key.</summary>
public sealed class LicenseValidationResult
{
    public bool IsValid { get; set; }
    public LicenseStatus Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public LicensePayload? Payload { get; set; }
    public bool UpdatesExpired { get; set; }

    public static LicenseValidationResult Fail(LicenseStatus status, string message) =>
        new() { Status = status, Message = message };
}
