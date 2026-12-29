using System;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace InventorExport.Engines;

/// <summary>Writes a local per-batch export manifest with output hashes and verification state.</summary>
public sealed class ExportBatchManifestService
{
    public string Write(ExportBatchManifest manifest)
    {
        if (manifest is null) throw new ArgumentNullException(nameof(manifest));
        if (string.IsNullOrWhiteSpace(manifest.OutputFolder)) throw new ArgumentException("Output folder is required.", nameof(manifest));
        if (string.IsNullOrWhiteSpace(manifest.BatchId)) throw new ArgumentException("Batch id is required.", nameof(manifest));
        if (manifest.BatchId.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException("Batch id contains invalid file name characters.", nameof(manifest));

        Directory.CreateDirectory(manifest.OutputFolder);
        foreach (var item in manifest.Items)
        {
            if (item is null) continue;
            if (string.Equals(item.Status, "Success", StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(item.OutputPath) &&
                File.Exists(item.OutputPath))
            {
                item.Length = new FileInfo(item.OutputPath).Length;
                item.Sha256 = ComputeSha256(item.OutputPath);
            }
        }

        var path = Path.Combine(manifest.OutputFolder, "ExpertExport-ExportManifest-" + manifest.BatchId + ".json");
        var temp = Path.Combine(manifest.OutputFolder, ".ExpertExport_Manifest_" + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            File.WriteAllText(temp, BuildJson(manifest), new UTF8Encoding(false));
            if (File.Exists(path))
                File.Replace(temp, path, null);
            else
                File.Move(temp, path);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
        return path;
    }

    private static string BuildJson(ExportBatchManifest manifest)
    {
        var text = new StringBuilder();
        text.AppendLine("{");
        text.AppendLine("  \"schema_version\": " + manifest.SchemaVersion.ToString(CultureInfo.InvariantCulture) + ",");
        text.AppendLine("  \"batch_id\": " + JsonString(manifest.BatchId) + ",");
        text.AppendLine("  \"created_utc\": " + JsonString(manifest.CreatedUtc.ToString("o")) + ",");
        text.AppendLine("  \"completed_utc\": " + JsonString(manifest.CompletedUtc.ToString("o")) + ",");
        text.AppendLine("  \"verification_completed_utc\": " + (manifest.VerificationCompletedUtc is null ? "null" : JsonString(manifest.VerificationCompletedUtc.Value.ToString("o"))) + ",");
        text.AppendLine("  \"output_folder\": " + JsonString(manifest.OutputFolder) + ",");
        text.AppendLine("  \"run_label\": " + JsonString(manifest.RunLabel) + ",");
        text.AppendLine("  \"result\": " + JsonString(manifest.Result) + ",");
        text.AppendLine("  \"items\": [");
        var items = manifest.Items;
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            text.Append("    { \"source_path\": " + JsonString(item.SourcePath) +
                ", \"output_path\": " + JsonString(item.OutputPath) +
                ", \"format\": " + JsonString(item.Format) +
                ", \"model_state\": " + JsonString(item.ModelState) +
                ", \"length\": " + item.Length.ToString(CultureInfo.InvariantCulture) +
                ", \"sha256\": " + JsonString(item.Sha256) +
                ", \"timestamp_utc\": " + JsonString(item.TimestampUtc.ToString("o")) +
                ", \"status\": " + JsonString(item.Status) +
                ", \"error_code\": " + JsonString(item.ErrorCode) +
                ", \"error_message\": " + JsonString(item.ErrorMessage) +
                ", \"verification_status\": " + JsonString(item.VerificationStatus) +
                ", \"verification_message\": " + JsonString(item.VerificationMessage) + " }");
            text.AppendLine(i == items.Count - 1 ? string.Empty : ",");
        }
        text.AppendLine("  ]");
        text.AppendLine("}");
        return text.ToString();
    }

    private static string JsonString(string? value)
    {
        var text = new StringBuilder("\"");
        foreach (var c in value ?? string.Empty)
        {
            switch (c)
            {
                case '"': text.Append("\\\""); break;
                case '\\': text.Append("\\\\"); break;
                case '\r': text.Append("\\r"); break;
                case '\n': text.Append("\\n"); break;
                case '\t': text.Append("\\t"); break;
                default:
                    if (char.IsControl(c)) text.Append("\\u" + ((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    else text.Append(c);
                    break;
            }
        }
        return text.Append('"').ToString();
    }

    private static string ComputeSha256(string path)
    {
        using var stream = File.OpenRead(path);
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty).ToUpperInvariant();
    }
}