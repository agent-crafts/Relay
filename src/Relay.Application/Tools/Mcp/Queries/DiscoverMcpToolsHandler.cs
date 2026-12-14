using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class DiscoverMcpToolsHandler(IMcpToolDiscovery discovery)
{
    public Task<IReadOnlyList<McpToolDescriptor>> HandleAsync(string endpoint, CancellationToken token) =>
        HandleAsync(endpoint, McpAuthenticationType.None, null, null, token);

    public Task<IReadOnlyList<McpToolDescriptor>> HandleAsync(
        string endpoint,
        McpAuthenticationType authenticationType,
        string? bearerToken,
        DateTimeOffset? expiresAtUtc,
        CancellationToken token)
    {
        var uri = new Uri(endpoint, UriKind.Absolute);

        if (authenticationType == McpAuthenticationType.None && string.IsNullOrEmpty(bearerToken) && expiresAtUtc is null)
            return discovery.DiscoverAsync(uri, token);

        if (authenticationType != McpAuthenticationType.BearerToken || !McpBearerTokenValidation.IsValid(bearerToken, expiresAtUtc))
            throw new ArgumentException("Invalid authentication settings.");

        var connection = new McpConnectionDefinition(uri, "registration");
        var credentialProvider = new RegistrationCredential(bearerToken!);

        return discovery.DiscoverAuthenticatedAsync(connection, credentialProvider, token);
    }

    private sealed class RegistrationCredential(string token) : IMcpCredentialProvider
    {
        public Task<string> GetBearerTokenAsync(McpConnectionDefinition connection, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(token);
        }
    }
}
