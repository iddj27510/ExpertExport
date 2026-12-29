using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace InventorExport.Core;

/// <summary>Stable machine binding without exposing the raw Windows identifier.</summary>
public static class MachineIdentity
{
    private const string ProductSalt = "ExpertExport|license-binding|v1";

    public static string GetMachineHash() => ComputeMachineHash(ReadWindowsMachineGuid());

    // SEC-02: fail closed when a stable Windows MachineGuid is unavailable.
    internal static string ComputeMachineHash(string? machineGuid)
    {
        if (string.IsNullOrWhiteSpace(machineGuid))
            return string.Empty;

        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(ProductSalt + "|" + machineGuid!.Trim().ToUpperInvariant()));
        return BitConverter.ToString(bytes).Replace("-", string.Empty);
    }

    private static string ReadWindowsMachineGuid()
    {
        // reg.exe is a local Windows built-in. Using it keeps the netstandard2.1
        // target free of a compile-time Microsoft.Win32.Registry dependency and
        // avoids RuntimeInformation/registry reflection differences on .NET 8/10.
        try
        {
            var startInfo = new ProcessStartInfo("reg.exe", @"query HKLM\SOFTWARE\Microsoft\Cryptography /v MachineGuid")
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            using var process = Process.Start(startInfo);
            if (process is null) return string.Empty;
            var stdoutTask = process.StandardOutput.ReadToEndAsync();
            var stderrTask = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(5000))
            {
                try { process.Kill(); } catch { }
                return string.Empty;
            }
            if (!Task.WaitAll(new Task[] { stdoutTask, stderrTask }, 1000))
                return string.Empty;
            var output = stdoutTask.GetAwaiter().GetResult();
            if (process.ExitCode != 0) return string.Empty;

            foreach (var line in output.Split('\r', '\n'))
            {
                if (!line.Contains("MachineGuid", StringComparison.OrdinalIgnoreCase)) continue;
                var marker = line.IndexOf("REG_SZ", StringComparison.OrdinalIgnoreCase);
                if (marker >= 0) return line.Substring(marker + "REG_SZ".Length).Trim();
            }
            return string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }
}
