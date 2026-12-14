using Relay.Application.Tools.Mcp.Helpers;
using Mediator;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed record DiscoverMcpToolsQuery(
    string Endpoint,
    McpAuthenticationType AuthenticationType,
    string? BearerToken,
    DateTimeOffset? ExpiresAtUtc) : IQuery<IReadOnlyList<McpToolDescriptor>>
{
    public override string ToString() => nameof(DiscoverMcpToolsQuery);
}

public sealed class DiscoverMcpToolsHandler(IMcpToolDiscovery discovery)
    : IQueryHandler<DiscoverMcpToolsQuery, IReadOnlyList<McpToolDescriptor>>
{
    public async ValueTask<IReadOnlyList<McpToolDescriptor>> Handle(DiscoverMcpToolsQuery query, CancellationToken token)
    {
        var (endpoint, authenticationType, bearerToken, expiresAtUtc) = query;
        var uri = new Uri(endpoint, UriKind.Absolute);

        if (authenticationType == McpAuthenticationType.None && string.IsNullOrEmpty(bearerToken) && expiresAtUtc is null)
            return await discovery.DiscoverAsync(uri, token);

        if (authenticationType != McpAuthenticationType.BearerToken || !McpBearerTokenValidation.IsValid(bearerToken, expiresAtUtc))
            throw new ArgumentException("Invalid authentication settings.");

        var connection = new McpConnectionDefinition(uri, "registration");
        var credentialProvider = new RegistrationCredential(bearerToken!);

        return await discovery.DiscoverAuthenticatedAsync(connection, credentialProvider, token);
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
