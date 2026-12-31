using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Telemetry;
using Newtonsoft.Json.Linq;

namespace InventorExport.Core;

/// <summary>
/// JSON-backed settings with Project > User > Machine precedence.
/// All mutations and writes are serialized; a failed write leaves the old file intact.
/// </summary>
public sealed class UserSettings
{
    private const int CurrentSchemaVersion = 1;
    private const int MaximumRecentFolders = 5;
    private readonly object _sync = new object();
    private readonly string _filePath;
    private JObject _levels;
    private string _projectId;

    public UserSettings(string? filePath = null, string projectId = "default")
    {
        _filePath = Path.GetFullPath(filePath ?? ApplicationPaths.SettingsFilePath);
        _projectId = string.IsNullOrWhiteSpace(projectId) ? "default" : projectId.Trim();
        _levels = CreateDefaults(_projectId);
        Load();
    }

    public string FilePath => _filePath;

    public string? LastLoadWarning { get; private set; }

    public int SchemaVersion => GetValue<int>("SchemaVersion", CurrentSchemaVersion);

    public string UserLevel => GetValue<string>("UserLevel", "STANDARD") ?? "STANDARD";

    public string OutputFolder => GetValue<string>("OutputFolder", string.Empty) ?? string.Empty;

    public string FileNameTemplate => GetValue<string>("FileNameTemplate", "{doc:Name}") ?? "{doc:Name}";

    public string CollisionMode => GetValue<string>("CollisionMode", "VERSION") ?? "VERSION";

    public string SourceMode => GetValue<string>("SourceMode", "DOC") ?? "DOC";

    public string SourceFolder => GetValue<string>("SourceFolder", string.Empty) ?? string.Empty;

    public bool IncludeSubfolders => GetValue<bool>("IncludeSubfolders", false);

    public bool IncludeAssemblies => GetValue<bool>("IncludeAssemblies", false);

    public bool AutoCollect => GetValue<bool>("AutoCollect", true);

    public bool SessionHistoryEnabled => GetValue<bool>("SessionHistoryEnabled", false);

    public bool LocalInsightsEnabled => GetValue<bool>("LocalInsightsEnabled", true);

    public bool LocalInsightsNoticeAcknowledged => GetValue<bool>("LocalInsightsNoticeAcknowledged", false);

    public bool KeepFlatPattern => GetValue<bool>("KeepFlatPattern", false);

    public bool EnableLogging => GetValue<bool>("EnableLogging", false);

    public LocalLogLevel LogLevel
    {
        get
        {
            var stored = GetValue<string>("LogLevel", LocalLogLevel.Info.ToString()) ?? LocalLogLevel.Info.ToString();
            return Enum.TryParse(stored, true, out LocalLogLevel level) && Enum.IsDefined(typeof(LocalLogLevel), level)
                ? level
                : LocalLogLevel.Info;
        }
    }

    public TelemetryLevel TelemetryLevel
    {
        get
        {
            var stored = GetValue<string>("TelemetryLevel", TelemetryLevel.EssentialAnonymous.ToString()) ?? TelemetryLevel.EssentialAnonymous.ToString();
            return Enum.TryParse(stored, true, out TelemetryLevel level) && Enum.IsDefined(typeof(TelemetryLevel), level)
                ? level
                : TelemetryLevel.EssentialAnonymous;
        }
    }

    public bool OnboardingCompleted => GetValue<bool>("OnboardingCompleted", false);

    public string DxfVersion => GetValue<string>("DxfVersion", "2018") ?? "2018";

    public string ZipCompression
    {
        get
        {
            var value = (GetValue<string>("ZipCompression", "OPTIMAL") ?? "OPTIMAL").Trim().ToUpperInvariant();
            return value is "FASTEST" or "NONE" ? value : "OPTIMAL";
        }
    }

    public string OuterProfileLayer => GetValue<string>("OuterProfileLayer", "0") ?? "0";

    public string InteriorProfilesLayer => GetValue<string>("InteriorProfilesLayer", "0") ?? "0";

    public IReadOnlyList<string> RecentFolders
    {
        get
        {
            lock (_sync)
            {
                var token = FindToken("RecentFolders");
                if (token is not JArray array)
                    return Array.Empty<string>();

                return array.Values<string>()
                    .Where(path => !string.IsNullOrWhiteSpace(path))
                    .Select(NormalizeFolder)
                    .Where(path => path.Length > 0)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(MaximumRecentFolders)
                    .ToArray();
            }
        }
    }

    public T GetValue<T>(string key, T defaultValue)
    {
        lock (_sync)
        {
            var token = FindToken(key);
            if (token is null || token.Type == JTokenType.Null)
                return defaultValue;

            try
            {
                return token.ToObject<T>() ?? defaultValue;
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException or InvalidCastException)
            {
                return defaultValue;
            }
        }
    }

    public void SetValue(string level, string key, object? value)
    {
        var normalizedLevel = NormalizeLevel(level);
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Setting key is required.", nameof(key));

        lock (_sync)
        {
            var target = GetOrCreateLevel(normalizedLevel);
            target[key] = value is null ? JValue.CreateNull() : JToken.FromObject(value);
            if (string.Equals(key, "ProjectId", StringComparison.OrdinalIgnoreCase) &&
                value is string id && !string.IsNullOrWhiteSpace(id))
                _projectId = id.Trim();
        }
    }

    public void SetUserLevel(string level)
    {
        var normalized = level.Trim().ToUpperInvariant();
        if (normalized is not ("BASIC" or "STANDARD" or "ADVANCED"))
            throw new ArgumentOutOfRangeException(nameof(level), "Allowed levels: BASIC, STANDARD, ADVANCED.");
        SetValue("User", "UserLevel", normalized);
    }

    public void AddRecentFolder(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder))
            return;

        var normalized = NormalizeFolder(folder);
        if (normalized.Length == 0)
            return;

        var folders = RecentFolders.Where(path => !string.Equals(path, normalized, StringComparison.OrdinalIgnoreCase))
            .Prepend(normalized)
            .Take(MaximumRecentFolders)
            .ToArray();
        SetValue("User", "RecentFolders", folders);
    }

    public void Reload()
    {
        lock (_sync)
            LoadCore();
    }

    public string ResetToDefaults()
    {
        lock (_sync)
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (string.IsNullOrEmpty(directory))
                throw new InvalidOperationException("Settings path has no parent directory.");
            Directory.CreateDirectory(directory);

            var backupPath = _filePath + ".before-reset-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff") + "-" + Guid.NewGuid().ToString("N");
            if (File.Exists(_filePath))
                File.Copy(_filePath, backupPath, false);

            var previous = _levels;
            var previousProjectId = _projectId;
            try
            {
                _levels = CreateDefaults(_projectId);
                Save();
                return File.Exists(backupPath) ? backupPath : string.Empty;
            }
            catch
            {
                _levels = previous;
                _projectId = previousProjectId;
                throw;
            }
        }
    }

    public void Save()
    {
        lock (_sync)
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (string.IsNullOrEmpty(directory))
                throw new InvalidOperationException("Settings path has no parent directory.");
            Directory.CreateDirectory(directory);

            _levels["SchemaVersion"] = CurrentSchemaVersion;
            _levels["ProjectId"] = _projectId;
            var tempPath = _filePath + ".tmp-" + Guid.NewGuid().ToString("N");
            var backupPath = _filePath + ".bak-" + Guid.NewGuid().ToString("N");
            try
            {
                using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)))
                    writer.Write(_levels.ToString(Newtonsoft.Json.Formatting.Indented));

                // Flush file buffers before the atomic replacement.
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
    }

    public void Export(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Export path is required.", nameof(path));
        var fullPath = Path.GetFullPath(path);
        if (string.Equals(fullPath, _filePath, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Export file must be different from the active settings file.");
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        lock (_sync)
        {
            var tempPath = fullPath + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
                using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, new System.Text.UTF8Encoding(false)))
                    writer.Write(_levels.ToString(Newtonsoft.Json.Formatting.Indented));
                using (var stream = new FileStream(tempPath, FileMode.Open, FileAccess.Write, FileShare.None))
                    stream.Flush(flushToDisk: true);
                if (File.Exists(fullPath)) File.Replace(tempPath, fullPath, null, ignoreMetadataErrors: true);
                else File.Move(tempPath, fullPath);
            }
            finally { if (File.Exists(tempPath)) File.Delete(tempPath); }
        }
    }

    public string Import(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Import path is required.", nameof(path));
        var sourcePath = Path.GetFullPath(path);
        if (!File.Exists(sourcePath)) throw new FileNotFoundException("Settings file was not found.", sourcePath);
        if (string.Equals(sourcePath, _filePath, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Import file must be different from the active settings file.");
        var imported = ParseSettingsFile(sourcePath);
        lock (_sync)
        {
            var previous = _levels;
            var previousProjectId = _projectId;
            string? safetyPath = null;
            try
            {
                if (File.Exists(_filePath))
                {
                    safetyPath = _filePath + ".before-import-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff") + "-" + Guid.NewGuid().ToString("N");
                    File.Copy(_filePath, safetyPath, false);
                }
                var projectId = imported.Value<string?>("ProjectId");
                if (projectId is { Length: > 0 } && !string.IsNullOrWhiteSpace(projectId)) _projectId = projectId.Trim();
                imported["ProjectId"] = _projectId;
                imported["SchemaVersion"] = CurrentSchemaVersion;
                _levels = imported;
                Save();
                return safetyPath ?? string.Empty;
            }
            catch
            {
                _levels = previous;
                _projectId = previousProjectId;
                throw;
            }
        }
    }

    private static JObject ParseSettingsFile(string path)
    {
        JObject root;
        try { root = JObject.Parse(File.ReadAllText(path)); }
        catch (Newtonsoft.Json.JsonException ex) { throw new InvalidDataException("Settings file is not valid JSON.", ex); }
        if (root["Machine"] is not JObject)
            throw new InvalidDataException("File does not contain Expert Export settings.");
        var schema = root.Value<int?>("SchemaVersion") ?? 0;
        if (schema < 1 || schema > CurrentSchemaVersion)
            throw new NotSupportedException($"Settings schema {schema} is not supported.");
        foreach (var level in new[] { "Machine", "User", "Project" })
        {
            if (root[level] is not null and not JObject)
                throw new InvalidDataException($"Settings level {level} is invalid.");
        }
        return root;
    }
    private void Load()
    {
        lock (_sync)
            LoadCore();
    }

    private void LoadCore()
    {
        _levels = CreateDefaults(_projectId);
        LastLoadWarning = null;
        if (!File.Exists(_filePath))
            return;

        try
        {
            var root = JObject.Parse(File.ReadAllText(_filePath));
            var schema = root.Value<int?>("SchemaVersion") ?? 0;
            var projectId = root.Value<string?>("ProjectId");
            if (projectId is { Length: > 0 } && !string.IsNullOrWhiteSpace(projectId))
                _projectId = projectId.Trim();
            _levels["ProjectId"] = _projectId;

            foreach (var levelName in new[] { "Machine", "User", "Project" })
            {
                if (root[levelName] is not JObject values)
                    continue;
                var target = GetOrCreateLevel(levelName);
                foreach (var property in values.Properties())
                    target[property.Name] = property.Value.DeepClone();
            }

            _levels["SchemaVersion"] = CurrentSchemaVersion;
            if (schema > CurrentSchemaVersion)
                LastLoadWarning = "Settings were written by a newer schema; unknown values were preserved.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Newtonsoft.Json.JsonException)
        {
            LastLoadWarning = "Settings could not be loaded; defaults are active. " + ex.Message;
            BackupCorruptFile();
        }
    }

    private static JObject CreateDefaults(string projectId)
    {
        return new JObject
        {
            ["SchemaVersion"] = CurrentSchemaVersion,
            ["ProjectId"] = projectId,
            ["Machine"] = new JObject
            {
                ["UserLevel"] = "STANDARD",
                ["OutputFolder"] = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                ["FileNameTemplate"] = "{doc:Name}",
                ["CollisionMode"] = "VERSION",
                ["KeepFlatPattern"] = false,
                ["EnableLogging"] = false,
                ["LogLevel"] = LocalLogLevel.Info.ToString(),
                ["TelemetryLevel"] = TelemetryLevel.EssentialAnonymous.ToString(),
                ["OnboardingCompleted"] = false,
                ["SourceMode"] = "SMART",
                ["SourceFolder"] = string.Empty,
                ["IncludeSubfolders"] = false,
                ["IncludeAssemblies"] = false,
                ["AutoCollect"] = true,
                ["SessionHistoryEnabled"] = false,
                ["LocalInsightsEnabled"] = true,
                ["LocalInsightsNoticeAcknowledged"] = false,
                ["DxfVersion"] = "2018",
                ["ZipCompression"] = "OPTIMAL",
                ["OuterProfileLayer"] = "0",
                ["InteriorProfilesLayer"] = "0",
                ["RecentFolders"] = new JArray()
            },
            ["User"] = new JObject(),
            ["Project"] = new JObject()
        };
    }

    private JToken? FindToken(string key)
    {
        // Project overrides User, which overrides Machine.
        foreach (var levelName in new[] { "Project", "User", "Machine" })
        {
            if (_levels[levelName] is JObject level && level.TryGetValue(key, StringComparison.OrdinalIgnoreCase, out var token))
                return token;
        }
        return null;
    }

    private JObject GetOrCreateLevel(string level)
    {
        if (_levels[level] is not JObject result)
        {
            result = new JObject();
            _levels[level] = result;
        }
        return result;
    }

    private static string NormalizeLevel(string level)
    {
        var normalized = (level ?? string.Empty).Trim().ToUpperInvariant();
        return normalized switch
        {
            "PROJECT" => "Project",
            "USER" => "User",
            "MACHINE" => "Machine",
            _ => throw new ArgumentOutOfRangeException(nameof(level), "Allowed levels: Project, User, Machine.")
        };
    }

    private static string NormalizeFolder(string? folder)
    {
        if (folder is null || folder.Length == 0 || string.IsNullOrWhiteSpace(folder))
            return string.Empty;
        try
        {
            return Path.GetFullPath(folder.Trim().Trim('"'));
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return string.Empty;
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
}
