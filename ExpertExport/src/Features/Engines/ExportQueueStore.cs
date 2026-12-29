using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using InventorExport.Core.Automation;
using InventorExport.Core;

namespace InventorExport.Engines;

/// <summary>UI queue facade over the canonical SQLite automation inbox.</summary>
public sealed class ExportQueueStore
{
    private readonly AutomationJobStore _store;
    private readonly string _legacyJsonPath;

    public ExportQueueStore(string? path = null)
    {
        var overridePath = Environment.GetEnvironmentVariable("EXPERTEXPORT_QUEUE_PATH");
        _legacyJsonPath = Path.GetFullPath(path ?? (string.IsNullOrWhiteSpace(overridePath)
            ? ApplicationPaths.ExportQueueFilePath
            : overridePath));
        _store = path is null && string.IsNullOrWhiteSpace(overridePath)
            ? new AutomationJobStore()
            : new AutomationJobStore(Path.ChangeExtension(_legacyJsonPath, ".db"));
        MigrateLegacyJson();
    }

    public string FilePath => _store.FilePath;
    public event Action? Changed;

    public IReadOnlyList<ExportQueueItem> GetItems() => _store.GetRecent(RuntimeDefaults.AutomationMaxRecentJobLimit).Select(ToQueueItem).ToArray();

    public bool Enqueue(ExportQueueItem item)
    {
        if (item is null) throw new ArgumentNullException(nameof(item));
        var sourcePath = NormalizeForComparison(item.SourcePath);
        var outputFolder = NormalizeForComparison(item.OutputFolder);
        if (GetItems().Any(existing =>
                string.Equals(existing.SourcePath, sourcePath, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(existing.OutputFolder, outputFolder, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(existing.Format, item.Format, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(existing.TargetLengthUnit ?? "Document units", item.TargetLengthUnit ?? "Document units", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(existing.OccurrencePath ?? string.Empty, item.OccurrencePath ?? string.Empty, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(existing.ModelState ?? string.Empty, item.ModelState ?? string.Empty, StringComparison.OrdinalIgnoreCase) &&
                existing.Status is "Pending" or "Processing"))
            return false;

        item.Id = string.IsNullOrWhiteSpace(item.Id) ? Guid.NewGuid().ToString("N") : item.Id;
        var key = "manual-" + item.Id;
        _store.Submit(new AutomationJobRequest
        {
            IdempotencyKey = key,
            SourcePath = item.SourcePath,
            DisplayName = item.DisplayName,
            OccurrencePath = item.OccurrencePath,
            ScopeRoot = item.ScopeRoot,
            OutputFolder = item.OutputFolder,
            OutputLayout = item.OutputLayout,
            FileNameTemplate = item.FileNameTemplate,
            Format = item.Format,
            TargetLengthUnit = item.TargetLengthUnit,
            CollisionMode = item.CollisionMode,
            DxfVersion = item.DxfVersion,
            KeepFlatPattern = item.KeepFlatPattern,
            OuterProfileLayer = item.OuterProfileLayer,
            InteriorProfilesLayer = item.InteriorProfilesLayer,
            ModelState = item.ModelState,
            AutomationProfileId = item.AutomationProfileId,
            DeliveryMode = item.DeliveryMode,
            PackageName = item.PackageName,
            DeliveryGroupId = item.DeliveryGroupId
        });
        var saved = _store.GetRecent(RuntimeDefaults.AutomationMaxRecentJobLimit).FirstOrDefault(job => job.IdempotencyKey == key);
        if (saved is not null) item.Id = saved.Id;
        Changed?.Invoke();
        return true;
    }

    public bool MarkProcessing(string id)
    {
        var result = _store.Claim(id) is not null;
        if (result) Changed?.Invoke();
        return result;
    }

    public void MarkSucceeded(string id, string outputPath)
    {
        if (_store.MarkSucceeded(id, outputPath)) Changed?.Invoke();
    }

    public void MarkFailed(string id, string error)
    {
        if (_store.MarkFailed(id, error)) Changed?.Invoke();
    }

    public int RetryFailed()
    {
        var count = _store.RetryFailed();
        if (count > 0) Changed?.Invoke();
        return count;
    }

    public bool Remove(string id)
    {
        var removed = _store.Remove(id);
        if (removed) Changed?.Invoke();
        return removed;
    }

    public int ClearCompleted()
    {
        var count = _store.ClearCompleted();
        if (count > 0) Changed?.Invoke();
        return count;
    }

    private void MigrateLegacyJson()
    {
        if (!File.Exists(_legacyJsonPath)) return;
        try
        {
            List<ExportQueueItem> loaded;
            using (var stream = File.OpenRead(_legacyJsonPath))
            {
                var serializer = new DataContractJsonSerializer(typeof(List<ExportQueueItem>));
                loaded = serializer.ReadObject(stream) as List<ExportQueueItem> ?? new List<ExportQueueItem>();
            }
            foreach (var item in loaded)
            {
                var key = "legacy-" + item.Id;
                if (_store.GetRecent(RuntimeDefaults.AutomationMaxRecentJobLimit).Any(job => job.IdempotencyKey == key)) continue;
                _store.Submit(new AutomationJobRequest
                {
                    IdempotencyKey = key,
                    SourcePath = item.SourcePath,
                    DisplayName = item.DisplayName,
                    OccurrencePath = item.OccurrencePath,
                    ScopeRoot = item.ScopeRoot,
                    OutputFolder = item.OutputFolder,
                    OutputLayout = item.OutputLayout,
                    FileNameTemplate = item.FileNameTemplate,
                    Format = item.Format,
                    TargetLengthUnit = item.TargetLengthUnit,
                    CollisionMode = item.CollisionMode,
                    DxfVersion = item.DxfVersion,
                    KeepFlatPattern = item.KeepFlatPattern,
                    OuterProfileLayer = item.OuterProfileLayer,
                    InteriorProfilesLayer = item.InteriorProfilesLayer,
                    ModelState = item.ModelState,
                    AutomationProfileId = item.AutomationProfileId,
                    DeliveryMode = item.DeliveryMode,
                    PackageName = item.PackageName,
                    DeliveryGroupId = item.DeliveryGroupId
                });
            }
            var archived = _legacyJsonPath + ".migrated-" + DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            File.Move(_legacyJsonPath, archived);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SerializationException)
        {
            var corrupt = _legacyJsonPath + ".corrupt-" + DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            try { File.Move(_legacyJsonPath, corrupt); }
            catch (Exception moveError) when (moveError is IOException or UnauthorizedAccessException)
            {
                // Legacy data remains untouched when the corrupted file cannot be archived.
            }
        }
    }

    private static string NormalizeForComparison(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        var trimmed = value!.Trim().Trim('"');
        try
        {
            var full = Path.GetFullPath(trimmed);
            var normalized = full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return normalized.Length == 2 && normalized[1] == ':' ? full : normalized;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return trimmed;
        }
    }

    private static ExportQueueItem ToQueueItem(AutomationJob job) => new()
    {
        Id = job.Id,
        SourcePath = job.SourcePath,
        DisplayName = string.IsNullOrWhiteSpace(job.DisplayName) ? Path.GetFileNameWithoutExtension(job.SourcePath) : job.DisplayName,
        OccurrencePath = job.OccurrencePath,
        ScopeRoot = job.ScopeRoot,
        OutputFolder = job.OutputFolder,
        OutputLayout = job.OutputLayout,
        FileNameTemplate = job.FileNameTemplate,
        Format = job.Format,
        TargetLengthUnit = job.TargetLengthUnit,
        CollisionMode = job.CollisionMode,
        DxfVersion = job.DxfVersion,
        KeepFlatPattern = job.KeepFlatPattern,
        OuterProfileLayer = job.OuterProfileLayer,
        InteriorProfilesLayer = job.InteriorProfilesLayer,
        ModelState = job.ModelState,
        AutomationProfileId = job.AutomationProfileId,
        DeliveryMode = job.DeliveryMode,
        PackageName = job.PackageName,
        DeliveryGroupId = job.DeliveryGroupId,
        Status = job.Status,
        Attempts = job.Attempts,
        LastError = job.LastError,
        LastOutputPath = job.LastOutputPath,
        CreatedUtc = job.CreatedUtc,
        UpdatedUtc = job.UpdatedUtc
    };
}
