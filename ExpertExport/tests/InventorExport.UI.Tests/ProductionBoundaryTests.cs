using System;
using InventorExport.AddIn;
using InventorExport.Core;
using InventorExport.Engines.ExportScope;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class ProductionBoundaryTests
{
    [Theory]
    [InlineData(typeof(InventorDocumentCollector))]
    [InlineData(typeof(MainWindow))]
    [InlineData(typeof(ExportScopePolicy))]
    [InlineData(typeof(RuntimeDefaults))]
    public void ProductionAssemblyDoesNotReferenceTestInfrastructure(Type assemblyType)
    {
        var references = assemblyType.Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(references, reference => IsTestInfrastructure(reference.Name));
    }

    private static bool IsTestInfrastructure(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        return name.Contains(".Tests", StringComparison.OrdinalIgnoreCase) ||
               name.Contains("xunit", StringComparison.OrdinalIgnoreCase) ||
               name.Contains("coverlet", StringComparison.OrdinalIgnoreCase) ||
               name.Contains("Microsoft.NET.Test.Sdk", StringComparison.OrdinalIgnoreCase) ||
               name.Contains("testhost", StringComparison.OrdinalIgnoreCase);
    }
}
