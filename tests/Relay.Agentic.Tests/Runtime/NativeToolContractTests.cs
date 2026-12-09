using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Tools.Native;

namespace Relay.Agentic.Tests.Runtime;

public sealed class NativeToolContractTests
{
    [Fact]
    public void RunRequest_WithoutTools_PreservesExistingCallers()
    {
        var request = new AgentRunRequest(new AgentDefinition("Atlas", "Plan engineering work"), "Plan a task");

        Assert.Null(request.Tools);
    }

    [Fact]
    public void RunRequest_CarriesNativeDefinitionWithoutInvokingHandler()
    {
        var calls = 0;
        Func<string> handler = () => { calls++; return "team"; };
        var definition = new NativeToolDefinition("get_engineering_team", "Read team members", handler);
        var request = new AgentRunRequest(new AgentDefinition("Atlas", "Plan engineering work"), "Plan a task",
            Tools: [definition]);

        Assert.Same(definition, Assert.Single(request.Tools!));
        Assert.IsAssignableFrom<ToolDefinition>(definition);
        Assert.Equal("get_engineering_team", definition.Name);
        Assert.Equal("Read team members", definition.Description);
        Assert.Same(handler, definition.Handler);
        Assert.Equal(0, calls);
    }
}
