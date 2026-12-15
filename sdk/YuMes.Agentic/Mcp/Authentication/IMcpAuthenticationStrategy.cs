using YuMes.Agentic.Abstractions.Mcp.Authentication;

namespace YuMes.Agentic.Mcp.Authentication;

/// <summary>Applies authentication credentials to an outgoing MCP request.</summary>
internal interface IMcpAuthenticationStrategy
{
    string Apply(HttpRequestMessage request, McpCredential credential);
}
