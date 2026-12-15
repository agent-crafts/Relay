namespace Relay.Agentic.Abstractions.Mcp.Authentication;

/// <summary>Represents an API key sent in a configured HTTP header.</summary>
/// <param name="headerName">The HTTP header name.</param>
/// <param name="key">The secret API key.</param>
public sealed class ApiKeyCredential(string headerName, string key) : McpCredential
{
    /// <summary>Gets the HTTP header name.</summary>
    public string HeaderName { get; } = headerName;

    /// <summary>Gets the secret API key.</summary>
    public string Key { get; } = key;
}
