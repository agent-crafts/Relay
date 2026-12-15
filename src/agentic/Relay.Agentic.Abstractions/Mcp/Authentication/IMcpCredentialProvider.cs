using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;

namespace Relay.Agentic.Abstractions.Tools.Mcp;

/// <summary>
/// Resolves bearer credentials for trusted MCP connections. Implementations must
/// authorize the credential reference for the exact endpoint and execution scope.
/// Never expose returned credentials to the model, tool arguments or logs.
/// </summary>
public interface IMcpCredentialProvider
{
    /// <summary>Resolves transient credentials for the exact trusted connection.</summary>
    async Task<McpCredential> GetCredentialAsync(
        McpConnectionDefinition connection,
        CancellationToken cancellationToken = default) =>
        new BearerCredential(await GetBearerTokenAsync(connection, cancellationToken));

    /// <summary>
    /// Resolves a bearer token for an authenticated connection. Implementations
    /// must fail closed when the credential is missing, expired or unauthorized.
    /// Anonymous connections must not invoke this method.
    /// </summary>
    Task<string> GetBearerTokenAsync(
        McpConnectionDefinition connection,
        CancellationToken cancellationToken = default);
}
