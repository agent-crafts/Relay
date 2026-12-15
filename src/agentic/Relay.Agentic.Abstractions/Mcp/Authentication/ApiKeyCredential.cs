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

/// <summary>
/// Defines allowed header names for API key authentication.
/// </summary>
public static class ApiKeyHeaderPolicy
{
    /// <summary>Determines whether a header name satisfies the API key header policy.</summary>
    public static bool IsAllowed(string? name)
    {
        if (string.IsNullOrEmpty(name) || name.Length > 128)
            return false;

        return HasValidCharacters(name)
            && HasAllowedFormat(name)
            && !HasRestrictedPrefix(name);
    }

    private static bool HasValidCharacters(string name) =>
        name.All(c => char.IsAsciiLetterOrDigit(c) || c == '-');

    private static bool HasAllowedFormat(string name) =>
        name.Equals("Api-Key", StringComparison.OrdinalIgnoreCase)
        || (name.StartsWith("X-", StringComparison.OrdinalIgnoreCase)
            && (name.EndsWith("-Key", StringComparison.OrdinalIgnoreCase)
                || name.EndsWith("-Token", StringComparison.OrdinalIgnoreCase)));

    private static bool HasRestrictedPrefix(string name) =>
        name.StartsWith("X-Forwarded-", StringComparison.OrdinalIgnoreCase)
        || name.StartsWith("X-Original-", StringComparison.OrdinalIgnoreCase)
        || name.StartsWith("X-Rewrite-", StringComparison.OrdinalIgnoreCase);
}
