using System;
using System.Diagnostics;
using System.IO;
using InventorExport.Core;

namespace InventorExport.UI;

public static class UiFolderLauncher
{
    public static string LogFolder => ApplicationPaths.LogDirectoryPath;

    public static void OpenFolder(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Folder path is empty.", nameof(path));
        var full = Path.GetFullPath(path);
        Directory.CreateDirectory(full);
        Process.Start(new ProcessStartInfo("explorer.exe", "\"" + full + "\"") { UseShellExecute = true });
    }

    public static void OpenLogsFolder() => OpenFolder(LogFolder);
}
