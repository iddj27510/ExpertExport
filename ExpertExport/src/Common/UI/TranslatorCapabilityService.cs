using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using InventorExport.Engines;

namespace InventorExport.UI;

/// <summary>
/// Captures translator capabilities from the live Inventor ApplicationAddIns collection.
/// The probe is local, read-only and failure-isolated.
/// </summary>
public static class TranslatorCapabilityService
{
    private static readonly object Sync = new();
    private static TranslatorCapabilitySnapshot _current = TranslatorCapabilitySnapshot.Unknown();

    public static TranslatorCapabilitySnapshot Current
    {
        get { lock (Sync) return _current; }
    }

    public static TranslatorCapabilitySnapshot Initialize(object application)
    {
        var snapshot = Capture(application);
        lock (Sync) _current = snapshot;
        return snapshot;
    }

    public static TranslatorCapabilitySnapshot InitializePending()
    {
        var snapshot = CreateInitialSnapshot();
        lock (Sync) _current = snapshot;
        return snapshot;
    }

    public static TranslatorCapabilitySnapshot InitializeDeferred(
        object application,
        Action<TranslatorCapabilitySnapshot>? completed = null)
    {
        var snapshot = InitializePending();
        var dispatcher = Dispatcher.CurrentDispatcher;
        _ = dispatcher.BeginInvoke(new Action(() =>
        {
            try
            {
                var captured = Initialize(application);
                completed?.Invoke(captured);
            }
            catch
            {
                // The initial native-DXF snapshot remains usable if live enumeration fails.
            }
        }), DispatcherPriority.Background);
        return snapshot;
    }

    private static TranslatorCapabilitySnapshot CreateInitialSnapshot()
    {
        var snapshot = TranslatorCapabilitySnapshot.Unknown();
        snapshot.CapturedUtc = DateTimeOffset.UtcNow;
        var dxf = snapshot.Find(ExportFormat.Dxf)!;
        dxf.State = CapabilityState.Available;
        dxf.Reason = "Native Inventor DataIO DXF export is available.";
        dxf.DetectionSource = "Native Inventor API";
        return snapshot;
    }

    public static TranslatorCapabilitySnapshot Refresh(object application) => Initialize(application);

    private static TranslatorCapabilitySnapshot Capture(object application)
    {
        var snapshot = new TranslatorCapabilitySnapshot
        {
            CapturedUtc = DateTimeOffset.UtcNow,
            Formats = new[] { ExportFormat.Pdf, ExportFormat.Dxf, ExportFormat.Step, ExportFormat.Stl }
                .Select(format => new ExportFormatCapability
                {
                    Format = format,
                    State = CapabilityState.Unknown,
                    Reason = "Runtime translator enumeration did not report this format."
                })
                .ToArray()
        };
        var warnings = new List<string>();
        var translators = new List<TranslatorAddInInfo>();
        object? addIns = null;
        try
        {
            addIns = TryGetMember(application, "ApplicationAddIns");
            if (addIns is null)
            {
                warnings.Add("ApplicationAddIns is unavailable; translator capabilities remain unknown.");
                snapshot.Warnings = warnings.ToArray();
                snapshot.Translators = translators.ToArray();
                return snapshot;
            }

            foreach (var addIn in Enumerate(addIns))
            {
                object? translator = null;
                try
                {
                    translator = TryGetMember(addIn, "FileExtensions") is not null ? addIn : TryGetMember(addIn, "TranslatorAddIn");
                    if (translator is null) continue;
                    var extensions = ReadExtensions(TryGetMember(translator, "FileExtensions"));
                    translators.Add(new TranslatorAddInInfo
                    {
                        AddInId = GetString(addIn, "AddInId") ?? GetString(translator, "AddInId") ?? string.Empty,
                        DisplayName = GetString(addIn, "DisplayName") ?? GetString(translator, "DisplayName") ?? string.Empty,
                        FileExtensions = extensions,
                        HasSaveCopyAsOptionsMember = TryGetMember(translator, "HasSaveCopyAsOptions") is not null
                    });
                }
                catch (Exception ex)
                {
                    warnings.Add("Translator probe failed: " + ex.GetType().Name);
                }
                finally
                {
                    if (!ReferenceEquals(translator, addIn)) Release(translator);
                }
            }

            ProbeKnownTranslators(addIns, translators);
            snapshot.IsCaptured = true;
            snapshot.Translators = translators.ToArray();
            var formats = snapshot.Formats.ToDictionary(item => item.Format);
            foreach (var info in translators)
            {
                foreach (var format in MapFormats(info.FileExtensions))
                {
                    if (!formats.TryGetValue(format, out var capability) || capability.State == CapabilityState.Available)
                        continue;
                    capability.State = CapabilityState.Available;
                    capability.Reason = info.HasSaveCopyAsOptionsMember
                        ? "Translator is installed and exposes HasSaveCopyAsOptions."
                        : "Translator is installed; save-options member was not exposed.";
                    capability.TranslatorAddInId = info.AddInId;
                    capability.FileExtensions = info.FileExtensions;
                    capability.DetectionSource = "ApplicationAddIns runtime enumeration";
                }
            }

            // DXF uses Inventor's native DataIO path and does not require a TranslatorAddIn.
            formats[ExportFormat.Dxf].State = CapabilityState.Available;
            formats[ExportFormat.Dxf].Reason = "Native Inventor DataIO DXF export is available.";
            formats[ExportFormat.Dxf].DetectionSource = "Native Inventor API";

            foreach (var capability in snapshot.Formats)
            {
                if (capability.State != CapabilityState.Unknown) continue;
                capability.State = CapabilityState.Unavailable;
                capability.Reason = "No installed TranslatorAddIn reported this format.";
                capability.DetectionSource = "ApplicationAddIns runtime enumeration";
            }
        }
        catch (Exception ex)
        {
            warnings.Add("Translator enumeration failed: " + ex.GetType().Name);
        }
        finally
        {
            Release(addIns);
        }

        snapshot.Warnings = warnings.ToArray();
        snapshot.Translators = translators.ToArray();
        return snapshot;
    }

    private static void ProbeKnownTranslators(object addIns, List<TranslatorAddInInfo> translators)
    {
        var known = new[]
        {
            new { Format = ExportFormat.Pdf, Id = "{0AC6FD96-2F4D-42CE-8BE0-8AEA580399E4}", Extensions = new[] { "pdf" } },
            new { Format = ExportFormat.Step, Id = "{90AF7F40-0C01-11D5-8E83-0010B541CD80}", Extensions = new[] { "step", "stp" } },
            new { Format = ExportFormat.Stl, Id = "{533E9A98-FC3B-11D4-8E7E-0010B541CD80}", Extensions = new[] { "stl" } }
        };
        foreach (var registration in known)
        {
            object? translator = null;
            try
            {
                translator = TryGetMember(addIns, "ItemById", registration.Id);
                if (translator is null) continue;
                var id = GetString(translator, "AddInId") ?? registration.Id;
                if (translators.Any(item => string.Equals(item.AddInId, id, StringComparison.OrdinalIgnoreCase))) continue;
                var extensions = ReadExtensions(TryGetMember(translator, "FileExtensions"));
                if (extensions.Count == 0) extensions = registration.Extensions;
                translators.Add(new TranslatorAddInInfo
                {
                    AddInId = id,
                    DisplayName = GetString(translator, "DisplayName") ?? registration.Format.ToString(),
                    FileExtensions = extensions,
                    HasSaveCopyAsOptionsMember = TryGetMember(translator, "HasSaveCopyAsOptions") is not null
                });
            }
            catch { }
            finally { Release(translator); }
        }
    }
    private static IEnumerable<ExportFormat> MapFormats(IReadOnlyList<string> extensions)
    {
        foreach (var extension in extensions)
        {
            switch (extension.TrimStart('.').ToLowerInvariant())
            {
                case "pdf": yield return ExportFormat.Pdf; break;
                case "dxf": yield return ExportFormat.Dxf; break;
                case "step":
                case "stp": yield return ExportFormat.Step; break;
                case "stl": yield return ExportFormat.Stl; break;
            }
        }
    }

    private static IReadOnlyList<string> ReadExtensions(object? value)
    {
        if (value is null) return Array.Empty<string>();
        if (value is string text)
            return text.Split(new[] { ';', ',', ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(item => item.Trim()).Where(item => item.Length > 0).ToArray();
        if (value is IEnumerable enumerable)
        {
            return enumerable.Cast<object>()
                .Select(item => (Convert.ToString(item, CultureInfo.InvariantCulture) ?? string.Empty).Trim())
                .Where(item => item.Length > 0).ToArray();
        }
        var single = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim();
        if (string.IsNullOrWhiteSpace(single)) return Array.Empty<string>();
        return new[] { single! };
    }

    private static IEnumerable Enumerate(object? value)
    {
        if (value is null) yield break;
        if (value is IEnumerable enumerable)
        {
            foreach (var item in enumerable) yield return item;
            yield break;
        }

        var countText = Convert.ToString(TryGetMember(value, "Count"), CultureInfo.InvariantCulture);
        if (!int.TryParse(countText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var count)) yield break;
        for (var index = 1; index <= count; index++)
        {
            var item = TryGetMember(value, "Item", index);
            if (item is not null) yield return item;
        }
    }

    private static object? TryGetMember(object? target, string member, params object?[] arguments)
    {
        if (target is null) return null;
        try
        {
            return target.GetType().InvokeMember(member,
                BindingFlags.GetProperty | BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance,
                null, target, arguments, CultureInfo.InvariantCulture);
        }
        catch
        {
            return null;
        }
    }

    private static bool HasMember(object? target, string member)
    {
        if (target is null) return false;
        var type = target.GetType();
        return type.GetMethod(member, Type.EmptyTypes) is not null ||
               type.GetProperty(member) is not null;
    }

    private static string? GetString(object? target, string member)
    {
        var value = Convert.ToString(TryGetMember(target, member), CultureInfo.InvariantCulture)?.Trim();
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private static void Release(object? value)
    {
        if (value is null || !Marshal.IsComObject(value)) return;
        try { Marshal.ReleaseComObject(value); } catch { }
    }
}
