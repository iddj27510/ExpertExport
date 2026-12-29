using System;
using System.Collections.Generic;

namespace InventorExport.Engines;

/// <summary>Validated STEP translator option values. AP214 uses Inventor protocol value 3.</summary>
public static class StepExportOptions
{
    public const int Ap214 = 3;
    public const int Ap203 = 2;

    public static IReadOnlyDictionary<string, int> Create(int applicationProtocolType)
    {
        if (applicationProtocolType is not (Ap203 or Ap214))
            throw new ArgumentOutOfRangeException(nameof(applicationProtocolType), "Only AP203 and AP214 are supported.");
        return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["ApplicationProtocolType"] = applicationProtocolType
        };
    }
}