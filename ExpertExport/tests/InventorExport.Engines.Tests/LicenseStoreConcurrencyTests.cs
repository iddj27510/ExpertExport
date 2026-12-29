using System;
using System.IO;
using System.Threading.Tasks;
using InventorExport.Core;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class LicenseStoreConcurrencyTests
{
    [Fact]
    public void ConcurrentReadsAndWritesDoNotCorruptState()
    {
        var root = Path.Combine(Path.GetTempPath(), "ExpertExport-LicenseConcurrency-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var store = new LicenseStore(
                Path.Combine(root, "license.key"),
                Path.Combine(root, "license-state.json"));
            store.SaveKey("test-key");
            store.SaveLastSeenUtc(DateTimeOffset.UtcNow);

            Parallel.For(0, 64, index =>
            {
                if (index % 2 == 0)
                {
                    store.SaveLastSeenUtc(DateTimeOffset.UtcNow);
                }
                else
                {
                    Assert.NotNull(store.LoadLastSeenUtc());
                    Assert.Equal("test-key", store.LoadKey());
                }
            });

            Assert.Equal("test-key", store.LoadKey());
            Assert.NotNull(store.LoadLastSeenUtc());
        }
        finally
        {
            try { Directory.Delete(root, true); } catch { }
        }
    }
}
