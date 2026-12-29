using System;
using Xunit;

namespace InventorExport.UI.Tests;

/// <summary>
/// Marks a test as requiring a real Autodesk Inventor COM runtime. The test is skipped, and reported
/// as PENDING by the Group 5 runner, unless EXPERTEXPORT_RUN_INVENTOR_TESTS=1 is explicitly set.
/// </summary>
public sealed class InventorRuntimeFactAttribute : FactAttribute
{
    public InventorRuntimeFactAttribute()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("EXPERTEXPORT_RUN_INVENTOR_TESTS"), "1", StringComparison.OrdinalIgnoreCase))
        {
            Skip = "PENDING: set EXPERTEXPORT_RUN_INVENTOR_TESTS=1 to run real Inventor integration tests.";
            return;
        }

        if (!InventorRuntimeTestEnvironment.IsInventorRegistered)
        {
            Skip = "PENDING: Inventor.Application COM server is not registered on this machine.";
            return;
        }

        if (string.IsNullOrWhiteSpace(InventorRuntimeTestEnvironment.SamplePath))
        {
            Skip = "PENDING: set EXPERTEXPORT_INVENTOR_SAMPLE to a sheet-metal .ipt file.";
        }
    }
}
