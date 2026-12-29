using System;

namespace InventorExport.Core.Platform;

/// <summary>
/// Protects source documents from being closed and reopened when Inventor cannot
/// reliably report whether unsaved changes exist.
/// </summary>
public static class DocumentReopenSafety
{
    public static void EnsureSafeToReopen(Func<bool> readModified, string exportFormat)
    {
        if (readModified is null) throw new ArgumentNullException(nameof(readModified));
        if (string.IsNullOrWhiteSpace(exportFormat)) throw new ArgumentException("Export format is required.", nameof(exportFormat));

        bool modified;
        try
        {
            modified = readModified();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                exportFormat + " export cannot verify whether the source document has unsaved changes. " +
                "Save the document and retry before it is closed and reopened.",
                ex);
        }

        if (modified)
        {
            throw new InvalidOperationException(
                "The source document has unsaved changes and cannot be reopened visibly.");
        }
    }
}
