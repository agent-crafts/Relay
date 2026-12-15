using Relay.Agentic.Abstractions.Mcp;

namespace Relay.Agentic.Mcp.Clients;

/// <summary>Identifies a connection by its endpoint and credential reference.</summary>
internal readonly record struct McpConnectionIdentity(
    string Endpoint,
    string? CredentialReference)
{
    public static McpConnectionIdentity From(McpConnectionOptions connection) =>
        new(connection.Endpoint.AbsoluteUri, connection.CredentialReference);
}
