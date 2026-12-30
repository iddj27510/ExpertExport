using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Core.Platform;

namespace InventorExport.Engines;

/// <summary>Shared output-path, staging and verification transaction for Inventor export engines.</summary>
public static class ExportFileTransaction
{
#if EXPERTEXPORT_RUNTIME_ACCEPTANCE
    private static int s_runtimeAcceptanceRollbackInjected;
#endif

    public static ExportResult ValidateOutputPath(
        ExportRequest request,
        ExportFormat format,
        string formatName,
        out string finalPath)
    {
        finalPath = string.Empty;
        if (string.IsNullOrWhiteSpace(request.OutputPath) || string.IsNullOrWhiteSpace(request.OutputFolder))
            return ExportResult.Fail("E_OUTPUT_PATH", "An output folder and a path reserved by OutputPathPlanner are required.");

        try
        {
            var root = Path.GetFullPath(request.OutputFolder.Trim().Trim('"'));
            var candidate = FileAccessPolicy.ResolveOutputPath(root, request.OutputPath);
            if (!string.Equals(Path.GetExtension(candidate), GetExtension(format), StringComparison.OrdinalIgnoreCase))
            {
                return ExportResult.Fail(
                    "E_OUTPUT_PATH",
                    $"Resolved output path is outside the output folder or is not a {formatName} file.");
            }

            finalPath = candidate;
            return ExportResult.Ok(candidate);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or
                                   IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            return ExportResult.Fail("E_OUTPUT_PATH", ex.Message);
        }
    }

    public static ExportStagingPath CreateStagingPath(
        string finalPath,
        ExportFormat format,
        string formatName,
        Action<string> log)
    {
        var outputDirectory = FileAccessPolicy.PrepareOutputDirectory(Path.GetDirectoryName(finalPath)!);
        var extension = format == ExportFormat.Dxf ? ".tmp.dxf" : GetExtension(format);
        var sameDirectoryTempPath = TemporaryFilePathFactory.CreatePath(".ExpertExport_", extension, outputDirectory);
        var useLongPathStaging = sameDirectoryTempPath.Length >= RuntimeLimits.LongPathStagingThreshold;
        var tempPath = useLongPathStaging
            ? TemporaryFilePathFactory.CreatePath(".ExpertExport_", extension)
            : sameDirectoryTempPath;
        if (useLongPathStaging)
            log($"{formatName} LONG PATH STAGING | temp={tempPath} | final={finalPath}");
        return new ExportStagingPath(finalPath, tempPath, useLongPathStaging);
    }

    public static ExportResult VerifyAndCommit(
        ExportFileVerifier verifier,
        ExportStagingPath staging,
        ExportFormat format,
        CancellationToken cancellationToken,
        string formatName,
        DocumentLengthUnit? expectedLengthUnit,
        Action<string> log,
        Action<string>? setStage = null,
        Action<string>? preserveFailedTemp = null)
    {
        var errorPrefix = format == ExportFormat.Dxf ? "DXF" : formatName.ToUpperInvariant();
        var verificationCode = $"E_VERIFY_{errorPrefix}";
        setStage?.Invoke($"VERIFY_TEMP_{errorPrefix}");
        var verified = verifier.Verify(staging.TempPath, format, cancellationToken, expectedLengthUnit);
        if (!verified.Success)
        {
            preserveFailedTemp?.Invoke(staging.TempPath);
            return ExportResult.Fail(
                verified.ErrorCode ?? verificationCode,
                verified.ErrorMessage ?? $"Temporary {formatName} verification failed.");
        }

        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            SafePath.AssertNoReparsePoint(staging.TempPath);
            SafePath.AssertNoReparsePoint(staging.FinalPath);
        }
        catch (InvalidOperationException ex)
        {
            return ExportResult.Fail("E_OUTPUT_PATH", ex.Message);
        }

        if (File.Exists(staging.FinalPath))
            return ExportResult.Fail("E_OUTPUT_RACE", "The reserved output path appeared during export; the existing file was not overwritten.");

        if (staging.UseLongPathStaging)
        {
            try
            {
                CopyToNewFile(staging.TempPath, staging.FinalPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return ExportResult.Fail("E_OUTPUT_COMMIT", $"The verified temporary file could not be committed: {ex.Message}");
            }

            try
            {
                File.Delete(staging.TempPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                log($"{formatName} temp cleanup after commit failed: {staging.TempPath} | {ex.Message}");
            }
        }
        else
        {
            try
            {
                // Same-directory move is atomic on the same volume and never overwrites an existing file.
                File.Move(staging.TempPath, staging.FinalPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return ExportResult.Fail("E_OUTPUT_COMMIT", $"The verified temporary file could not be committed: {ex.Message}");
            }
        }

#if EXPERTEXPORT_RUNTIME_ACCEPTANCE
        if (format == ExportFormat.Dxf &&
            File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ExpertExport", "runtime-acceptance-rollback.flag")) &&
            Interlocked.Exchange(ref s_runtimeAcceptanceRollbackInjected, 1) == 0)
        {
            log("VERIFY_FINAL_INJECTED | runtime acceptance");
            return ExportResult.Fail(
                verificationCode,
                "Injected final verification failure for runtime acceptance.");
        }
#endif

        setStage?.Invoke($"VERIFY_FINAL_{errorPrefix}");
        var finalVerified = verifier.Verify(staging.FinalPath, format, cancellationToken, expectedLengthUnit);
        return finalVerified.Success
            ? ExportResult.Ok(staging.FinalPath)
            : ExportResult.Fail(
                finalVerified.ErrorCode ?? verificationCode,
                finalVerified.ErrorMessage ?? $"Final {formatName} verification failed.");
    }

    private static void CopyToNewFile(string source, string destination)
    {
        var created = false;
        try
        {
            using var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            created = true;
            input.CopyTo(output);
            output.Flush(flushToDisk: true);
        }
        catch
        {
            if (created)
            {
                try { File.Delete(destination); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // Preserve the original commit failure. Cleanup is best-effort.
                }
            }
            throw;
        }
    }

    public static void CleanupStagingPath(string tempPath, string formatName, Action<string> log)
    {
        try
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log($"{formatName} temp cleanup failed: {tempPath} | {ex.Message}");
        }
    }

    private static string GetExtension(ExportFormat format) => format switch
    {
        ExportFormat.Dxf => ".dxf",
        ExportFormat.Step => ".step",
        ExportFormat.Stl => ".stl",
        ExportFormat.Pdf => ".pdf",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported export format.")
    };
}

/// <summary>Reserved final path and the temporary path used by an Inventor export transaction.</summary>
public sealed class ExportStagingPath
{
    public ExportStagingPath(string finalPath, string tempPath, bool useLongPathStaging)
    {
        FinalPath = finalPath;
        TempPath = tempPath;
        UseLongPathStaging = useLongPathStaging;
    }

    public string FinalPath { get; }

    public string TempPath { get; }

    public bool UseLongPathStaging { get; }
}
