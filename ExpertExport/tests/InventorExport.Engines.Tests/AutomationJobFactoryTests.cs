using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class AutomationJobFactoryTests
{
    [Fact]
    public void Create_PreservesPdfProfileFormat()
    {
        var profile = new AutomationProfile
        {
            Id = "profile-pdf",
            InputFolder = @"C:\in",
            OutputFolder = @"C:\out",
            Format = "PDF"
        };

        var item = AutomationJobFactory.Create(profile, @"C:\in\Part.ipt");

        Assert.Equal("PDF", item.Format);
    }

    [Fact]
    public void Create_SnapshotsProfileSettingsIntoQueueItem()
    {
        var profile = new AutomationProfile
        {
            Id = "profile-1",
            InputFolder = @"C:\in",
            OutputFolder = @"C:\out",
            Format = "STEP",
            FileNameTemplate = "{doc:Name}-{doc:Ext}",
            DeliveryMode = "ZIP",
            PackageName = "Delivery"
        };

        var item = AutomationJobFactory.Create(profile, @"C:\in\Part.ipt");

        Assert.Equal("STEP", item.Format);
        Assert.Equal("profile-1", item.AutomationProfileId);
        Assert.Equal("ZIP", item.DeliveryMode);
        Assert.Equal("Delivery", item.PackageName);
        Assert.Equal("profile-1", item.DeliveryGroupId);
    }
}
