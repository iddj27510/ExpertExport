using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;

namespace InventorExport.AddIn;

internal static class BuildIdentity
{
    public static string SourceCommit { get; } = ReadSourceCommit();
    public static string DeployedMainAddInSha256 { get; } = ReadSha256(typeof(StandardAddInServer).Assembly.Location);

    private static string ReadSourceCommit()
    {
        try
        {
            var informationalVersion = typeof(StandardAddInServer).Assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? string.Empty;
            if (informationalVersion.Length == 0) return "unknown";
            var separator = informationalVersion.IndexOf('+');
            return separator >= 0 && separator + 1 < informationalVersion.Length
                ? informationalVersion.Substring(separator + 1)
                : "unknown";
        }
        catch
        {
            return "unknown";
        }
    }

    private static string ReadSha256(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            using var sha256 = SHA256.Create();
            return BitConverter.ToString(sha256.ComputeHash(stream)).Replace("-", string.Empty);
        }
        catch
        {
            return "unavailable";
        }
    }
}