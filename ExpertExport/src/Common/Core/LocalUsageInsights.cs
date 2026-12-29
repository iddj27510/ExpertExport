using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace InventorExport.Core;

/// <summary>
/// Local-only usage pattern store. It records aggregate export outcomes and never accepts document paths or names.
/// </summary>
public sealed class LocalUsageInsightsOptions
{
    public string FilePath { get; set; } = ApplicationPaths.LocalInsightsFilePath;
    public int RetentionDays { get; set; } = 90;
    public int MaximumRecords { get; set; } = 50;
    public int MinimumSuggestionSamples { get; set; } = 3;
    public double MinimumFailureRate { get; set; } = 0.40;
    public Func<DateTimeOffset> Clock { get; set; } = () => DateTimeOffset.UtcNow;
}

public sealed class LocalUsageEvent
{
    public string Format { get; set; } = string.Empty;
    public string OutputFolder { get; set; } = string.Empty;
    public string FileNameTemplate { get; set; } = string.Empty;
    public string SourceMode { get; set; } = string.Empty;
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
}

public sealed class LocalUsageContext
{
    public string Format { get; set; } = string.Empty;
    public string OutputFolder { get; set; } = string.Empty;
    public string FileNameTemplate { get; set; } = string.Empty;
    public string SourceMode { get; set; } = string.Empty;
}

public sealed class LocalUsageSuggestion
{
    public bool HasSuggestion { get; set; }
    public bool IsCurrentPattern { get; set; }
    public string Format { get; set; } = string.Empty;
    public string OutputFolder { get; set; } = string.Empty;
    public string FileNameTemplate { get; set; } = string.Empty;
    public string SourceMode { get; set; } = string.Empty;
    public long SampleCount { get; set; }
    public long SuccessCount { get; set; }
    public long FailureCount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string RiskWarning { get; set; } = string.Empty;
}

public sealed class LocalUsageRecord
{
    public string Format { get; set; } = string.Empty;
    public string OutputFolder { get; set; } = string.Empty;
    public string FileNameTemplate { get; set; } = string.Empty;
    public string SourceMode { get; set; } = string.Empty;
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public DateTimeOffset LastUsedUtc { get; set; }

    [JsonIgnore]
    public long SampleCount => (long)SuccessCount + FailureCount;

    [JsonIgnore]
    public string Key => string.Join("\u001f", new[] { Format, OutputFolder, FileNameTemplate, SourceMode });
}

public sealed class LocalUsageInsightsDocument
{
    public int SchemaVersion { get; set; } = 1;
    public List<LocalUsageRecord> Records { get; set; } = new();
}

public sealed class LocalUsageInsightsService
{
    private const int CurrentSchemaVersion = 1;
    private readonly object _sync = new object();
    private readonly LocalUsageInsightsOptions _options;
    private List<LocalUsageRecord> _records = new List<LocalUsageRecord>();

    public LocalUsageInsightsService(LocalUsageInsightsOptions? options = null)
    {
        _options = options ?? new LocalUsageInsightsOptions();
        if (string.IsNullOrWhiteSpace(_options.FilePath))
            throw new ArgumentException("Local insights file path is required.", nameof(options));
        _options.FilePath = Path.GetFullPath(_options.FilePath);
        _options.RetentionDays = Math.Max(1, _options.RetentionDays);
        _options.MaximumRecords = Math.Max(1, _options.MaximumRecords);
        _options.MinimumSuggestionSamples = Math.Max(1, _options.MinimumSuggestionSamples);
        _options.MinimumFailureRate = Math.Max(0.0, Math.Min(1.0, _options.MinimumFailureRate));
        _options.Clock ??= () => DateTimeOffset.UtcNow;
        LoadCore();
    }

    public string? LastWarning { get; private set; }

    public void Record(LocalUsageEvent usage)
    {
        if (usage is null) throw new ArgumentNullException(nameof(usage));
        var success = Math.Max(0, usage.SuccessCount);
        var failure = Math.Max(0, usage.FailureCount);
        if (success == 0 && failure == 0) return;

        var format = NormalizeFormat(usage.Format);
        var folder = NormalizeFolder(usage.OutputFolder);
        if (folder.Length == 0) return;
        var template = NormalizeTemplate(usage.FileNameTemplate);
        var sourceMode = NormalizeSourceMode(usage.SourceMode);

        lock (_sync)
        {
            LoadCore();
            var now = _options.Clock();
            Prune(now);
            var record = _records.FirstOrDefault(candidate =>
                string.Equals(candidate.Format, format, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(candidate.OutputFolder, folder, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(candidate.FileNameTemplate, template, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(candidate.SourceMode, sourceMode, StringComparison.OrdinalIgnoreCase));
            if (record is null)
            {
                record = new LocalUsageRecord
                {
                    Format = format,
                    OutputFolder = folder,
                    FileNameTemplate = template,
                    SourceMode = sourceMode
                };
                _records.Add(record);
            }
            record.SuccessCount = (int)Math.Min(1_000_000L, (long)record.SuccessCount + success);
            record.FailureCount = (int)Math.Min(1_000_000L, (long)record.FailureCount + failure);
            record.LastUsedUtc = now;
            SaveCore();
        }
    }

    public LocalUsageSuggestion GetSuggestion(LocalUsageContext context)
    {
        if (context is null) throw new ArgumentNullException(nameof(context));
        lock (_sync)
        {
            LoadCore();
            var now = _options.Clock();
            Prune(now);
            var currentFolder = NormalizeFolder(context.OutputFolder);
            var currentTemplate = NormalizeTemplate(context.FileNameTemplate);
            var currentFormat = NormalizeFormat(context.Format);
            var currentSourceMode = NormalizeSourceMode(context.SourceMode);

            var best = _records
                .Where(record => record.SampleCount >= _options.MinimumSuggestionSamples)
                .GroupBy(record => record.Key, StringComparer.OrdinalIgnoreCase)
                .Select(group => new LocalUsageRecord
                {
                    Format = group.First().Format,
                    OutputFolder = group.First().OutputFolder,
                    FileNameTemplate = group.First().FileNameTemplate,
                    SourceMode = group.First().SourceMode,
                    SuccessCount = group.Sum(record => record.SuccessCount),
                    FailureCount = group.Sum(record => record.FailureCount),
                    LastUsedUtc = group.Max(record => record.LastUsedUtc)
                })
                .OrderByDescending(record => (record.SuccessCount * 2L) - record.FailureCount)
                .ThenByDescending(record => record.SampleCount)
                .ThenByDescending(record => record.LastUsedUtc)
                .ThenBy(record => record.Key, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();

            var riskRecords = _records.Where(record =>
                currentFolder.Length > 0 &&
                string.Equals(record.OutputFolder, currentFolder, StringComparison.OrdinalIgnoreCase)).ToList();
            var riskSamples = riskRecords.Sum(record => record.SampleCount);
            var riskFailures = riskRecords.Sum(record => record.FailureCount);
            var riskWarning = string.Empty;
            if (riskSamples >= _options.MinimumSuggestionSamples &&
                (double)riskFailures / riskSamples >= _options.MinimumFailureRate)
            {
                riskWarning = $"Risk: {riskFailures} of {riskSamples} recent exports from this output folder failed. Check folder permissions, available space and file locks before retrying.";
            }

            if (best is null)
                return new LocalUsageSuggestion { RiskWarning = riskWarning };

            return new LocalUsageSuggestion
            {
                HasSuggestion = true,
                IsCurrentPattern =
                    string.Equals(best.OutputFolder, currentFolder, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(best.FileNameTemplate, currentTemplate, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(best.Format, currentFormat, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(best.SourceMode, currentSourceMode, StringComparison.OrdinalIgnoreCase),
                Format = best.Format,
                OutputFolder = best.OutputFolder,
                FileNameTemplate = best.FileNameTemplate,
                SourceMode = best.SourceMode,
                SampleCount = best.SampleCount,
                SuccessCount = best.SuccessCount,
                FailureCount = best.FailureCount,
                Reason = $"Based on {best.SampleCount} local exports: {best.SuccessCount} successful, {best.FailureCount} failed.",
                RiskWarning = riskWarning
            };
        }
    }

    public void Clear()
    {
        lock (_sync)
        {
            _records.Clear();
            if (File.Exists(_options.FilePath)) File.Delete(_options.FilePath);
            var directory = Path.GetDirectoryName(_options.FilePath);
            if (!string.IsNullOrEmpty(directory) && Directory.Exists(directory))
            {
                foreach (var backup in Directory.GetFiles(directory, Path.GetFileName(_options.FilePath) + ".corrupt.*.bak"))
                    File.Delete(backup);
            }
            LastWarning = null;
        }
    }

    private void Prune(DateTimeOffset now)
    {
        var cutoff = now.AddDays(-_options.RetentionDays);
        _records.RemoveAll(record => record.LastUsedUtc < cutoff || record.SampleCount <= 0);
        if (_records.Count <= _options.MaximumRecords) return;
        _records = _records
            .OrderByDescending(record => record.LastUsedUtc)
            .ThenByDescending(record => record.SampleCount)
            .Take(_options.MaximumRecords)
            .ToList();
    }

    private void LoadCore()
    {
        _records = new List<LocalUsageRecord>();
        LastWarning = null;
        if (!File.Exists(_options.FilePath)) return;
        try
        {
            var document = JsonConvert.DeserializeObject<LocalUsageInsightsDocument>(File.ReadAllText(_options.FilePath));
            if (document is null) return;
            if (document.SchemaVersion > CurrentSchemaVersion)
            {
                LastWarning = "Local insights were written by a newer schema and were ignored.";
                return;
            }
            _records = (document.Records ?? new List<LocalUsageRecord>())
                .Where(IsValidRecord)
                .Select(record => new LocalUsageRecord
                {
                    Format = NormalizeFormat(record.Format),
                    OutputFolder = NormalizeFolder(record.OutputFolder),
                    FileNameTemplate = NormalizeTemplate(record.FileNameTemplate),
                    SourceMode = NormalizeSourceMode(record.SourceMode),
                    SuccessCount = Math.Max(0, record.SuccessCount),
                    FailureCount = Math.Max(0, record.FailureCount),
                    LastUsedUtc = record.LastUsedUtc
                })
                .Where(record => record.OutputFolder.Length > 0 && record.LastUsedUtc != DateTimeOffset.MinValue)
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            LastWarning = "Local insights could not be loaded; a corrupt-file backup was attempted. " + ex.Message;
            BackupCorruptFile();
        }
    }

    private void SaveCore()
    {
        var directory = Path.GetDirectoryName(_options.FilePath);
        if (string.IsNullOrEmpty(directory)) throw new InvalidOperationException("Local insights path has no parent directory.");
        Directory.CreateDirectory(directory);
        var document = new LocalUsageInsightsDocument
        {
            SchemaVersion = CurrentSchemaVersion,
            Records = _records
        };
        var tempPath = _options.FilePath + ".tmp-" + Guid.NewGuid().ToString("N");
        var backupPath = _options.FilePath + ".bak-" + Guid.NewGuid().ToString("N");
        try
        {
            using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)))
                writer.Write(JsonConvert.SerializeObject(document, Formatting.Indented));
            using (var stream = new FileStream(tempPath, FileMode.Open, FileAccess.Write, FileShare.None))
                stream.Flush(flushToDisk: true);
            if (File.Exists(_options.FilePath))
                File.Replace(tempPath, _options.FilePath, backupPath, ignoreMetadataErrors: true);
            else
                File.Move(tempPath, _options.FilePath);
            if (File.Exists(backupPath)) File.Delete(backupPath);
        }
        finally
        {
            if (File.Exists(tempPath)) File.Delete(tempPath);
            if (File.Exists(backupPath)) File.Delete(backupPath);
        }
    }

    private void BackupCorruptFile()
    {
        try
        {
            var backup = _options.FilePath + ".corrupt." + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff") + ".bak";
            File.Copy(_options.FilePath, backup, overwrite: false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LastWarning += " Corrupt-file backup failed: " + ex.Message;
        }
    }

    private static bool IsValidRecord(LocalUsageRecord? record)
    {
        return record is not null &&
               !string.IsNullOrWhiteSpace(record.OutputFolder) &&
               record.SuccessCount >= 0 &&
               record.FailureCount >= 0;
    }

    private static string NormalizeFormat(string? format)
    {
        var value = (format ?? string.Empty).Trim().ToUpperInvariant();
        return value switch
        {
            "STEP" or "STEP AP214" or "AP214" => "STEP AP214",
            "PDF" => "PDF",
            _ => "DXF"
        };
    }

    private static string NormalizeTemplate(string? template)
    {
        var value = (template ?? string.Empty).Trim();
        return value.Length == 0 ? "{doc:Name}" : value;
    }

    private static string NormalizeSourceMode(string? sourceMode)
    {
        var value = (sourceMode ?? string.Empty).Trim().ToUpperInvariant();
        return value.Length == 0 ? "UNKNOWN" : value;
    }

    private static string NormalizeFolder(string? folder)
    {
        if (folder is null) return string.Empty;
        var trimmed = folder.Trim();
        if (trimmed.Length == 0) return string.Empty;
        try { return Path.GetFullPath(trimmed.Trim('"')); }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return string.Empty;
        }
    }
}