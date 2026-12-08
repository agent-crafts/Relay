using Relay.Agentic.Abstractions.Tools;
using Relay.Application.Tools.Queries;
using Relay.Domain.Enums;

namespace Relay.Application.Tests.Agents;

public class ListToolsTests
{
    [Fact]
    public void Lists_registered_tools_and_current_permissions_without_invoking_handlers()
    {
        var tools = new ListToolsHandler([new Provider("unknown_tool"), new Provider("list_engineering_agents")]).Handle();
        Assert.Equal(2, tools.Count);
        Assert.Equal("list_engineering_agents", tools[0].Name);
        Assert.Equal(AgentRole.Architect, Assert.Single(tools[0].AllowedRoles));
        Assert.Empty(tools[1].AllowedRoles);
    }

    private sealed class Provider(string name) : INativeToolDefinition
    {
        public NativeToolDefinition GetDefinition() => new(name, "Test tool",
            (Func<string>)(() => throw new InvalidOperationException("Catalog must not execute tools")));
    }
}
