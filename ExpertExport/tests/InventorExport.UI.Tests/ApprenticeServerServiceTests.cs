using System;
using InventorExport.UI;
using Xunit;

namespace InventorExport.UI.Tests;

public sealed class ApprenticeServerServiceTests
{
    [Fact]
    public void V1StatusUsesStandaloneApprenticeServerProgId()
    {
        Assert.Equal("Inventor.ApprenticeServer", ApprenticeServerService.ProgId);
        Assert.Contains("ApprenticeServerProgId=Inventor.ApprenticeServer", ApprenticeServerService.GetReportLines());
    }

    [Fact]
    public void V1NeverActivatesApprenticeCom()
    {
        var snapshot = ApprenticeServerService.Inspect("C:\\does-not-exist.ipt");

        Assert.False(snapshot.IsAvailable);
        Assert.Equal("DISABLED", snapshot.ProbeStatus);
        Assert.Contains("disabled", snapshot.Error, StringComparison.OrdinalIgnoreCase);
    }
}