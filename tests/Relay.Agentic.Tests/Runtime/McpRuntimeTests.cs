using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Core;
using Relay.Agentic.Abstractions.Mcp;

namespace Relay.Agentic.Tests.Runtime;

public sealed class McpRuntimeTests
{
    [Theory]
    [InlineData("https://10.0.0.1/mcp")]
    [InlineData("https://169.254.169.254/mcp")]
    [InlineData("https://[fc00::1]/mcp")]
    [InlineData("https://[::ffff:192.168.1.1]/mcp")]
    public async Task Discovery_PrivateEndpoint_IsDenied(string endpoint)
    {
        var services = new ServiceCollection();
        services.AddAgenticAI(options => options.UseOpenAI(null));
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        var discovery = scope.ServiceProvider.GetRequiredService<IMcpToolDiscovery>();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            discovery.DiscoverAsync(new McpConnectionDefinition(new Uri(endpoint))));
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
        var runtime = scope.ServiceProvider.GetRequiredService<IAgentRunner>();
        var tool = new McpToolDefinition("remote_tool", "Read remote data",
            new McpConnectionDefinition(new Uri("https://example.invalid/mcp")), "remote")
        {
            Authorize = callback ? _ => Task.FromResult(false) : null
        };
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => runtime.RunAsync(
            new AgentRunRequest(new AgentDefinition("Atlas", "Read data"), "Read", Tools: [tool])));
    }
}
