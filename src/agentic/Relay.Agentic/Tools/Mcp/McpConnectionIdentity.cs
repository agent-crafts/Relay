using Relay.Agentic.Abstractions.Mcp;

namespace Relay.Agentic.Tools.Mcp;

internal static class McpConnectionIdentity
{
    internal static (string Endpoint, string? CredentialReference) GetKey(McpConnectionOptions connection) =>
        (connection.Endpoint.AbsoluteUri, connection.CredentialReference);
}
