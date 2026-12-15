using Relay.Application.Tools.Mcp.Helpers;
using Mediator;
using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed record DiscoverMcpToolsQuery(
    string Endpoint,
    McpAuthenticationType AuthenticationType,
    string? BearerToken,
    DateTimeOffset? ExpiresAtUtc) : IQuery<IReadOnlyList<McpToolDescriptor>>
{
    public McpCredential? Credential { get; init; }

    public override string ToString() => nameof(DiscoverMcpToolsQuery);
}

public sealed class DiscoverMcpToolsHandler(IMcpToolDiscovery discovery)
    : IQueryHandler<DiscoverMcpToolsQuery, IReadOnlyList<McpToolDescriptor>>
{
    public async ValueTask<IReadOnlyList<McpToolDescriptor>> Handle(DiscoverMcpToolsQuery query, CancellationToken token)
    {
        var (endpoint, authenticationType, bearerToken, expiresAtUtc) = query;
        var uri = new Uri(endpoint, UriKind.Absolute);

        if (authenticationType == McpAuthenticationType.None && string.IsNullOrEmpty(bearerToken) && expiresAtUtc is null && query.Credential is null)
            return await discovery.DiscoverAsync(uri, token);

        var credential = query.Credential ?? (bearerToken is null ? null : new BearerCredential(bearerToken));
        if (!McpCredentialValidation.IsValid(authenticationType, credential, expiresAtUtc))
            throw new ArgumentException("Invalid authentication settings.");

        var connection = new McpConnectionDefinition(uri, "registration");
        var credentialProvider = new RegistrationCredential(connection, credential!);

        return await discovery.DiscoverAuthenticatedAsync(connection, credentialProvider, token);
    }

    private sealed class RegistrationCredential(McpConnectionDefinition expected, McpCredential credential) : IMcpCredentialProvider
    {
        public Task<McpCredential> GetCredentialAsync(McpConnectionDefinition connection, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (connection != expected)
                throw new UnauthorizedAccessException("Invalid registration connection.");
            return Task.FromResult(credential);
        }

        public async Task<string> GetBearerTokenAsync(McpConnectionDefinition connection, CancellationToken cancellationToken = default) =>
            await GetCredentialAsync(connection, cancellationToken) is BearerCredential bearer
                ? bearer.Token : throw new UnauthorizedAccessException("Invalid bearer credential.");
    }
}
