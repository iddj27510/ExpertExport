using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace InventorExport.Core;

/// <summary>Local licence and clock-state storage. No network calls are made.</summary>
public sealed class LicenseStore
{
    private const int IoRetryAttempts = 5;
    private const int IoRetryDelayMilliseconds = 50;

    public LicenseStore(string licenseFilePath, string stateFilePath)
    {
        LicenseFilePath = licenseFilePath ?? throw new ArgumentNullException(nameof(licenseFilePath));
        StateFilePath = stateFilePath ?? throw new ArgumentNullException(nameof(stateFilePath));
    }

    public string LicenseFilePath { get; }
    public string StateFilePath { get; }

    public string? LoadKey()
    {
        return WithFileLock(LicenseFilePath, () =>
        {
            if (!File.Exists(LicenseFilePath)) return null;
            return RetryIo(() => ReadAllTextShared(LicenseFilePath).Trim());
        });
    }

    public void SaveKey(string key)
    {
        WriteAtomic(LicenseFilePath, key.Trim());
    }

    public void ClearKey()
    {
        WithFileLock(LicenseFilePath, () =>
        {
            if (File.Exists(LicenseFilePath)) RetryIo(() => File.Delete(LicenseFilePath));
        });
    }

    public DateTimeOffset? LoadLastSeenUtc()
    {
        return WithFileLock(StateFilePath, () =>
        {
            if (!File.Exists(StateFilePath)) return null;
            try
            {
                var state = JsonConvert.DeserializeObject<LicenseClockState>(RetryIo(() => ReadAllTextShared(StateFilePath)));
                return state?.LastSeenUtc;
            }
            catch (JsonException)
            {
                return null;
            }
        });
    }

    public void SaveLastSeenUtc(DateTimeOffset value)
    {
        var state = new LicenseClockState { LastSeenUtc = value };
        WriteAtomic(StateFilePath, JsonConvert.SerializeObject(state, Formatting.None));
    }

    private static void WriteAtomic(string path, string content)
    {
        WithFileLock(path, () =>
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
            var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                RetryIo(() =>
                {
                    File.WriteAllText(temp, content, new UTF8Encoding(false));
                    if (File.Exists(path))
                    {
                        File.Replace(temp, path, null);
                    }
                    else
                    {
                        File.Move(temp, path);
                    }
                });
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        });
    }

    private static string ReadAllTextShared(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream, Encoding.UTF8, true);
        return reader.ReadToEnd();
    }

    private static T WithFileLock<T>(string path, Func<T> action)
    {
        using var mutex = new Mutex(false, GetMutexName(path));
        var lockAcquired = false;
        try
        {
            try
            {
                lockAcquired = mutex.WaitOne(TimeSpan.FromSeconds(5));
                if (!lockAcquired)
                    throw new IOException("Timed out waiting for licence storage lock: " + path);
            }
            catch (AbandonedMutexException)
            {
                // The previous owner exited without releasing the mutex. The protected file is still safe to access.
                lockAcquired = true;
            }

            return action();
        }
        finally
        {
            if (lockAcquired) mutex.ReleaseMutex();
        }
    }

    private static void WithFileLock(string path, Action action)
    {
        WithFileLock(path, () =>
        {
            action();
            return true;
        });
    }

    private static string GetMutexName(string path)
    {
        var fullPath = Path.GetFullPath(path);
        using var sha = SHA256.Create();
        var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(fullPath.ToUpperInvariant()));
        return @"Local\ExpertExport.LicenseStore." + BitConverter.ToString(hash).Replace("-", string.Empty);
    }

    private static T RetryIo<T>(Func<T> action)
    {
        IOException? last = null;
        for (var attempt = 0; attempt < IoRetryAttempts; attempt++)
        {
            try
            {
                return action();
            }
            catch (IOException ex) when (attempt < IoRetryAttempts - 1)
            {
                last = ex;
                Thread.Sleep(IoRetryDelayMilliseconds * (attempt + 1));
            }
        }

        throw last ?? new IOException("Licence storage operation failed.");
    }

    private static void RetryIo(Action action)
    {
        RetryIo(() =>
        {
            action();
            return true;
        });
    }

    private sealed class LicenseClockState
    {
        public DateTimeOffset LastSeenUtc { get; set; }
    }
}
