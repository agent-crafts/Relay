namespace Relay.Agentic.Abstractions.Mcp.Authentication;

/// <summary>Represents credentials for HTTP Basic authentication.</summary>
/// <param name="username">The authentication username.</param>
/// <param name="password">The secret password.</param>
public sealed class BasicCredential(string username, string password) : McpCredential
{
    /// <summary>Gets the authentication username.</summary>
    public string Username { get; } = username;

    /// <summary>Gets the secret password.</summary>
    public string Password { get; } = password;
}
