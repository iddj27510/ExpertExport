using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace InventorExport.Core;

/// <summary>
/// Signed licence payload. The signature covers the exact decoded JSON bytes, not a
/// reserialized object, so whitespace and property-order changes are detected.
/// </summary>
public sealed class LicensePayload
{
    [JsonProperty("schemaVersion")]
    public int SchemaVersion { get; set; }

    [JsonProperty("licenseId")]
    public string LicenseId { get; set; } = string.Empty;

    [JsonProperty("edition")]
    public string Edition { get; set; } = "FREE";

    [JsonProperty("issuedAtUtc")]
    public DateTimeOffset IssuedAtUtc { get; set; }

    [JsonProperty("updatesUntilUtc")]
    public DateTimeOffset? UpdatesUntilUtc { get; set; }

    [JsonProperty("features")]
    public List<string> Features { get; set; } = new();

    [JsonProperty("machineHash")]
    public string MachineHash { get; set; } = string.Empty;

    [JsonProperty("nonce")]
    public string Nonce { get; set; } = string.Empty;
}
