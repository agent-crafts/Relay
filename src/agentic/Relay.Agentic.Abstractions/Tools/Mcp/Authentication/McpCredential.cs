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

public sealed class BasicCredential(string username, string password) : McpCredential
{
    public string Username { get; } = username;
    public string Password { get; } = password;
}

public sealed class ApiKeyCredential(string headerName, string key) : McpCredential
{
    public string HeaderName { get; } = headerName;
    public string Key { get; } = key;
}
