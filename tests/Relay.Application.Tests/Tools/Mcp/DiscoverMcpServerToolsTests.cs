using Relay.Agentic.Abstractions.Mcp.Authentication;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Application.Tools.Mcp.Queries;
using Relay.Domain.Entities;

namespace Relay.Application.Tests.Tools.Mcp;

public sealed class DiscoverMcpServerToolsTests
{
    [Fact]
    public async Task Anonymous_server_uses_unauthenticated_discovery()
    {
        var server = McpServer.Create("Test server", "https://example.org/mcp");
        var discovery = new RecordingDiscovery();
        var query = new DiscoverMcpServerToolsHandler(discovery);

        await query.Handle(new DiscoverMcpServerToolsQuery(server), CancellationToken.None);

        Assert.Equal(new Uri(server.Endpoint), discovery.AnonymousEndpoint);
        Assert.Null(discovery.AuthenticatedConnection);
    }

    [Fact]
    public async Task Bearer_server_passes_its_id_as_the_credential_reference()
    {
        var server = McpServer.Create("Test server", "https://example.org/mcp");
        server.ConfigureBearerAuthentication("protected-test-token", null);
        var discovery = new RecordingDiscovery();
        var credentials = new TestCredentialProvider();
        var query = new DiscoverMcpServerToolsHandler(discovery, credentials);

        await query.Handle(new DiscoverMcpServerToolsQuery(server), CancellationToken.None);

        Assert.Null(discovery.AnonymousEndpoint);
        Assert.Equal(new McpConnectionDefinition(new Uri(server.Endpoint), server.Id.ToString("D")),
            discovery.AuthenticatedConnection);
        Assert.Same(credentials, discovery.CredentialProvider);
    }

    [Fact]
    public async Task Bearer_server_without_a_credential_is_rejected_before_discovery()
    {
        var server = McpServer.Create("Test server", "https://example.org/mcp");
        server.ConfigureBearerAuthentication("protected-test-token", null);
        server.RemoveCredential();
        var discovery = new RecordingDiscovery();
        var query = new DiscoverMcpServerToolsHandler(discovery, new TestCredentialProvider());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(async () => await query.Handle(new DiscoverMcpServerToolsQuery(server), CancellationToken.None));

        Assert.Null(discovery.AnonymousEndpoint);
        Assert.Null(discovery.AuthenticatedConnection);
    }

    private sealed class RecordingDiscovery : IMcpToolDiscovery
    {
        public Uri? AnonymousEndpoint { get; private set; }
        public McpConnectionDefinition? AuthenticatedConnection { get; private set; }
        public IMcpCredentialProvider? CredentialProvider { get; private set; }

        public Task<IReadOnlyList<McpToolDescriptor>> DiscoverAsync(Uri endpoint, CancellationToken cancellationToken = default)
        {
            AnonymousEndpoint = endpoint;
            return Task.FromResult<IReadOnlyList<McpToolDescriptor>>([]);
        }

        public Task<IReadOnlyList<McpToolDescriptor>> DiscoverAuthenticatedAsync(
            McpConnectionDefinition connection,
            IMcpCredentialProvider credentialProvider,
            CancellationToken cancellationToken = default)
        {
            AuthenticatedConnection = connection;
            CredentialProvider = credentialProvider;
            return Task.FromResult<IReadOnlyList<McpToolDescriptor>>([]);
        }
    }

    private sealed class TestCredentialProvider : IMcpCredentialProvider
    {
        public Task<McpCredential> GetCredentialAsync(McpConnectionDefinition connection, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
