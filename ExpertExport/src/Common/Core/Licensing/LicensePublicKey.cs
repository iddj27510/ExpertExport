using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace InventorExport.Core;

/// <summary>Embedded public verification keys. The private issuer keys are never shipped.</summary>
public static class LicensePublicKey
{
    private const string PublicKeyX = "d448o0m+LPXbIgNRtW76PX9gkuU82MaKktPwCE5PJjo=";
    private const string PublicKeyY = "YhwkhhHpM+xGvga7xl72a27qFzgiVFDeM9pDifBtk4g=";
    private const string PublicKey2X = "qnALKl190tkyApalwLTNJUMR22ANT4z0qSZrUMRH6ZA=";
    private const string PublicKey2Y = "2aywHOoRokE680Dem2GDwbsYHuFYK3+3G3DY0f/tYu8=";
    private const string PublicKey3X = "/EzJt09S11mlEwbCCC74cTW9Zr4v8CHA06RL4dTF1o4=";
    private const string PublicKey3Y = "fi7izWoNHs818uLNRbWV4c0Ai/qtdapGh9FO51dQBYY=";

    public static ECDsa Create() => Create(PublicKeyX, PublicKeyY);

    public static IReadOnlyList<ECDsa> CreateAll() => new[]
    {
        Create(PublicKeyX, PublicKeyY),
        Create(PublicKey2X, PublicKey2Y),
        Create(PublicKey3X, PublicKey3Y)
    };

    private static ECDsa Create(string x, string y)
    {
        var key = ECDsa.Create();
        try
        {
            key.ImportParameters(new ECParameters
            {
                Curve = ECCurve.NamedCurves.nistP256,
                Q = new ECPoint
                {
                    X = NormalizeCoordinate(x, 32),
                    Y = NormalizeCoordinate(y, 32)
                }
            });
            return key;
        }
        catch
        {
            key.Dispose();
            throw;
        }
    }

    private static byte[] NormalizeCoordinate(string value, int size)
    {
        var decoded = Convert.FromBase64String(value);
        if (decoded.Length > size) throw new CryptographicException("P-256 coordinate is too large.");
        var normalized = new byte[size];
        Buffer.BlockCopy(decoded, 0, normalized, size - decoded.Length, decoded.Length);
        return normalized;
    }
}