namespace Relay.Agentic.Abstractions.Mcp.Authentication;

/// <summary>Base type for transient MCP authentication credentials. Never serialize or log credential values.</summary>
public abstract class McpCredential
{
    /// <summary>Returns a redacted representation without exposing credential values.</summary>
    public sealed override string ToString() => "[REDACTED]";
}
