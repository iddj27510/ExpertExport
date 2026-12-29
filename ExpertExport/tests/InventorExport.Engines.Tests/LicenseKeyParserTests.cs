using System;
using System.Collections.Generic;
using System.Text;
using InventorExport.Core;
using Newtonsoft.Json;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class LicenseKeyParserTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void EmptyKeyReturnsInvalidFormat(string? key)
    {
        var result = LicenseKeyParser.Parse(key);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Theory]
    [InlineData("EE1.payload")]
    [InlineData("EE1.payload.signature.extra")]
    [InlineData("EE2.payload.signature")]
    [InlineData("ee1.payload.signature")]
    public void InvalidPrefixOrPartCountReturnsInvalidFormat(string key)
    {
        var result = LicenseKeyParser.Parse(key);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Fact]
    public void InvalidBase64UrlReturnsInvalidFormat()
    {
        var result = LicenseKeyParser.Parse("EE1.%%%.c2ln");

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
        Assert.Contains("encoding", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("EE1..c2ln")]
    [InlineData("EE1.cGF5bG9hZA.")]
    public void EmptyPayloadOrSignatureReturnsInvalidFormat(string key)
    {
        var result = LicenseKeyParser.Parse(key);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Fact]
    public void OversizedPayloadReturnsInvalidFormatBeforeJsonParsing()
    {
        var key = CreateRawKey(new string('A', 64 * 1024 + 1));

        var result = LicenseKeyParser.Parse(key);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Fact]
    public void OversizedEncodedKeyReturnsInvalidFormatBeforeDecoding()
    {
        var key = new string('A', LicenseKeyParser.MaxEncodedKeyLength + 1);

        var result = LicenseKeyParser.Parse(key);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
        Assert.Contains("may not exceed", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OversizedPayloadSegmentReturnsInvalidFormatBeforeDecoding()
    {
        var key = LicenseKeyParser.Prefix + "." + new string('A', LicenseKeyParser.MaxEncodedPayloadLength + 1) + "." +
            LicenseKeyParser.EncodeBase64Url(new byte[LicenseKeyParser.MaxSignatureBytes]);

        var result = LicenseKeyParser.Parse(key);

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
        Assert.Contains("segment is too large", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void InvalidSignatureLengthReturnsInvalidFormat()
    {
        var result = LicenseKeyParser.Parse(CreateRawKey("{}", new byte[LicenseKeyParser.MaxSignatureBytes - 1]));

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Theory]
    [InlineData("not-json")]
    [InlineData("null")]
    public void InvalidOrNullJsonReturnsInvalidFormat(string json)
    {
        var result = LicenseKeyParser.Parse(CreateRawKey(json));

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Fact]
    public void UnsupportedSchemaReturnsUnknownSchema()
    {
        var payload = ValidPayload();
        payload.SchemaVersion = LicenseKeyParser.CurrentSchemaVersion + 1;

        var result = LicenseKeyParser.Parse(CreateKey(payload));

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.UnknownSchema, result.Status);
    }

    [Theory]
    [InlineData("LicenseId")]
    [InlineData("MachineHash")]
    [InlineData("Nonce")]
    public void IncompletePayloadReturnsInvalidFormat(string property)
    {
        var payload = ValidPayload();
        switch (property)
        {
            case "LicenseId": payload.LicenseId = string.Empty; break;
            case "MachineHash": payload.MachineHash = string.Empty; break;
            case "Nonce": payload.Nonce = string.Empty; break;
        }

        var result = LicenseKeyParser.Parse(CreateKey(payload));

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Fact]
    public void NullFeaturesReturnsInvalidFormat()
    {
        var payload = ValidPayload();
        payload.Features = null!;

        var result = LicenseKeyParser.Parse(CreateKey(payload));

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Fact]
    public void UnsupportedEditionReturnsUnknownSchema()
    {
        var payload = ValidPayload();
        payload.Edition = "ENTERPRISE";

        var result = LicenseKeyParser.Parse(CreateKey(payload));

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.UnknownSchema, result.Status);
    }

    [Fact]
    public void MissingIssueDateReturnsInvalidFormat()
    {
        var payload = ValidPayload();
        payload.IssuedAtUtc = default;

        var result = LicenseKeyParser.Parse(CreateKey(payload));

        Assert.False(result.IsValid);
        Assert.Equal(LicenseStatus.InvalidFormat, result.Status);
    }

    [Theory]
    [InlineData("PAID")]
    [InlineData("paid")]
    [InlineData("FREE")]
    [InlineData("free")]
    public void ValidPayloadIsAcceptedCaseInsensitively(string edition)
    {
        var payload = ValidPayload();
        payload.Edition = edition;

        var result = LicenseKeyParser.Parse(CreateKey(payload));

        Assert.True(result.IsValid);
        Assert.NotNull(result.Payload);
        Assert.Equal(payload.LicenseId, result.Payload!.LicenseId);
    }

    [Fact]
    public void PayloadAndSignatureBytesRoundTrip()
    {
        var payloadBytes = Encoding.UTF8.GetBytes("payload");
        var signatureBytes = new byte[LicenseKeyParser.MaxSignatureBytes];
        signatureBytes[0] = 0;
        signatureBytes[1] = 1;
        signatureBytes[2] = 2;
        signatureBytes[3] = 250;
        signatureBytes[4] = 255;
        var key = LicenseKeyParser.Prefix + "." + LicenseKeyParser.EncodeBase64Url(payloadBytes) + "." + LicenseKeyParser.EncodeBase64Url(signatureBytes);

        Assert.Equal(payloadBytes, LicenseKeyParser.GetPayloadBytes(key));
        Assert.Equal(signatureBytes, LicenseKeyParser.GetSignatureBytes(key));
    }

    [Fact]
    public void Base64UrlRoundTripsBinaryValues()
    {
        var value = new byte[] { 0, 1, 2, 3, 250, 251, 252, 253, 254, 255 };

        var decoded = Convert.FromBase64String(RestorePadding(LicenseKeyParser.EncodeBase64Url(value).Replace('-', '+').Replace('_', '/')));

        Assert.Equal(value, decoded);
    }

    [Fact]
    public void ByteAccessorsRejectOversizedEncodedKey()
    {
        var key = new string('A', LicenseKeyParser.MaxEncodedKeyLength + 1);

        Assert.Throws<ArgumentException>(() => LicenseKeyParser.GetPayloadBytes(key));
        Assert.Throws<ArgumentException>(() => LicenseKeyParser.GetSignatureBytes(key));
    }

    [Theory]
    [InlineData("EE1.payload")]
    [InlineData("EE2.payload.signature")]
    public void ByteAccessorsRejectInvalidFormat(string key)
    {
        Assert.Throws<FormatException>(() => LicenseKeyParser.GetPayloadBytes(key));
        Assert.Throws<FormatException>(() => LicenseKeyParser.GetSignatureBytes(key));
    }

    private static LicensePayload ValidPayload() => new()
    {
        SchemaVersion = LicenseKeyParser.CurrentSchemaVersion,
        LicenseId = "LIC-TEST",
        Edition = "PAID",
        IssuedAtUtc = DateTimeOffset.UtcNow,
        Features = new List<string> { "ProAutomation" },
        MachineHash = new string('B', 64),
        Nonce = "nonce"
    };

    private static string CreateKey(object payload, byte[]? signature = null)
    {
        var payloadBytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload, Formatting.None));
        var signatureBytes = signature ?? new byte[LicenseKeyParser.MaxSignatureBytes];
        return LicenseKeyParser.Prefix + "." + LicenseKeyParser.EncodeBase64Url(payloadBytes) + "." + LicenseKeyParser.EncodeBase64Url(signatureBytes);
    }

    private static string CreateRawKey(string json, byte[]? signature = null)
    {
        var signatureBytes = signature ?? new byte[LicenseKeyParser.MaxSignatureBytes];
        return LicenseKeyParser.Prefix + "." + LicenseKeyParser.EncodeBase64Url(Encoding.UTF8.GetBytes(json)) + "." + LicenseKeyParser.EncodeBase64Url(signatureBytes);
    }

    private static string RestorePadding(string value)
    {
        var padding = (4 - value.Length % 4) % 4;
        return value + new string('=', padding);
    }
}
