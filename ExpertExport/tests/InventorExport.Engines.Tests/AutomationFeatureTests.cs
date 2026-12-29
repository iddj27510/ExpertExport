using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class AutomationFeatureTests
{
    [Fact]
    public void ProAutomationIsTheOnlyImplementedPaidFlag()
    {
        var definition = FeatureCatalog.Find(Feature.ProAutomation);

        Assert.NotNull(definition);
        Assert.Equal(FeatureAvailability.Implemented, definition!.Availability);
        Assert.Equal(Edition.Paid, definition.RequiredEdition);
        Assert.Single(FeatureCatalog.All, item => item.RequiredEdition == Edition.Paid);
    }

    [Theory]
    [InlineData(Feature.BatchQueue)]
    [InlineData(Feature.WatchFolder)]
    [InlineData(Feature.Scheduling)]
    [InlineData(Feature.AdvancedBatchRules)]
    [InlineData(Feature.AutomationProfiles)]
    [InlineData(Feature.DeliveryPackaging)]
    [InlineData(Feature.PrioritySupport)]
    [InlineData(Feature.VaultIntegration)]
    [InlineData(Feature.ZipDelivery)]
    [InlineData(Feature.CloudDelivery)]
    [InlineData(Feature.WebhookDelivery)]
    [InlineData(Feature.LocalFirstAi)]
    public void ReservedLaterFeaturesAreNotInRuntimeCatalog(Feature feature)
    {
        Assert.Null(FeatureCatalog.Find(feature));
        var service = new EntitlementService(new EntitlementServiceOptions { EnablePersistence = false, MachineHash = "test" });
        Assert.False(service.IsAvailable(feature));
    }
}
