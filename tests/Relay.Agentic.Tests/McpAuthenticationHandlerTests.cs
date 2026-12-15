using System.Net;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;
using Relay.Agentic.Tools.Mcp;

namespace Relay.Agentic.Tests;

public sealed class McpAuthenticationHandlerTests
{
    private static readonly Uri Endpoint = new("https://example.com/mcp");

    [Theory]
    [InlineData(false, "Authorization", "Basic dXNlcjpwYXNz")]
    [InlineData(true, "X-API-Key", "test-key")]
    public async Task SendsAndRemovesCredentialHeader(bool apiKey, string header, string expected)
    {
        McpCredential credential = apiKey ? new ApiKeyCredential(header, "test-key") : new BasicCredential("user", "pass");
        var sink = new Sink(header);
        using var client = new HttpClient(new McpAuthenticationHandler(new McpConnectionDefinition(Endpoint, "test"), new Provider(credential), sink));
        using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint);
        using var response = await client.SendAsync(request);
        Assert.Equal(expected, sink.Value);
        Assert.False(request.Headers.Contains(header));
    }

    [Theory]
    [InlineData("Host")]
    [InlineData("Authorization")]
    [InlineData("X-Forwarded-For")]
    public async Task RejectsUnsafeApiKeyHeader(string header)
    {
        var sink = new Sink(header);
        using var client = new HttpClient(new McpAuthenticationHandler(new McpConnectionDefinition(Endpoint, "test"), new Provider(new ApiKeyCredential(header, "test-key")), sink));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => client.GetAsync(Endpoint));
        Assert.Equal(0, sink.Calls);
    }

    private sealed class Provider(McpCredential credential) : IMcpCredentialProvider
    {
        public Task<McpCredential> GetCredentialAsync(McpConnectionDefinition connection, CancellationToken cancellationToken = default) => Task.FromResult(credential);
        public Task<string> GetBearerTokenAsync(McpConnectionDefinition connection, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }

    private sealed class Sink(string header) : HttpMessageHandler
    {
        public string? Value { get; private set; }
        public int Calls { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            Value = request.Headers.TryGetValues(header, out var values) ? values.Single() : null;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
