using System;
using System.IO;

namespace InventorExport.Core.Platform;

/// <summary>
/// Shared local-file access policy used by export, packaging and diagnostics code.
/// </summary>
public static class FileAccessPolicy
{
    public static string PrepareOutputDirectory(string path)
    {
        return SafePath.EnsureDirectory(path, create: true);
    }

    public static string ResolveOutputPath(string outputRoot, string outputPath)
    {
        return SafePath.ResolveWithinRoot(outputRoot, outputPath);
    }

    public static string ValidateExistingFile(string path, string? allowedRoot = null)
    {
        var fullPath = SafePath.GetFullPath(path);
        if (!string.IsNullOrWhiteSpace(allowedRoot) && !SafePath.IsWithinRoot(allowedRoot!, fullPath))
            throw new InvalidOperationException("The file is outside the allowed root folder.");

        SafePath.AssertNoReparsePoint(fullPath);
        var attributes = File.GetAttributes(fullPath);
        if ((attributes & FileAttributes.Directory) != 0)
            throw new FileNotFoundException("The path is a directory, not a file.", fullPath);

        return fullPath;
    }

    public static string ValidateExistingDirectory(string path, string? allowedRoot = null)
    {
        var fullPath = SafePath.GetFullPath(path);
        if (!string.IsNullOrWhiteSpace(allowedRoot) && !SafePath.IsWithinRoot(allowedRoot!, fullPath))
            throw new InvalidOperationException("The directory is outside the allowed root folder.");

        SafePath.AssertNoReparsePoint(fullPath);
        var attributes = File.GetAttributes(fullPath);
        if ((attributes & FileAttributes.Directory) == 0)
            throw new DirectoryNotFoundException("The path is a file, not a directory: " + fullPath);

        return fullPath;
    }

    public static FileStream OpenRead(string path, string? allowedRoot = null)
    {
        var fullPath = ValidateExistingFile(path, allowedRoot);
        return new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
    }
}
