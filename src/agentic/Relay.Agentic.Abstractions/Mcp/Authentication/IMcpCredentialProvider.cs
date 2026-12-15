namespace Relay.Agentic.Abstractions.Mcp.Authentication;

/// <summary>Resolves credentials for trusted MCP connections.</summary>
public interface IMcpCredentialProvider
{
    /// <summary>Resolves authorized credentials for the specified connection.</summary>
    /// <remarks>
    /// Authorize the credential reference for the exact endpoint and execution scope.
    /// Reject missing, expired, or unauthorized credentials. Do not invoke for anonymous
    /// connections or expose secrets to models, tool arguments, or logs.
    /// </remarks>
    Task<McpCredential> GetCredentialAsync(
        McpConnectionDefinition connection,
        CancellationToken cancellationToken = default);
}
