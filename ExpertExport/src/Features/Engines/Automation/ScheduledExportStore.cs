using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using InventorExport.Core;

namespace InventorExport.Engines;

/// <summary>Atomic JSON store for scheduled exports.</summary>
public sealed class ScheduledExportStore
{
    private readonly object _sync = new object();
    private readonly string _path;
    private List<ScheduledExportDefinition> _schedules = new();

    public ScheduledExportStore(string? path = null)
    {
        var overridePath = Environment.GetEnvironmentVariable("EXPERTEXPORT_SCHEDULE_PATH");
        _path = Path.GetFullPath(path ?? (string.IsNullOrWhiteSpace(overridePath)
            ? ApplicationPaths.ScheduledExportsFilePath
            : overridePath));
        LoadCore();
    }

    public string FilePath => _path;
    public event Action? Changed;

    public IReadOnlyList<ScheduledExportDefinition> GetSchedules()
    {
        lock (_sync)
            return _schedules.OrderBy(schedule => schedule.RunAtUtc).ToArray();
    }

    public ScheduledExportDefinition Save(ScheduledExportDefinition schedule)
    {
        if (schedule is null) throw new ArgumentNullException(nameof(schedule));
        if (string.IsNullOrWhiteSpace(schedule.Name)) throw new ArgumentException("Schedule name is required.", nameof(schedule));
        lock (_sync)
        {
            var copy = schedule.Clone();
            copy.Id = string.IsNullOrWhiteSpace(copy.Id) ? Guid.NewGuid().ToString("N") : copy.Id;
            copy.UpdatedUtc = DateTimeOffset.UtcNow;
            var index = _schedules.FindIndex(existing => existing.Id == copy.Id);
            if (index >= 0) _schedules[index] = copy;
            else _schedules.Add(copy);
            SaveCore();
            Changed?.Invoke();
            return copy.Clone();
        }
    }

    public bool Delete(string id)
    {
        lock (_sync)
        {
            var removed = _schedules.RemoveAll(schedule => schedule.Id == id);
            if (removed == 0) return false;
            SaveCore();
            Changed?.Invoke();
            return true;
        }
    }

    private void LoadCore()
    {
        if (!File.Exists(_path)) return;
        try
        {
            using var stream = File.OpenRead(_path);
            var serializer = new DataContractJsonSerializer(typeof(List<ScheduledExportDefinition>));
            _schedules = serializer.ReadObject(stream) as List<ScheduledExportDefinition> ?? new List<ScheduledExportDefinition>();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or SerializationException)
        {
            var corrupt = _path + ".corrupt-" + DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            try { File.Move(_path, corrupt); }
            catch (Exception moveError) when (moveError is IOException or UnauthorizedAccessException)
            {
                // Keep the corrupt file in place; the in-memory empty store remains usable.
            }
            _schedules = new List<ScheduledExportDefinition>();
        }
    }

    private void SaveCore()
    {
        var directory = Path.GetDirectoryName(_path)!;
        Directory.CreateDirectory(directory);
        var temp = _path + ".tmp-" + Guid.NewGuid().ToString("N");
        var backup = _path + ".bak-" + Guid.NewGuid().ToString("N");
        try
        {
            string json;
            using (var stream = new MemoryStream())
            {
                var serializer = new DataContractJsonSerializer(typeof(List<ScheduledExportDefinition>));
                serializer.WriteObject(stream, _schedules);
                json = Encoding.UTF8.GetString(stream.ToArray());
            }
            File.WriteAllText(temp, json, new UTF8Encoding(false));
            if (File.Exists(_path)) File.Replace(temp, _path, backup, ignoreMetadataErrors: true);
            else File.Move(temp, _path);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }
}
