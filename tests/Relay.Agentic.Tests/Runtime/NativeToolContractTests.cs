using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tests.Runtime;

public sealed class NativeToolContractTests
{
    [Fact]
    public void RunRequest_WithoutTools_PreservesExistingCallers()
    {
        var request = new AgentRunRequest(new AgentDefinition("Atlas", "Plan engineering work"), "Plan a task");

        Assert.Null(request.NativeTools);
    }

    [Fact]
    public void RunRequest_CarriesNativeDefinitionWithoutInvokingHandler()
    {
        var calls = 0;
        Func<string> handler = () => { calls++; return "team"; };
        var definition = new NativeToolDefinition("get_engineering_team", "Read team members", handler);
        var request = new AgentRunRequest(new AgentDefinition("Atlas", "Plan engineering work"), "Plan a task",
            NativeTools: [definition]);

        Assert.Same(definition, Assert.Single(request.NativeTools!));
        Assert.Same(handler, definition.Handler);
        Assert.Equal(0, calls);
    }
}
