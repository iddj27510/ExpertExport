using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace InventorExport.Core.Platform;

/// <summary>Read-only, failure-isolated access to Inventor document dependency APIs.</summary>
public static class InventorDependencyInspector
{
    public const int MaximumDocuments = 10000;

    public static InventorDependencySnapshot Inspect(object? document)
    {
        var snapshot = new InventorDependencySnapshot();
        if (document is null)
        {
            snapshot.Warnings.Add("No document was supplied for dependency inspection.");
            return snapshot;
        }

        try
        {
            var missing = TryGetProperty(document, "HasReferencesMissing");
            if (missing is bool value)
                snapshot.HasMissingReferences = value;
        }
        catch (Exception ex)
        {
            snapshot.Warnings.Add("HasReferencesMissing probe failed: " + ex.GetType().Name);
        }

        InspectDescriptorCollection(document, "ReferencedFileDescriptors", "DocumentFound", false, snapshot);
        InspectDescriptorCollection(document, "ReferencedFiles", "ReferenceMissing", true, snapshot);
        InspectDescriptorCollection(document, "ReferencedDocumentDescriptors", "ReferenceMissing", true, snapshot);

        var rootPath = ReadPath(document);
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(rootPath))
            visited.Add(rootPath);

        try
        {
            var allReferences = TryGetProperty(document, "AllReferencedDocuments");
            if (allReferences is not null)
            {
                snapshot.UsedRecursiveApi = true;
                foreach (var reference in Enumerate(allReferences))
                {
                    AddReference(reference, visited, snapshot);
                    if (visited.Count >= MaximumDocuments)
                        break;
                }
                Release(allReferences);
                if (!snapshot.MissingReferencesKnown)
                    snapshot.Warnings.Add("HasReferencesMissing is unavailable; unresolved-reference detection is limited to reachable documents.");
                return snapshot;
            }
        }
        catch (Exception ex)
        {
            snapshot.Warnings.Add("AllReferencedDocuments probe failed; using direct-reference traversal: " + ex.GetType().Name);
        }

        // Compatibility path: recursively walk ReferencedDocuments when the aggregate API is absent.
        var pending = new Queue<object>();
        pending.Enqueue(document);
        var processed = 0;
        var fallbackAvailable = false;
        while (pending.Count > 0 && processed < MaximumDocuments)
        {
            var current = pending.Dequeue();
            processed++;
            object? references = null;
            try
            {
                references = TryGetProperty(current, "ReferencedDocuments");
                if (references is null)
                    continue;
                fallbackAvailable = true;
                foreach (var reference in Enumerate(references))
                {
                    var previousCount = visited.Count;
                    AddReference(reference, visited, snapshot);
                    if (visited.Count > previousCount)
                        pending.Enqueue(reference);
                    if (visited.Count >= MaximumDocuments)
                        break;
                }
            }
            catch (Exception ex)
            {
                snapshot.Warnings.Add("ReferencedDocuments traversal failed: " + ex.GetType().Name);
            }
            finally
            {
                Release(references);
            }
        }

        if (processed >= MaximumDocuments)
            snapshot.Warnings.Add("Dependency traversal reached the safety limit.");
        if (!snapshot.MissingReferencesKnown)
            snapshot.Warnings.Add("HasReferencesMissing is unavailable; unresolved-reference detection is limited to reachable documents.");
        snapshot.UsedFallbackTraversal = fallbackAvailable;
        return snapshot;
    }

    private static void InspectDescriptorCollection(object document, string collectionName, string flagName, bool missingWhenTrue, InventorDependencySnapshot snapshot)
    {
        object? descriptors = null;
        try
        {
            descriptors = TryGetProperty(document, collectionName);
            if (descriptors is null)
                return;
            if (collectionName == "ReferencedFileDescriptors")
                snapshot.UsedReferencedFileDescriptors = true;
            else if (collectionName == "ReferencedDocumentDescriptors")
                snapshot.UsedReferencedDocumentDescriptors = true;
            else
                snapshot.UsedReferencedFiles = true;

            foreach (var descriptor in Enumerate(descriptors))
            {
                if (descriptor is null)
                {
                    snapshot.UnresolvedReferenceCount++;
                    continue;
                }

                snapshot.DescriptorReferenceCount++;
                var missing = false;
                var flagValue = TryGetProperty(descriptor, flagName);
                if (flagValue is bool flag && flag == missingWhenTrue)
                    missing = true;

                var descriptorPath = ReadPath(descriptor);
                if (!string.IsNullOrWhiteSpace(descriptorPath) && !File.Exists(descriptorPath))
                    missing = true;

                if (collectionName == "ReferencedFileDescriptors" && TryGetProperty(descriptor, "DifferentDocument") is bool differentDocument && differentDocument)
                    missing = true;

                var referencedDocument = TryGetProperty(descriptor, "ReferencedDocument");
                var referencedPath = ReadPath(referencedDocument);
                if (!string.IsNullOrWhiteSpace(descriptorPath) && !string.IsNullOrWhiteSpace(referencedPath) &&
                    !string.Equals(descriptorPath, referencedPath, StringComparison.OrdinalIgnoreCase))
                    missing = true;

                var referencedFileDescriptor = TryGetProperty(descriptor, "ReferencedFileDescriptor");
                if (referencedFileDescriptor is not null)
                {
                    if (TryGetProperty(referencedFileDescriptor, "DocumentFound") is bool documentFound && !documentFound)
                        missing = true;
                    var referencedFilePath = ReadPath(referencedFileDescriptor);
                    if (!string.IsNullOrWhiteSpace(referencedFilePath) && !File.Exists(referencedFilePath))
                        missing = true;
                }

                if (missing)
                {
                    snapshot.HasMissingReferences = true;
                    snapshot.DescriptorMissingCount++;
                }
            }
        }
        catch (Exception ex)
        {
            snapshot.Warnings.Add(collectionName + " probe failed: " + ex.GetType().Name);
        }
        finally
        {
            Release(descriptors);
        }
    }

    private static void AddReference(object? reference, HashSet<string> visited, InventorDependencySnapshot snapshot)
    {
        if (reference is null)
        {
            snapshot.UnresolvedReferenceCount++;
            return;
        }

        var path = ReadPath(reference);
        if (string.IsNullOrWhiteSpace(path))
        {
            snapshot.UnresolvedReferenceCount++;
            return;
        }

        if (visited.Contains(path))
            return;
        visited.Add(path);
        snapshot.ReferencedDocumentPaths.Add(path);
    }

    private static IEnumerable Enumerate(object? value)
    {
        if (value is null)
            yield break;
        if (value is IEnumerable enumerable)
        {
            foreach (var item in enumerable)
                yield return item;
            yield break;
        }

        // Inventor COM collections normally implement IEnumerable. Count/Item is a final fallback.
        var countValue = TryGetProperty(value, "Count");
        if (countValue is null || !int.TryParse(Convert.ToString(countValue, CultureInfo.InvariantCulture), out var count))
            yield break;
        for (var index = 1; index <= count; index++)
        {
            var item = TryGetProperty(value, "Item", index);
            if (item is not null)
                yield return item;
        }
    }

    private static object? TryGetProperty(object? target, string name, params object?[] arguments)
    {
        if (target is null)
            return null;
        try
        {
            var property = target.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
            if (property is not null && property.CanRead)
                return property.GetIndexParameters().Length == 0
                    ? property.GetValue(target, null)
                    : property.GetValue(target, arguments);
            var method = target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public);
            if (method is not null)
                return method.Invoke(target, arguments.Length == 0 ? null : arguments);
        }
        catch (TargetInvocationException)
        {
            return null;
        }
        catch (MemberAccessException)
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            return null;
        }

#if !NETSTANDARD2_1
        // Inventor document and collection RCWs are System.__ComObject instances.
        // CLR reflection does not expose their IDispatch members, while the C#
        // dynamic binder does. Use explicit members so failure stays isolated.
        if (!Marshal.IsComObject(target))
            return null;

        try
        {
            dynamic value = target;
            switch (name)
            {
                case "HasReferencesMissing": return value.HasReferencesMissing;
                case "ReferencedFileDescriptors": return value.ReferencedFileDescriptors;
                case "ReferencedFiles": return value.ReferencedFiles;
                case "ReferencedDocumentDescriptors": return value.ReferencedDocumentDescriptors;
                case "AllReferencedDocuments": return value.AllReferencedDocuments;
                case "ReferencedDocuments": return value.ReferencedDocuments;
                case "Count": return value.Count;
                case "Item": return value.Item(arguments[0]);
                case "FullFileName": return value.FullFileName;
                case "FullDocumentName": return value.FullDocumentName;
                case "DocumentFound": return value.DocumentFound;
                case "ReferenceMissing": return value.ReferenceMissing;
                case "DifferentDocument": return value.DifferentDocument;
                case "ReferencedDocument": return value.ReferencedDocument;
                case "ReferencedFileDescriptor": return value.ReferencedFileDescriptor;
                default: return null;
            }
        }
        catch (Exception ex) when (ex.GetType().FullName == "Microsoft.CSharp.RuntimeBinder.RuntimeBinderException" || ex is COMException)
        {
            return null;
        }
#else
        return null;
#endif
    }
    private static string ReadPath(object? document)
    {
        var value = TryGetProperty(document, "FullFileName") ?? TryGetProperty(document, "FullDocumentName");
        return Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
    }

    private static void Release(object? value)
    {
        if (value is null) return;
#if NET5_0_OR_GREATER
        if (!OperatingSystem.IsWindows()) return;
#endif
        try
        {
            if (Marshal.IsComObject(value))
                Marshal.ReleaseComObject(value);
        }
        catch
        {
            // COM cleanup is best effort and must not hide the original result.
        }
    }
}

public sealed class InventorDependencySnapshot
{
    public bool? HasMissingReferences { get; set; }
    public bool MissingReferencesKnown => HasMissingReferences.HasValue;
    public bool UsedRecursiveApi { get; set; }
    public bool UsedFallbackTraversal { get; set; }
    public bool UsedReferencedFileDescriptors { get; set; }
    public bool UsedReferencedFiles { get; set; }
    public bool UsedReferencedDocumentDescriptors { get; set; }
    public int DescriptorReferenceCount { get; set; }
    public int DescriptorMissingCount { get; set; }
    public int UnresolvedReferenceCount { get; set; }
    public HashSet<string> ReferencedDocumentPaths { get; } = new(StringComparer.OrdinalIgnoreCase);
    public List<string> Warnings { get; } = new();

    public bool HasDependencySignal =>
        MissingReferencesKnown ||
        UsedRecursiveApi ||
        UsedFallbackTraversal ||
        UsedReferencedFileDescriptors ||
        UsedReferencedFiles ||
        UsedReferencedDocumentDescriptors;

    public bool RequiresAttention =>
        HasMissingReferences == true ||
        DescriptorMissingCount > 0 ||
        UnresolvedReferenceCount > 0 ||
        !HasDependencySignal;
}
