namespace InventorExport.Engines.Tests;

using InventorExport.Engines;
using Xunit;

public sealed class ModelStatePlanTests
{
    [Theory]
    [InlineData(null, null, false, false)]
    [InlineData("Primary", "", false, false)]
    [InlineData("Primary", "   ", false, false)]
    [InlineData("Primary", "Primary", false, false)]
    [InlineData("Primary", "primary", false, false)]
    [InlineData("Primary", "Manufacturing", true, true)]
    [InlineData("", "Manufacturing", true, false)]
    public void TransitionRulesAreDeterministic(
        string? current, string? requested, bool requiresActivation, bool requiresRestore)
    {
        var plan = new ModelStatePlan(current, requested);

        Assert.Equal(requiresActivation, plan.RequiresActivation);
        Assert.Equal(requiresRestore, plan.RequiresRestore);
    }

    [Fact]
    public void NamesAreTrimmedBeforeComparison()
    {
        var plan = new ModelStatePlan(" Primary ", " Manufacturing ");

        Assert.Equal("Primary", plan.CurrentName);
        Assert.Equal("Manufacturing", plan.RequestedName);
        Assert.True(plan.RequiresActivation);
        Assert.True(plan.RequiresRestore);
    }
}
