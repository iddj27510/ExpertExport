using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace InventorExport.Core.Platform;

/// <summary>Selects the newest usable document update API and falls back without hiding real failures.</summary>
public static class InventorDocumentUpdater
{
    public static string Update(object document, Action<string>? log = null)
    {
        if (document is null)
            throw new ArgumentNullException(nameof(document));

        var update2 = FindInvokableMethod(document, "Update2");
        if (update2 is not null)
        {
            try
            {
                update2.Invoke(document, BuildArguments(update2));
                log?.Invoke("Document.Update2");
                return "Update2";
            }
            catch (TargetInvocationException ex) when (IsUnsupported(ex.InnerException))
            {
                log?.Invoke("Document.Update2 unavailable; falling back to Document.Update");
            }
        }

        var update = FindInvokableMethod(document, "Update");
        if (update is null)
            throw new PlatformNotSupportedException("Inventor exposes neither Update2 nor Update for this document.");
        update.Invoke(document, BuildArguments(update));
        log?.Invoke("Document.Update");
        return "Update";
    }

    private static MethodInfo? FindInvokableMethod(object document, string name)
    {
        var method = document.GetType()
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Where(candidate => string.Equals(candidate.Name, name, StringComparison.Ordinal))
            .OrderByDescending(candidate => candidate.GetParameters().Length)
            .FirstOrDefault(candidate => candidate.GetParameters().All(parameter => parameter.IsOptional || parameter.ParameterType.IsByRef));
        return method;
    }

    private static object?[] BuildArguments(MethodInfo method)
    {
        var parameters = method.GetParameters();
        var arguments = new object?[parameters.Length];
        for (var index = 0; index < parameters.Length; index++)
        {
            var parameter = parameters[index];
            arguments[index] = parameter.HasDefaultValue
                ? parameter.DefaultValue
                : parameter.ParameterType.GetElementType() is { } elementType && elementType.IsValueType
                    ? Activator.CreateInstance(elementType)
                    : null;
        }
        return arguments;
    }

    private static bool IsUnsupported(Exception? exception) =>
        exception is NotSupportedException ||
        exception is MissingMethodException ||
        exception is COMException { HResult: unchecked((int)0x80004001) };
}
