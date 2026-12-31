using System;
using System.IO;
using System.Text;

namespace InventorExport.Core.Telemetry;

/// <summary>
/// Atomic local persistence for the anonymous aggregate telemetry state. The file contains only the
/// same fixed aggregate schema that may be sent to an approved receiver; it has no identifier,
/// timestamp, path, document data, exception text or free-form field.
/// </summary>
public sealed class TelemetryStateStore
{
    private const long MaximumStateBytes = 64 * 1024;
    private readonly string _filePath;

    public TelemetryStateStore(string? filePath = null)
    {
        _filePath = string.IsNullOrWhiteSpace(filePath)
            ? ApplicationPaths.TelemetryStateFilePath!
            : filePath!;
    }

    public string FilePath => _filePath;

    public TelemetryBatch? Load()
    {
        try
        {
            if (!File.Exists(_filePath))
                return null;
            var info = new FileInfo(_filePath);
            if (!info.Exists || info.Length <= 0 || info.Length > MaximumStateBytes)
                return null;
            var json = File.ReadAllText(_filePath);
            return TelemetryPrivacyParser.Parse(json);
        }
        catch
        {
            // A corrupt local aggregate must never prevent Inventor or the add-in from starting.
            return null;
        }
    }

    public void Save(TelemetryBatch batch)
    {
        if (batch is null)
            throw new ArgumentNullException(nameof(batch));

        var directory = Path.GetDirectoryName(_filePath);
        if (string.IsNullOrEmpty(directory))
            throw new ArgumentException("Telemetry state path must include a directory.", nameof(batch));
        Directory.CreateDirectory(directory);

        var temporaryPath = _filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            var json = TelemetryPrivacyFilter.SerializeLocalState(batch);
            using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false)))
                {
                    writer.Write(json);
                    writer.Flush();
                    stream.Flush(flushToDisk: true);
                }
            }

            if (File.Exists(_filePath))
                File.Replace(temporaryPath, _filePath, destinationBackupFileName: null);
            else
                File.Move(temporaryPath, _filePath);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    public void Clear()
    {
        try
        {
            if (File.Exists(_filePath))
                File.Delete(_filePath);
        }
        catch
        {
            // Persistence is best-effort and must not affect export or shutdown.
        }
    }
}
