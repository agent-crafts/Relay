namespace YuMes.Agentic.Abstractions.Mcp;

/// <summary>Defines trusted connection options for a remote MCP server.</summary>
/// <remarks>Supplied by the host, never by model arguments. Credential references must not contain secrets.</remarks>
public sealed record McpConnectionOptions
{
    public McpConnectionOptions(Uri endpoint, string? credentialReference = null)
    {
        ValidateEndpoint(endpoint);

        if (credentialReference is not null)
            ArgumentException.ThrowIfNullOrWhiteSpace(credentialReference);

        Endpoint = endpoint;
        CredentialReference = credentialReference;
    }

    /// <summary>Gets the remote MCP server endpoint.</summary>
    public Uri Endpoint { get; }

    /// <summary>Gets the trusted reference to authentication credentials.</summary>
    public string? CredentialReference { get; }

    /// <summary>Indicates whether authentication is required.</summary>
    public bool RequiresAuthentication => CredentialReference is not null;

    private static void ValidateEndpoint(Uri endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);

        if (!endpoint.IsAbsoluteUri
            || endpoint.Scheme != Uri.UriSchemeHttps
            || endpoint.Port != 443
            || string.IsNullOrEmpty(endpoint.Host)
            || !string.IsNullOrEmpty(endpoint.UserInfo)
            || !string.IsNullOrEmpty(endpoint.Fragment)
            || endpoint.IsLoopback)
        {
            throw new ArgumentException(
                "An absolute HTTPS MCP endpoint on port 443 is required.",
                nameof(endpoint));
        }
    }
}
