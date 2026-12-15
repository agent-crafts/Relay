namespace Relay.Agentic.Abstractions.Tools.Mcp.Authentication;

/// <summary>Transient secret material. Never serialize or log credentials.</summary>
public abstract class McpCredential
{
    public sealed override string ToString() => "[REDACTED]";
}

public sealed class BearerCredential(string token) : McpCredential
{
    public string Token { get; } = token;
}
