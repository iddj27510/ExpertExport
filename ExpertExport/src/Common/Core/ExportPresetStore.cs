using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace InventorExport.Core;

/// <summary>
/// Atomic JSON-backed preset storage. Invalid entries are rejected and corrupt files are backed up.
/// </summary>
public sealed class ExportPresetStore
{
    private const int CurrentSchemaVersion = 1;
    private readonly object _sync = new object();
    private readonly string _filePath;
    private List<ExportPreset> _presets = new();

    public ExportPresetStore(string? filePath = null)
    {
        _filePath = Path.GetFullPath(filePath ?? ApplicationPaths.PresetsFilePath);
        LoadCore();
    }

    public string FilePath => _filePath;

    public string? LastLoadWarning { get; private set; }

    public IReadOnlyList<ExportPreset> Presets
    {
        get
        {
            lock (_sync)
                return _presets.Select(preset => preset.Clone()).ToArray();
        }
    }

    public ExportPreset? Get(string name)
    {
        var normalized = NormalizeName(name);
        lock (_sync)
            return _presets.FirstOrDefault(preset =>
                string.Equals(preset.Name, normalized, StringComparison.OrdinalIgnoreCase))?.Clone();
    }

    public void SavePreset(ExportPreset preset)
    {
        if (preset is null)
            throw new ArgumentNullException(nameof(preset));
        var copy = preset.Clone();
        copy.Validate();
        var normalized = NormalizeName(copy.Name);
        copy.Name = normalized;
        copy.UpdatedAtUtc = DateTimeOffset.UtcNow;

        lock (_sync)
        {
            var candidate = _presets.ToList();
            var index = candidate.FindIndex(existing =>
                string.Equals(existing.Name, normalized, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
                candidate[index] = copy;
            else
                candidate.Add(copy);
            candidate = candidate.OrderBy(existing => existing.Name, StringComparer.OrdinalIgnoreCase).ToList();
            SaveCore(candidate);
            _presets = candidate;
        }
    }

    public bool DeletePreset(string name)
    {
        var normalized = NormalizeName(name);
        lock (_sync)
        {
            var index = _presets.FindIndex(existing =>
                string.Equals(existing.Name, normalized, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
                return false;
            var candidate = _presets.Where((_, presetIndex) => presetIndex != index).ToList();
            SaveCore(candidate);
            _presets = candidate;
            return true;
        }
    }

    public string ClearAll()
    {
        lock (_sync)
        {
            var backupPath = _filePath + ".before-reset-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff") + "-" + Guid.NewGuid().ToString("N");
            if (File.Exists(_filePath))
                File.Copy(_filePath, backupPath, false);
            var candidate = new List<ExportPreset>();
            SaveCore(candidate);
            _presets = candidate;
            return File.Exists(backupPath) ? backupPath : string.Empty;
        }
    }

    private void LoadCore()
    {
        LastLoadWarning = null;
        if (!File.Exists(_filePath))
            return;

        try
        {
            var root = JObject.Parse(File.ReadAllText(_filePath));
            var schema = root.Value<int?>("SchemaVersion") ?? 0;
            if (root["Presets"] is not JArray array)
                throw new JsonException("Presets array is missing.");

            var loaded = new List<ExportPreset>();
            foreach (var token in array)
            {
                if (token is not JObject item)
                    continue;
                var preset = item.ToObject<ExportPreset>();
                if (preset is null)
                    continue;
                try
                {
                    preset.Validate();
                    loaded.Add(preset);
                }
                catch (ArgumentException)
                {
                    LastLoadWarning = "One or more invalid presets were ignored.";
                }
            }

            _presets = loaded
                .GroupBy(preset => preset.Name, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.Last())
                .OrderBy(preset => preset.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (schema > CurrentSchemaVersion)
                LastLoadWarning = "Presets were written by a newer schema; unknown values were preserved.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            _presets = new List<ExportPreset>();
            LastLoadWarning = "Presets could not be loaded; an empty preset list is active. " + ex.Message;
            BackupCorruptFile();
        }
    }

    private void SaveCore(IReadOnlyList<ExportPreset> presets)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (string.IsNullOrEmpty(directory))
            throw new InvalidOperationException("Preset path has no parent directory.");
        Directory.CreateDirectory(directory);

        var root = new JObject
        {
            ["SchemaVersion"] = CurrentSchemaVersion,
            ["Presets"] = JArray.FromObject(presets)
        };
        var tempPath = _filePath + ".tmp-" + Guid.NewGuid().ToString("N");
        var backupPath = _filePath + ".bak-" + Guid.NewGuid().ToString("N");
        try
        {
            using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)))
                writer.Write(root.ToString(Formatting.Indented));

            using (var stream = new FileStream(tempPath, FileMode.Open, FileAccess.Write, FileShare.None))
                stream.Flush(flushToDisk: true);

            if (File.Exists(_filePath))
                File.Replace(tempPath, _filePath, backupPath, ignoreMetadataErrors: true);
            else
                File.Move(tempPath, _filePath);

            if (File.Exists(backupPath))
                File.Delete(backupPath);
        }
        finally
        {
            if (File.Exists(tempPath))
                File.Delete(tempPath);
            if (File.Exists(backupPath))
                File.Delete(backupPath);
        }
    }

    private void BackupCorruptFile()
    {
        try
        {
            var backup = _filePath + ".corrupt." + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff") + ".bak";
            File.Copy(_filePath, backup, overwrite: false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LastLoadWarning += " Corrupt-file backup failed: " + ex.Message;
        }
    }

    private static string NormalizeName(string name)
    {
        var normalized = (name ?? string.Empty).Trim();
        if (normalized.Length is < 1 or > 64)
            throw new ArgumentException("Preset name must contain 1 to 64 characters.", nameof(name));
        return normalized;
    }
}