using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class ExportBatchManifestServiceTests
{
    [Fact]
    public void WriteCreatesManifestWithOutputHashAndVerificationState()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Manifest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var output = Path.Combine(root, "part.dxf");
            File.WriteAllText(output, "DXF test content", new UTF8Encoding(false));
            var manifest = new ExportBatchManifest
            {
                BatchId = "batch-1",
                CreatedUtc = DateTimeOffset.UtcNow,
                CompletedUtc = DateTimeOffset.UtcNow,
                OutputFolder = root,
                RunLabel = "DXF export",
                Result = "PASS",
                Items = new[]
                {
                    new ExportBatchManifestItem
                    {
                        SourcePath = "C:\\src\\part.ipt",
                        OutputPath = output,
                        Format = "DXF",
                        ModelState = "Sheet Metal",
                        TimestampUtc = DateTimeOffset.UtcNow,
                        Status = "Success",
                        VerificationStatus = "Verified",
                        VerificationMessage = "Geometry sanity PASS"
                    }
                }
            };

            var path = new ExportBatchManifestService().Write(manifest);
            var json = File.ReadAllText(path);

            Assert.Contains("\"schema_version\": 1", json);
            Assert.Contains("\"batch_id\": \"batch-1\"", json);
            Assert.Contains("\"source_path\": \"C:\\\\src\\\\part.ipt\"", json);
            Assert.Contains("\"sha256\": \"" + ComputeSha256(output) + "\"", json);
            Assert.Contains("\"verification_status\": \"Verified\"", json);
            Assert.Contains("\"verification_message\": \"Geometry sanity PASS\"", json);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    [Fact]
    public void WriteOverwritesSameBatchAndUpdatesVerification()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Manifest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var item = new ExportBatchManifestItem
            {
                SourcePath = "source.ipt",
                Status = "Success",
                VerificationStatus = "NotRun"
            };
            var manifest = new ExportBatchManifest
            {
                BatchId = "batch-2",
                CreatedUtc = DateTimeOffset.UtcNow,
                CompletedUtc = DateTimeOffset.UtcNow,
                OutputFolder = root,
                Result = "PASS",
                Items = new[] { item }
            };
            var service = new ExportBatchManifestService();
            var firstPath = service.Write(manifest);

            item.VerificationStatus = "Failed";
            item.VerificationMessage = "E_VERIFY_TEST";
            manifest.VerificationCompletedUtc = DateTimeOffset.UtcNow;
            var secondPath = service.Write(manifest);
            var json = File.ReadAllText(secondPath);

            Assert.Equal(firstPath, secondPath);
            Assert.Contains("\"verification_status\": \"Failed\"", json);
            Assert.Contains("\"verification_completed_utc\": \"", json);
            Assert.Empty(Directory.GetFiles(root, ".ExpertExport_Manifest_*.tmp"));
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    [Fact]
    public void WriteLeavesHashEmptyForFailedItem()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-Manifest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var manifest = new ExportBatchManifest
            {
                BatchId = "batch-3",
                CreatedUtc = DateTimeOffset.UtcNow,
                CompletedUtc = DateTimeOffset.UtcNow,
                OutputFolder = root,
                Result = "FAIL",
                Items = new[]
                {
                    new ExportBatchManifestItem
                    {
                        SourcePath = "missing.ipt",
                        OutputPath = Path.Combine(root, "missing.dxf"),
                        Format = "DXF",
                        Status = "Failed",
                        ErrorCode = "E_EXPORT_TEST",
                        ErrorMessage = "Test failure"
                    }
                }
            };

            var path = new ExportBatchManifestService().Write(manifest);
            var json = File.ReadAllText(path);

            Assert.Contains("\"sha256\": \"\"", json);
            Assert.Contains("\"error_code\": \"E_EXPORT_TEST\"", json);
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    private static string ComputeSha256(string path)
    {
        using var stream = File.OpenRead(path);
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty).ToUpperInvariant();
    }
}