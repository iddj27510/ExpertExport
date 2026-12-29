using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace InventorExport.Core;

/// <summary>Parser for EE1.&lt;payload&gt;.&lt;signature&gt; licence keys.</summary>
public static class LicenseKeyParser
{
    public const string Prefix = "EE1";
    public const int CurrentSchemaVersion = 1;
    public const int MaxPayloadBytes = 64 * 1024;
    public const int MaxSignatureBytes = 64;
    public const int MaxEncodedKeyLength = 96 * 1024;
    public const int MaxEncodedPayloadLength = 90 * 1024;
    public const int MaxEncodedSignatureLength = 86;

    public static LicenseValidationResult Parse(string? key)
    {
        if (key is null || string.IsNullOrWhiteSpace(key))
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence key is empty.");
        var normalized = key.Trim();
        if (normalized.Length > MaxEncodedKeyLength)
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, $"Licence key may not exceed {MaxEncodedKeyLength} characters.");

        var parts = normalized.Split('.');
        if (parts.Length != 3 || !string.Equals(parts[0], Prefix, StringComparison.Ordinal))
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence key format is invalid.");
        if (parts[1].Length > MaxEncodedPayloadLength || parts[2].Length > MaxEncodedSignatureLength)
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence key segment is too large.");

        byte[] payloadBytes;
        byte[] signature;
        try
        {
            payloadBytes = Base64UrlDecode(parts[1]);
            signature = Base64UrlDecode(parts[2]);
        }
        catch (FormatException)
        {
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence key encoding is invalid.");
        }

        if (payloadBytes.Length == 0 || payloadBytes.Length > MaxPayloadBytes || signature.Length != MaxSignatureBytes)
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence key content is invalid.");

        LicensePayload? payload;
        try
        {
            payload = JsonConvert.DeserializeObject<LicensePayload>(Encoding.UTF8.GetString(payloadBytes));
        }
        catch (JsonException)
        {
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence payload is not valid JSON.");
        }

        if (payload is null)
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence payload is missing.");
        if (payload.SchemaVersion != CurrentSchemaVersion)
            return LicenseValidationResult.Fail(LicenseStatus.UnknownSchema, "Licence schema is not supported.");
        if (string.IsNullOrWhiteSpace(payload.LicenseId) ||
            string.IsNullOrWhiteSpace(payload.MachineHash) ||
            string.IsNullOrWhiteSpace(payload.Nonce) ||
            payload.Features is null)
        {
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence payload is incomplete.");
        }
        if (!string.Equals(payload.Edition, "PAID", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(payload.Edition, "FREE", StringComparison.OrdinalIgnoreCase))
        {
            return LicenseValidationResult.Fail(LicenseStatus.UnknownSchema, "Licence edition is not supported.");
        }
        if (payload.IssuedAtUtc == default)
            return LicenseValidationResult.Fail(LicenseStatus.InvalidFormat, "Licence issue date is missing.");

        return new LicenseValidationResult
        {
            IsValid = true,
            Payload = payload,
            Message = "Licence format is valid."
        };
    }

    public static byte[] GetSignatureBytes(string key)
    {
        var normalized = (key ?? string.Empty).Trim();
        AssertEncodedBounds(normalized);
        var parts = normalized.Split('.');
        if (parts.Length != 3 || !string.Equals(parts[0], Prefix, StringComparison.Ordinal) ||
            parts[1].Length > MaxEncodedPayloadLength || parts[2].Length > MaxEncodedSignatureLength)
            throw new FormatException("Licence key format is invalid.");
        var signature = Base64UrlDecode(parts[2]);
        if (signature.Length != MaxSignatureBytes) throw new FormatException("Licence key signature is invalid.");
        return signature;
    }

    public static byte[] GetPayloadBytes(string key)
    {
        var normalized = (key ?? string.Empty).Trim();
        AssertEncodedBounds(normalized);
        var parts = normalized.Split('.');
        if (parts.Length != 3 || !string.Equals(parts[0], Prefix, StringComparison.Ordinal) ||
            parts[1].Length > MaxEncodedPayloadLength || parts[2].Length > MaxEncodedSignatureLength)
            throw new FormatException("Licence key format is invalid.");
        var payload = Base64UrlDecode(parts[1]);
        if (payload.Length > MaxPayloadBytes) throw new FormatException("Licence key payload is invalid.");
        return payload;
    }

    public static string EncodeBase64Url(byte[] value)
    {
        var encoded = Convert.ToBase64String(value).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        return encoded;
    }

    private static void AssertEncodedBounds(string key)
    {
        if (key.Length > MaxEncodedKeyLength)
            throw new ArgumentException($"Licence key may not exceed {MaxEncodedKeyLength} characters.", nameof(key));
    }

    private static byte[] Base64UrlDecode(string value)
    {
        if (string.IsNullOrEmpty(value))
            return Array.Empty<byte>();
        var normalized = value.Replace('-', '+').Replace('_', '/');
        var padding = (4 - normalized.Length % 4) % 4;
        normalized += new string('=', padding);
        return Convert.FromBase64String(normalized);
    }
}
