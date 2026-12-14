using Microsoft.Extensions.Configuration;
using Relay.Agentic.Abstractions.Tools.Mcp;

namespace Relay.Application.Tools.Mcp;

/// <summary>Resolves explicitly configured credentials from host configuration.
/// Supply token values through a protected configuration source, never source control.
/// </summary>
internal sealed class ConfiguredMcpCredentialProvider(IConfiguration configuration) : IMcpCredentialProvider
{
    public Task<string> GetBearerTokenAsync(McpConnectionDefinition connection,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        cancellationToken.ThrowIfCancellationRequested();

        var reference = connection.CredentialReference;
        if (string.IsNullOrWhiteSpace(reference) ||
            !reference.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_'))
            throw new UnauthorizedAccessException("MCP credential reference is invalid.");

        var section = configuration.GetSection($"McpCredentials:{reference}");
        if (!Uri.TryCreate(section["Endpoint"], UriKind.Absolute, out var endpoint) ||
            !string.Equals(endpoint.AbsoluteUri, connection.Endpoint.AbsoluteUri, StringComparison.Ordinal) ||
            !DateTimeOffset.TryParse(section["ExpiresAtUtc"], System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal, out var expires) ||
            expires <= DateTimeOffset.UtcNow)
            throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized.");

        var token = section["Token"];
        if (string.IsNullOrWhiteSpace(token))
            throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized.");

        return Task.FromResult(token);
    }
}
