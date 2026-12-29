using System;
using System.IO.Compression;

namespace InventorExport.Engines;

public enum ZipCompressionMode
{
    Optimal,
    Fastest,
    None
}

public static class ZipCompressionModeExtensions
{
    public static string ToStorageValue(this ZipCompressionMode mode) => mode switch
    {
        ZipCompressionMode.Fastest => "FASTEST",
        ZipCompressionMode.None => "NONE",
        _ => "OPTIMAL"
    };

    public static ZipCompressionMode ParseValue(string? value) => (value ?? string.Empty).Trim().ToUpperInvariant() switch
    {
        "FASTEST" => ZipCompressionMode.Fastest,
        "NONE" or "NOCOMPRESSION" or "NO_COMPRESSION" => ZipCompressionMode.None,
        _ => ZipCompressionMode.Optimal
    };

    public static CompressionLevel ToCompressionLevel(this ZipCompressionMode mode) => mode switch
    {
        ZipCompressionMode.Fastest => CompressionLevel.Fastest,
        ZipCompressionMode.None => CompressionLevel.NoCompression,
        _ => CompressionLevel.Optimal
    };

    public static string ToDisplayName(this ZipCompressionMode mode) => mode switch
    {
        ZipCompressionMode.Fastest => "Fast",
        ZipCompressionMode.None => "No compression",
        _ => "Standard (Optimal)"
    };
}
