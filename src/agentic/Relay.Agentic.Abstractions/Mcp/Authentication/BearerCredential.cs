namespace Relay.Agentic.Abstractions.Mcp.Authentication;

/// <summary>Represents a bearer token used to authenticate an MCP request.</summary>
/// <param name="token">The secret bearer token.</param>
public sealed class BearerCredential(string token) : McpCredential
{
    /// <summary>Gets the secret bearer token.</summary>
    public string Token { get; } = token;
}
