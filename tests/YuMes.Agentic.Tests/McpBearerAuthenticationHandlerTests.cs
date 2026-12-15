using Relay.Agentic.Mcp.Authentication;
using Relay.Agentic.Mcp.Authentication.Strategies;
using Relay.Agentic.Mcp.Clients;
using Relay.Agentic.Mcp.Transport;
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Mcp;
using Relay.Agentic.Abstractions.Mcp.Authentication;
using System.Net;
using Relay.Agentic.Abstractions.Mcp;

namespace Relay.Agentic.Tests;

public sealed class McpBearerAuthenticationHandlerTests : IDisposable
{
    private readonly ServiceProvider _services = CreateServices();

    private static ServiceProvider CreateServices()
    {
        var services = new ServiceCollection();
        services.AddMcp();
        return services.BuildServiceProvider();
    }

    public void Dispose() => _services.Dispose();

    private static readonly Uri Endpoint = new("https://example.com/mcp");

    [Fact]
    public async Task SendsTokenOnlyToConfiguredEndpoint()
    {
        var provider = new Provider("test-token");
        var sink = new Sink();
        using var client = CreateClient(provider, sink);
        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint);
        using var response = await client.SendAsync(request);
        Assert.Equal("Bearer test-token", sink.Authorization);
        Assert.Null(request.Headers.Authorization);
        Assert.Equal(1, provider.Calls);
    }

    [Theory]
    [InlineData("https://other.example.com/mcp")]
    [InlineData("https://example.com/other")]
    public async Task RejectsDifferentDestination(string destination)
    {
        var provider = new Provider("test-token");
        var sink = new Sink();
        using var client = CreateClient(provider, sink);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => client.GetAsync(destination));
        Assert.Equal(0, provider.Calls);
        Assert.Equal(0, sink.Calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid token")]
    [InlineData("invalid\r\nheader")]
    public async Task RejectsInvalidToken(string token)
    {
        var sink = new Sink();
        using var client = CreateClient(new Provider(token), sink);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => client.GetAsync(Endpoint));
        Assert.Equal(0, sink.Calls);
    }

    private HttpClient CreateClient(Provider provider, Sink sink) =>
        new(new McpAuthenticationHandler(new McpConnectionOptions(Endpoint, "atlas"), provider, _services.GetRequiredService<McpAuthenticationStrategyFactory>(), sink));

    private sealed class Provider(string token) : IMcpCredentialProvider
    {
        public int Calls { get; private set; }
        public Task<McpCredential> GetCredentialAsync(McpConnectionOptions connection, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult<McpCredential>(new BearerCredential(token));
        }
    }

    private sealed class Sink : HttpMessageHandler
    {
        public int Calls { get; private set; }
        public string? Authorization { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            Authorization = request.Headers.Authorization?.ToString();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
