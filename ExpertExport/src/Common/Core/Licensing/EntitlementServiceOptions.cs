using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace InventorExport.Core;

/// <summary>Testable dependencies for offline licence validation.</summary>
public sealed class EntitlementServiceOptions
{
    public string LicenseFilePath { get; set; } = string.Empty;
    public string StateFilePath { get; set; } = string.Empty;
    public string MachineHash { get; set; } = string.Empty;
    public Func<DateTimeOffset> UtcNow { get; set; } = () => DateTimeOffset.UtcNow;
    public ECDsa? VerificationKey { get; set; }
    public IReadOnlyList<ECDsa>? VerificationKeys { get; set; }
    public bool EnablePersistence { get; set; } = true;
}
