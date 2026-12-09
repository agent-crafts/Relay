using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.Abstractions.Tools.Mcp;

namespace Relay.Agentic.Tests.Runtime;

public sealed class McpRuntimeTests
{
    [Fact]
    public async Task Discovery_UnconfiguredEndpoint_IsDenied()
    {
        var services = new ServiceCollection();
        services.AddAgenticAI(options => options.UseOpenAI(null));
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var discovery = scope.ServiceProvider.GetRequiredService<IMcpToolDiscovery>();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            discovery.DiscoverAsync(new Uri("https://example.invalid/mcp")));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Runtime_MissingOrDeniedAuthorization_RejectsBeforeConnection(bool callback)
    {
        var services = new ServiceCollection();
        services.AddAgenticAI(options => options.UseOpenAI(null));
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var runtime = scope.ServiceProvider.GetRequiredService<IAgentRuntime>();
        var tool = new McpToolDefinition("remote_tool", "Read remote data",
            new Uri("https://example.invalid/mcp"), "remote")
        {
            Authorize = callback ? _ => Task.FromResult(false) : null
        };
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => runtime.RunAsync(
            new AgentRunRequest(new AgentDefinition("Atlas", "Read data"), "Read", Tools: [tool])));
    }
}
