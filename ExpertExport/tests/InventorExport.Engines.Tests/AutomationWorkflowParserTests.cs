using System;
using InventorExport.Core;
using InventorExport.Core.Automation;
using Newtonsoft.Json.Linq;
using Xunit;

namespace InventorExport.Engines.Tests;

public sealed class AutomationWorkflowParserTests
{
    [Fact]
    public void OversizedWorkflowJsonIsRejectedBeforeParsing()
    {
        var json = "{" + new string('A', RuntimeDefaults.AutomationMaxWorkflowJsonBytes) + "}";

        var error = Record.Exception(() => AutomationWorkflowParser.Parse(json));

        Assert.IsType<ArgumentException>(error);
        Assert.Contains("may not exceed", error!.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ExcessiveActionCountIsRejected()
    {
        var actions = new JArray();
        for (var index = 0; index < RuntimeDefaults.AutomationMaxWorkflowActions + 1; index++)
        {
            actions.Add(new JObject
            {
                ["type"] = "export",
                ["source"] = "part.ipt",
                ["output"] = "out"
            });
        }
        var json = new JObject { ["id"] = "workflow", ["actions"] = actions }.ToString();

        var error = Record.Exception(() => AutomationWorkflowParser.Parse(json));

        Assert.IsType<ArgumentException>(error);
        Assert.Contains("at most", error!.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ManualWorkflowWithExcessiveActionsIsRejectedByPlanner()
    {
        var workflow = new AutomationWorkflow { Id = "workflow" };
        for (var index = 0; index < RuntimeDefaults.AutomationMaxWorkflowActions + 1; index++)
        {
            workflow.Actions.Add(new AutomationWorkflowAction
            {
                Source = "part.ipt",
                Output = "out"
            });
        }

        var error = Record.Exception(() => AutomationWorkflowParser.Plan(workflow));

        Assert.IsType<ArgumentException>(error);
        Assert.Contains("at most", error!.Message, StringComparison.OrdinalIgnoreCase);
    }
}
