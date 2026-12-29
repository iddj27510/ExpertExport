using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using InventorExport.Core;
using InventorExport.Core.Diagnostics;
using InventorExport.Core.Platform;

namespace InventorExport.Engines.Diagnostics;

public sealed class LocalLogEntry
{
    private const int MaxSanitizedFieldLength = 4096;
    private const string TruncationSuffix = "...[truncated]";

    public LocalLogEntry(
        DateTimeOffset timestamp,
        LocalLogLevel level,
        int threadId,
        string? threadName,
        string typeName,
        string memberName,
        string message)
    {
        Timestamp = timestamp;
        Level = level;
        ThreadId = threadId;
        ThreadName = Sanitize(threadName);
        TypeName = Sanitize(typeName);
        MemberName = Sanitize(memberName);
        Message = Sanitize(message);
    }

    public DateTimeOffset Timestamp { get; }
    public LocalLogLevel Level { get; }
    public int ThreadId { get; }
    public string? ThreadName { get; }
    public string TypeName { get; }
    public string MemberName { get; }
    public string Message { get; }

    public string Format()
    {
        var thread = string.IsNullOrWhiteSpace(ThreadName) ? "unnamed" : ThreadName;
        return string.Join(
            " | ",
            Timestamp.ToString("yyyy-MM-dd'T'HH:mm:ss.fffzzz", CultureInfo.InvariantCulture),
            Level.ToString().ToUpperInvariant(),
            "thread=" + ThreadId.ToString(CultureInfo.InvariantCulture) + "(" + Sanitize(thread) + ")",
            Sanitize(TypeName) + "." + Sanitize(MemberName),
            Sanitize(Message));
    }

    private static string Sanitize(string? value)
    {
        var sanitized = (value ?? string.Empty)
            .Replace("\r", "\\r")
            .Replace("\n", "\\n");
        if (sanitized.Length <= MaxSanitizedFieldLength)
            return sanitized;

        return sanitized.Substring(0, MaxSanitizedFieldLength - TruncationSuffix.Length) + TruncationSuffix;
    }
}

/// <summary>
/// Local-only diagnostic logging with a bounded in-memory pre-buffer, daily files and retention.
/// Logging failures are contained and never change the result of the user operation.
/// </summary>
public sealed class LocalLogService : IDisposable
{
    private const string FilePrefix = "ExpertExport-";
    private const string FileExtension = ".log";
    private static readonly UTF8Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    private readonly object _sync = new object();
    private readonly Queue<LocalLogEntry> _pending = new Queue<LocalLogEntry>();
    private readonly LinkedList<LocalLogEntry> _recent = new LinkedList<LocalLogEntry>();
    private readonly int _prebufferCapacity;
    private readonly int _retentionDays;
    private bool _enabled;
    private LocalLogLevel _minimumLevel;
    private string _logDirectory;
    private DateTime? _lastRetentionDate;
    private bool _disposed;

    public LocalLogService(
        string? logDirectory = null,
        bool enabled = false,
        LocalLogLevel minimumLevel = LocalLogLevel.Info,
        int retentionDays = 7,
        int prebufferCapacity = 500)
    {
        if (retentionDays < 1)
            throw new ArgumentOutOfRangeException(nameof(retentionDays));
        if (prebufferCapacity < 1)
            throw new ArgumentOutOfRangeException(nameof(prebufferCapacity));

        _logDirectory = Path.GetFullPath(logDirectory ?? ApplicationPaths.LogDirectoryPath);
        _enabled = enabled;
        _minimumLevel = minimumLevel;
        _retentionDays = retentionDays;
        _prebufferCapacity = prebufferCapacity;
    }

    public bool IsEnabled
    {
        get
        {
            lock (_sync)
                return _enabled;
        }
    }

    public LocalLogLevel MinimumLevel
    {
        get
        {
            lock (_sync)
                return _minimumLevel;
        }
    }

    public string LogDirectory
    {
        get
        {
            lock (_sync)
                return _logDirectory;
        }
    }

    public string CurrentLogPath => GetDailyPath(DateTimeOffset.Now);

    public int PendingCount
    {
        get
        {
            lock (_sync)
                return _pending.Count;
        }
    }

    public IReadOnlyList<LocalLogEntry> RecentEntries
    {
        get
        {
            lock (_sync)
                return _recent.ToArray();
        }
    }

    public void Configure(
        bool enabled,
        LocalLogLevel minimumLevel = LocalLogLevel.Info,
        string? logDirectory = null)
    {
        lock (_sync)
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(LocalLogService));
            if (!string.IsNullOrWhiteSpace(logDirectory))
                _logDirectory = Path.GetFullPath(logDirectory);

            var enabling = enabled && !_enabled;
            _enabled = enabled;
            _minimumLevel = minimumLevel;

            if (!enabled)
                return;

            TryPrepareDirectoryAndRetentionLocked(DateTimeOffset.Now);
            if (enabling)
                FlushPendingLocked();
        }
    }

    public void Write(
        LocalLogLevel level,
        string message,
        [CallerFilePath] string callerFilePath = "",
        [CallerMemberName] string callerMemberName = "")
    {
        if (!Enum.IsDefined(typeof(LocalLogLevel), level))
            level = LocalLogLevel.Info;

        var entry = new LocalLogEntry(
            DateTimeOffset.Now,
            level,
            Thread.CurrentThread.ManagedThreadId,
            Thread.CurrentThread.Name,
            ExtractTypeName(callerFilePath),
            string.IsNullOrWhiteSpace(callerMemberName) ? "Unknown" : callerMemberName,
            message ?? string.Empty);

        lock (_sync)
        {
            if (_disposed)
                return;

            AddRecentLocked(entry);
            if (!_enabled)
            {
                AddPendingLocked(entry);
                return;
            }

            if (level >= _minimumLevel)
                TryWriteLocked(entry);
        }
    }

    public void Write(
        string message,
        [CallerFilePath] string callerFilePath = "",
        [CallerMemberName] string callerMemberName = "")
    {
        Write(LocalLogLevel.Info, message, callerFilePath, callerMemberName);
    }

    public void Dispose()
    {
        lock (_sync)
        {
            if (_disposed)
                return;
            _disposed = true;
            _pending.Clear();
            _recent.Clear();
        }
    }

    private void AddRecentLocked(LocalLogEntry entry)
    {
        _recent.AddLast(entry);
        while (_recent.Count > _prebufferCapacity)
            _recent.RemoveFirst();
    }

    private void AddPendingLocked(LocalLogEntry entry)
    {
        _pending.Enqueue(entry);
        while (_pending.Count > _prebufferCapacity)
            _pending.Dequeue();
    }

    private void FlushPendingLocked()
    {
        var pending = _pending.ToArray();
        _pending.Clear();
        foreach (var entry in pending)
        {
            if (entry.Level < _minimumLevel)
                continue;
            if (!TryWriteLocked(entry))
                AddPendingLocked(entry);
        }
    }

    private bool TryWriteLocked(LocalLogEntry entry)
    {
        try
        {
            TryPrepareDirectoryAndRetentionLocked(entry.Timestamp);
            var path = GetDailyPath(entry.Timestamp);
            File.AppendAllText(path, entry.Format() + Environment.NewLine, Utf8);
            return true;
        }
        catch (Exception ex) when (IsContainedException(ex))
        {
            return false;
        }
    }

    private void TryPrepareDirectoryAndRetentionLocked(DateTimeOffset timestamp)
    {
        try
        {
            Directory.CreateDirectory(_logDirectory);
            var localDate = timestamp.LocalDateTime.Date;
            if (_lastRetentionDate is null || _lastRetentionDate.Value != localDate)
            {
                PruneOldFilesLocked(localDate);
                _lastRetentionDate = localDate;
            }
        }
        catch (Exception ex) when (IsContainedException(ex))
        {
            // Logging must never prevent add-in activation or export.
        }
    }

    private void PruneOldFilesLocked(DateTime localDate)
    {
        var cutoff = localDate.AddDays(-(_retentionDays - 1));
        foreach (var path in SafeFileEnumeration.EnumerateFiles(_logDirectory, FilePrefix + "*" + FileExtension, recursive: false))
        {
            var name = Path.GetFileNameWithoutExtension(path);
            if (name is null || !name.StartsWith(FilePrefix, StringComparison.Ordinal))
                continue;
            var dateText = name.Substring(FilePrefix.Length);
            if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fileDate))
                continue;
            if (fileDate >= cutoff)
                continue;

            try
            {
                File.Delete(path);
            }
            catch (Exception ex) when (IsContainedException(ex))
            {
                // Retention is best-effort and must not affect the user operation.
            }
        }
    }

    private string GetDailyPath(DateTimeOffset timestamp)
    {
        var date = timestamp.LocalDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return Path.Combine(_logDirectory, FilePrefix + date + FileExtension);
    }

    private static string ExtractTypeName(string callerFilePath)
    {
        if (string.IsNullOrWhiteSpace(callerFilePath))
            return "Unknown";
        try
        {
            return Path.GetFileNameWithoutExtension(callerFilePath) ?? "Unknown";
        }
        catch (ArgumentException)
        {
            return "Unknown";
        }
    }

    private static bool IsContainedException(Exception exception)
    {
        return exception is IOException
            or UnauthorizedAccessException
            or ArgumentException
            or NotSupportedException
            or System.Security.SecurityException;
    }
}

public static class LocalLog
{
    private static readonly Lazy<LocalLogService> Service = new Lazy<LocalLogService>(() => new LocalLogService());

    public static bool IsEnabled => Service.Value.IsEnabled;
    public static LocalLogLevel MinimumLevel => Service.Value.MinimumLevel;
    public static string LogDirectory => Service.Value.LogDirectory;
    public static string CurrentLogPath => Service.Value.CurrentLogPath;
    public static int PendingCount => Service.Value.PendingCount;
    public static IReadOnlyList<LocalLogEntry> RecentEntries => Service.Value.RecentEntries;

    public static void Configure(
        bool enabled,
        LocalLogLevel minimumLevel = LocalLogLevel.Info,
        string? logDirectory = null)
    {
        Service.Value.Configure(enabled, minimumLevel, logDirectory);
    }

    public static void Write(
        LocalLogLevel level,
        string message,
        [CallerFilePath] string callerFilePath = "",
        [CallerMemberName] string callerMemberName = "")
    {
        Service.Value.Write(level, message, callerFilePath, callerMemberName);
    }

    public static void Write(string message) => Service.Value.Write(message);
}
