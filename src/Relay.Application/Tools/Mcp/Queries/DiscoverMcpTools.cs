using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class DiscoverMcpToolsHandler(IMcpToolDiscovery discovery)
{
    public Task<IReadOnlyList<McpToolDescriptor>> HandleAsync(string endpoint, CancellationToken token) =>
        discovery.DiscoverAsync(new Uri(endpoint, UriKind.Absolute), token);
    public Task<IReadOnlyList<McpToolDescriptor>> HandleAsync(string endpoint, McpAuthenticationType authenticationType,
        string? bearerToken, DateTimeOffset? expiresAtUtc, CancellationToken token)
    {
        var uri = new Uri(endpoint, UriKind.Absolute);
        if (authenticationType == McpAuthenticationType.None && string.IsNullOrEmpty(bearerToken) && expiresAtUtc is null)
            return discovery.DiscoverAsync(uri, token);
        if (authenticationType != McpAuthenticationType.BearerToken || string.IsNullOrWhiteSpace(bearerToken) ||
            bearerToken.Length > 8192 || bearerToken.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_' or '~' or '+' or '/' or '=')) ||
            expiresAtUtc <= DateTimeOffset.UtcNow)
            throw new ArgumentException("Invalid authentication settings.");
        return discovery.DiscoverAuthenticatedAsync(new McpConnectionDefinition(uri, "registration"), new RegistrationCredential(bearerToken), token);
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
