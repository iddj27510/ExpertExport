using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using InventorExport.Core.Platform;

namespace InventorExport.Engines;

/// <summary>Local-only watch-folder monitor with stability debounce and duplicate suppression.</summary>
public sealed class WatchFolderMonitor : IDisposable
{
    private readonly object _sync = new object();
    private readonly ConcurrentDictionary<string, PendingFileState> _pending = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _seen = new(StringComparer.OrdinalIgnoreCase);
    private readonly Queue<string> _seenQueue = new();
    private FileSystemWatcher? _watcher;
    private Timer? _timer;
    private bool _disposed;
    private int _timerCallbackActive;

    private sealed class PendingFileState
    {
        public long Length { get; set; }
        public long LastWriteTicks { get; set; }
        public int StableChecks { get; set; }
    }

    public event Action<string>? Detected;
    public string? LastError { get; private set; }

    public bool IsRunning
    {
        get { lock (_sync) return _watcher is not null; }
    }

    public void Start(string folder, bool includeSubfolders, bool scanExisting = false, TimeSpan? pollingInterval = null)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(WatchFolderMonitor));
        if (string.IsNullOrWhiteSpace(folder)) throw new ArgumentException("Watch folder is required.", nameof(folder));
        var interval = pollingInterval ?? TimeSpan.FromMilliseconds(RuntimeLimits.WatchFolderPollingMilliseconds);
        if (interval <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(pollingInterval), "Polling interval must be positive.");
        var fullPath = Path.GetFullPath(folder.Trim().Trim('"'));
        if (!Directory.Exists(fullPath)) throw new DirectoryNotFoundException(fullPath);
        Stop();
        lock (_sync)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(WatchFolderMonitor));
            _seen.Clear();
            _seenQueue.Clear();
            _pending.Clear();
            _watcher = new FileSystemWatcher(fullPath, "*")
            {
                IncludeSubdirectories = includeSubfolders,
                EnableRaisingEvents = true,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite
            };
            _watcher.Created += OnFile;
            _watcher.Changed += OnFile;
            _watcher.Renamed += OnRenamed;
            _watcher.Error += OnError;
            _timer = new Timer(OnTimer, null, interval, interval);
        }
        if (scanExisting)
        {
            foreach (var file in SafeFileEnumeration.EnumerateFiles(fullPath, "*", includeSubfolders))
                OnFile(file);
        }
    }

    public void Stop()
    {
        lock (_sync)
        {
            _timer?.Dispose();
            _timer = null;
            if (_watcher is not null)
            {
                _watcher.Created -= OnFile;
                _watcher.Changed -= OnFile;
                _watcher.Renamed -= OnRenamed;
                _watcher.Error -= OnError;
                _watcher.Dispose();
                _watcher = null;
            }
            _pending.Clear();
            _seenQueue.Clear();
        }
    }

    private void OnFile(object sender, FileSystemEventArgs e) => OnFile(e.FullPath);
    private void OnRenamed(object sender, RenamedEventArgs e) => OnFile(e.FullPath);

    private void OnFile(string path)
    {
        if (_disposed || !WatchFolderPolicy.IsEligible(path)) return;
        lock (_sync)
        {
            if (_disposed || _watcher is null) return;
        }
        _pending[path] = new PendingFileState();
    }

    private void OnError(object sender, ErrorEventArgs e)
    {
        LastError = e.GetException().Message;
    }

    private void OnTimer(object? state)
    {
        if (Interlocked.CompareExchange(ref _timerCallbackActive, 1, 0) != 0)
            return;
        try
        {
            foreach (var path in _pending.Keys.ToArray())
            {
                if (_disposed) break;
                if (!_pending.TryGetValue(path, out var pendingState)) continue;
                try
                {
                    if (!File.Exists(path))
                    {
                        _pending.TryRemove(path, out _);
                        continue;
                    }
                    var info = new FileInfo(path);
                    if (info.Length <= 0)
                    {
                        _pending.TryRemove(path, out _);
                        continue;
                    }
                    var length = info.Length;
                    var lastWriteTicks = info.LastWriteTimeUtc.Ticks;
                    if (pendingState.Length == length && pendingState.LastWriteTicks == lastWriteTicks)
                        pendingState.StableChecks++;
                    else
                    {
                        pendingState.Length = length;
                        pendingState.LastWriteTicks = lastWriteTicks;
                        pendingState.StableChecks = 1;
                    }
                    if (pendingState.StableChecks < 2) continue;
                    if (!_pending.TryRemove(path, out var removed) || !ReferenceEquals(removed, pendingState)) continue;
                    var signature = info.FullName + "|" + length + "|" + lastWriteTicks;
                    lock (_sync)
                    {
                        if (!_seen.Add(signature)) continue;
                        _seenQueue.Enqueue(signature);
                        if (_seenQueue.Count > RuntimeLimits.WatchFolderMaxSeenSignatures)
                            _seen.Remove(_seenQueue.Dequeue());
                    }
                    try
                    {
                        Detected?.Invoke(info.FullName);
                    }
                    catch (Exception ex)
                    {
                        LastError = "Detected handler failed: " + ex.Message;
                    }
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    _pending.TryRemove(path, out _);
                    LastError = ex.Message;
                }
            }
        }
        finally
        {
            Volatile.Write(ref _timerCallbackActive, 0);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
    }
}
