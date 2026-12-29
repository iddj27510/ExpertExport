using System;

namespace InventorExport.Engines;

/// <summary>
/// Pure model-state transition decision. Inventor-specific activation stays in the add-in engine,
/// while this class keeps no-op and restore rules deterministic and unit-testable.
/// </summary>
public sealed class ModelStatePlan
{
    public ModelStatePlan(string? currentName, string? requestedName)
    {
        CurrentName = Normalize(currentName);
        RequestedName = Normalize(requestedName);
    }

    public string? CurrentName { get; }

    public string? RequestedName { get; }

    public bool RequiresActivation =>
        !string.IsNullOrEmpty(RequestedName) &&
        !string.Equals(CurrentName, RequestedName, StringComparison.OrdinalIgnoreCase);

    public bool RequiresRestore =>
        RequiresActivation && !string.IsNullOrEmpty(CurrentName);

    private static string? Normalize(string? name)
    {
        if (name is null)
            return null;

        var trimmed = name.Trim();
        return trimmed.Length == 0 ? null : trimmed;
    }
}
