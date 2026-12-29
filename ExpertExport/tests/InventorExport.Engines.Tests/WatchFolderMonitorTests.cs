using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class WatchFolderMonitorTests : IDisposable
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromMilliseconds(50);
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ExpertExport_WatchFolder_" + Guid.NewGuid().ToString("N"));

    public WatchFolderMonitorTests() => Directory.CreateDirectory(_root);

    [Fact]
    public void StartRejectsEmptyFolder()
    {
        using var monitor = new WatchFolderMonitor();

        Assert.Throws<ArgumentException>(() => monitor.Start(" ", false));
    }

    [Fact]
    public void StartRejectsMissingFolder()
    {
        using var monitor = new WatchFolderMonitor();
        var missing = Path.Combine(_root, "missing");

        Assert.Throws<DirectoryNotFoundException>(() => monitor.Start(missing, false));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void StartRejectsNonPositivePollingInterval(int milliseconds)
    {
        using var monitor = new WatchFolderMonitor();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            monitor.Start(_root, includeSubfolders: false, pollingInterval: TimeSpan.FromMilliseconds(milliseconds)));
    }

    [Fact]
    public async Task ScanExistingEmitsStableEligibleFileOnce()
    {
        var file = Path.Combine(_root, "Part.ipt");
        File.WriteAllText(file, "stable content");
        using var monitor = new WatchFolderMonitor();
        var count = 0;
        var detected = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Handler(string path)
        {
            Interlocked.Increment(ref count);
            detected.TrySetResult(path);
        }

        monitor.Detected += Handler;
        try
        {
            monitor.Start(_root, includeSubfolders: false, scanExisting: true, pollingInterval: PollInterval);

            var actual = await detected.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.Equal(file, actual);
            await Task.Delay(400);
            Assert.Equal(1, Volatile.Read(ref count));
            Assert.Null(monitor.LastError);
        }
        finally
        {
            monitor.Detected -= Handler;
        }
    }

    [Fact]
    public async Task CreatedEligibleFileIsDetected()
    {
        var file = Path.Combine(_root, "Assembly.iam");
        using var monitor = new WatchFolderMonitor();
        monitor.Start(_root, includeSubfolders: false, pollingInterval: PollInterval);

        var actual = await WaitForDetectionAsync(monitor, () => File.WriteAllText(file, "assembly content"));

        Assert.Equal(file, actual);
    }

    [Fact]
    public async Task IncludeSubfoldersDetectsNestedFile()
    {
        var subfolder = Directory.CreateDirectory(Path.Combine(_root, "nested")).FullName;
        var file = Path.Combine(subfolder, "Nested.ipt");
        File.WriteAllText(file, "nested content");
        using var monitor = new WatchFolderMonitor();

        var actual = await WaitForDetectionAsync(monitor, () =>
            monitor.Start(_root, includeSubfolders: true, scanExisting: true, pollingInterval: PollInterval));

        Assert.Equal(file, actual);
    }

    [Fact]
    public async Task IneligibleFileDoesNotRaiseDetected()
    {
        var file = Path.Combine(_root, "Part.step");
        using var monitor = new WatchFolderMonitor();
        var detected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Handler(string _) => detected.TrySetResult(true);
        monitor.Detected += Handler;
        try
        {
            monitor.Start(_root, includeSubfolders: false, pollingInterval: PollInterval);
            File.WriteAllText(file, "step content");

            var completed = await Task.WhenAny(detected.Task, Task.Delay(600));
            Assert.NotSame(detected.Task, completed);
            Assert.False(detected.Task.IsCompleted);
        }
        finally
        {
            monitor.Detected -= Handler;
        }
    }

    [Fact]
    public async Task StopPreventsLaterDetection()
    {
        var file = Path.Combine(_root, "AfterStop.ipt");
        using var monitor = new WatchFolderMonitor();
        var detected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Handler(string _) => detected.TrySetResult(true);
        monitor.Detected += Handler;
        try
        {
            monitor.Start(_root, includeSubfolders: false, pollingInterval: PollInterval);
            monitor.Stop();
            File.WriteAllText(file, "after stop");

            var completed = await Task.WhenAny(detected.Task, Task.Delay(600));
            Assert.NotSame(detected.Task, completed);
            Assert.False(monitor.IsRunning);
        }
        finally
        {
            monitor.Detected -= Handler;
        }
    }

    [Fact]
    public void DisposeIsIdempotentAndStopsWatcher()
    {
        var monitor = new WatchFolderMonitor();
        monitor.Start(_root, includeSubfolders: false, pollingInterval: PollInterval);

        monitor.Dispose();
        monitor.Dispose();

        Assert.False(monitor.IsRunning);
    }

    [Fact]
    public async Task ScanExistingDoesNotIncludeSubfoldersWhenDisabled()
    {
        var subfolder = Directory.CreateDirectory(Path.Combine(_root, "nested")).FullName;
        File.WriteAllText(Path.Combine(subfolder, "Nested.ipt"), "nested content");
        using var monitor = new WatchFolderMonitor();
        var detected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Handler(string _) => detected.TrySetResult(true);
        monitor.Detected += Handler;
        try
        {
            monitor.Start(_root, includeSubfolders: false, scanExisting: true, pollingInterval: PollInterval);

            var completed = await Task.WhenAny(detected.Task, Task.Delay(600));
            Assert.NotSame(detected.Task, completed);
            Assert.False(detected.Task.IsCompleted);
        }
        finally
        {
            monitor.Detected -= Handler;
        }
    }

    [Fact]
    public async Task DetectedHandlerFailureIsContained()
    {
        File.WriteAllText(Path.Combine(_root, "Part.ipt"), "stable content");
        using var monitor = new WatchFolderMonitor();
        void Handler(string _) => throw new InvalidOperationException("handler failure");
        monitor.Detected += Handler;
        try
        {
            monitor.Start(_root, includeSubfolders: false, scanExisting: true, pollingInterval: PollInterval);

            var deadline = DateTime.UtcNow.AddSeconds(3);
            while (monitor.LastError is null && DateTime.UtcNow < deadline)
                await Task.Delay(50);

            Assert.Contains("handler failure", monitor.LastError, StringComparison.Ordinal);
            Assert.True(monitor.IsRunning);
        }
        finally
        {
            monitor.Detected -= Handler;
        }
    }

    [Fact]
    public void StartAfterDisposeThrowsObjectDisposedException()
    {
        var monitor = new WatchFolderMonitor();
        monitor.Dispose();

        Assert.Throws<ObjectDisposedException>(() => monitor.Start(_root, includeSubfolders: false));
    }

    private static async Task<string> WaitForDetectionAsync(WatchFolderMonitor monitor, Action arrange)
    {
        var detected = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Handler(string path) => detected.TrySetResult(path);
        monitor.Detected += Handler;
        try
        {
            arrange();
            return await detected.Task.WaitAsync(TimeSpan.FromSeconds(10));
        }
        finally
        {
            monitor.Detected -= Handler;
        }
    }

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
