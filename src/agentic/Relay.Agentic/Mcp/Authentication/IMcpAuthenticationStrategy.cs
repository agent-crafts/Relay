using Relay.Agentic.Abstractions.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp.Authentication;

/// <summary>Applies authentication credentials to an outgoing MCP request.</summary>
internal interface IMcpAuthenticationStrategy
{
    string Apply(HttpRequestMessage request, McpCredential credential);
}
