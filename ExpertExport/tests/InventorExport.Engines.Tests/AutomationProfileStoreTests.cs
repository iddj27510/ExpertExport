using System;
using System.IO;
using InventorExport.Engines;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class AutomationProfileStoreTests
{
    [Fact]
    public void SaveLoadDelete_RoundTripsProfile()
    {
        var path = Path.Combine(Path.GetTempPath(), "ExpertExport-Profile-" + Guid.NewGuid().ToString("N") + ".json");
        try
        {
            var store = new AutomationProfileStore(path);
            var saved = store.Save(new AutomationProfile { Name = "Sheet metal", InputFolder = @"C:\in", OutputFolder = @"C:\out" });
            var reloaded = new AutomationProfileStore(path);

            Assert.Equal(saved.Id, Assert.Single(reloaded.GetProfiles()).Id);
            Assert.True(reloaded.Delete(saved.Id));
            Assert.Empty(reloaded.GetProfiles());
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }
}
