namespace Relay.Agentic.Abstractions.Tools.Mcp;

/// <summary>
/// Trusted connection configuration supplied by the host, never by model arguments.
/// A credential reference identifies a secret; it must not contain the secret itself.
/// </summary>
public sealed record McpConnectionDefinition
{
    public McpConnectionDefinition(Uri endpoint, string? credentialReference = null)
    {
        ArgumentNullException.ThrowIfNull(endpoint);

        if (!endpoint.IsAbsoluteUri || endpoint.Scheme != Uri.UriSchemeHttps ||
            endpoint.Port != 443 || string.IsNullOrEmpty(endpoint.Host) ||
            !string.IsNullOrEmpty(endpoint.UserInfo) ||
            !string.IsNullOrEmpty(endpoint.Fragment) || endpoint.IsLoopback)
            throw new ArgumentException("A public HTTPS MCP endpoint on port 443 is required.", nameof(endpoint));

        if (credentialReference is not null)
            ArgumentException.ThrowIfNullOrWhiteSpace(credentialReference);

        Endpoint = endpoint;
        CredentialReference = credentialReference;
    }

    public Uri Endpoint { get; }

    public string? CredentialReference { get; }

    public bool RequiresAuthentication => CredentialReference is not null;

    /// <summary>Canonical identity for run-local client and discovery caches.</summary>
    public (string Endpoint, string? CredentialReference) CacheKey => (Endpoint.AbsoluteUri, CredentialReference);
}
