using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class CapabilityRegistryTests
{
    private sealed class RegistryDocument
    {
        public List<CapabilityEntry> Capabilities { get; set; } = new();
    }

    private sealed class CapabilityEntry
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Phase { get; set; } = string.Empty;
        public string? Milestone { get; set; }
        public string Edition { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Complexity { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string Acceptance { get; set; } = string.Empty;
        public string? RuntimeFeature { get; set; }
        public string? EntitlementFlag { get; set; }
    }

    private static RegistryDocument LoadRegistry()
    {
        var assembly = Assembly.GetExecutingAssembly();
        const string resourceName = "InventorExport.Engines.Tests.CapabilityRegistry.json";
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("Capability registry resource is missing: " + resourceName);
        using var reader = new StreamReader(stream);
        var json = reader.ReadToEnd();
        return JsonSerializer.Deserialize<RegistryDocument>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidOperationException("Capability registry is empty.");
    }

    [Fact]
    public void RegistryHasUniqueIdsAndNames()
    {
        var capabilities = LoadRegistry().Capabilities;

        Assert.NotEmpty(capabilities);
        Assert.Equal(capabilities.Count, capabilities.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(capabilities.Count, capabilities.Select(item => item.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public void EveryCapabilityHasOwnerStatusPhaseAndAcceptance()
    {
        var capabilities = LoadRegistry().Capabilities;

        Assert.All(capabilities, item =>
        {
            Assert.False(string.IsNullOrWhiteSpace(item.Id));
            Assert.False(string.IsNullOrWhiteSpace(item.Name));
            Assert.False(string.IsNullOrWhiteSpace(item.Category));
            Assert.False(string.IsNullOrWhiteSpace(item.Description));
            Assert.Contains(item.Phase, new[] { "V1", "V2", "V3" });
            Assert.Contains(item.Edition, new[] { "Free", "Pro", "TBD" });
            Assert.Contains(item.Status, new[] { "Implemented", "Later" });
            Assert.Contains(item.Complexity, new[] { "S", "M", "L", "XL" });
            Assert.False(string.IsNullOrWhiteSpace(item.Owner));
            Assert.False(string.IsNullOrWhiteSpace(item.Acceptance));
        });
    }

    [Fact]
    public void V1ContainsOnlyImplementedCapabilities()
    {
        var capabilities = LoadRegistry().Capabilities;

        Assert.All(capabilities.Where(item => item.Phase == "V1"), item =>
            Assert.Equal("Implemented", item.Status));
        Assert.All(capabilities.Where(item => item.Phase != "V1"), item =>
        {
            Assert.Equal("Later", item.Status);
            Assert.Null(item.RuntimeFeature);
        });
    }

    [Fact]
    public void RuntimeCatalogMatchesRegistry()
    {
        var capabilities = LoadRegistry().Capabilities;

        foreach (var definition in FeatureCatalog.All)
        {
            var matches = capabilities.Where(item => item.RuntimeFeature == definition.Feature.ToString()).ToArray();
            Assert.NotEmpty(matches);
            Assert.All(matches, item =>
            {
                Assert.Equal("V1", item.Phase);
                Assert.Equal("Implemented", item.Status);
                Assert.Equal(definition.RequiredEdition == Edition.Paid ? "Pro" : "Free", item.Edition);
            });
        }

        foreach (var item in capabilities.Where(item => !string.IsNullOrWhiteSpace(item.RuntimeFeature)))
        {
            Assert.True(Enum.TryParse<Feature>(item.RuntimeFeature!, out var feature));
            Assert.NotNull(FeatureCatalog.Find(feature));
        }
    }

    [Fact]
    public void ProV1UsesSingleEntitlementFlag()
    {
        var capabilities = LoadRegistry().Capabilities;
        var proV1 = capabilities.Where(item => item.Phase == "V1" && item.Edition == "Pro").ToArray();

        Assert.NotEmpty(proV1);
        Assert.All(proV1, item => Assert.Equal("ProAutomation", item.EntitlementFlag));
        Assert.All(capabilities.Where(item => item.Phase == "V1" && item.Edition == "Free"),
            item => Assert.Null(item.EntitlementFlag));
        Assert.Single(FeatureCatalog.All, item => item.RequiredEdition == Edition.Paid);
    }

    [Fact]
    public void ProjectModeIsFreeV1Point1Capability()
    {
        var item = LoadRegistry().Capabilities.Single(capability => capability.Id == "scope.project");

        Assert.Equal("V1", item.Phase);
        Assert.Equal("V1.1", item.Milestone);
        Assert.Equal("Free", item.Edition);
        Assert.Equal("Implemented", item.Status);
        Assert.Null(item.EntitlementFlag);
    }

    [Fact]
    public void V1IncludesCoreFormatsAndExcludesRemovedPremiumPromises()
    {
        var capabilities = LoadRegistry().Capabilities;
        var v1Ids = capabilities.Where(item => item.Phase == "V1").Select(item => item.Id).ToArray();

        Assert.Contains("export.dxf", v1Ids);
        Assert.Contains("export.pdf", v1Ids);
        Assert.Contains("export.step-ap214", v1Ids);
        Assert.Contains("export.stl", v1Ids);
        Assert.DoesNotContain("export.dwg", v1Ids);
        Assert.DoesNotContain("export.dwf", v1Ids);
        Assert.DoesNotContain("export.iges", v1Ids);
        Assert.DoesNotContain("export.sat", v1Ids);
        Assert.DoesNotContain("export.ifc", v1Ids);
        Assert.DoesNotContain("export.obj", v1Ids);
        Assert.DoesNotContain("export.fbx", v1Ids);
        Assert.DoesNotContain("export.usdz", v1Ids);
        Assert.DoesNotContain("priority.support", v1Ids);
    }
}
