namespace Relay.Agentic.Abstractions.Tools.Mcp;

/// <summary>Identifies a remote capability to resolve for an agent run.</summary>
public sealed record McpToolDefinition(
    string Name,
    string Description,
    Uri Endpoint,
    string RemoteName) : AgentToolDefinition(Name, Description);
