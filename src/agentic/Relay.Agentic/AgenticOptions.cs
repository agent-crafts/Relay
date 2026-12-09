namespace Relay.Agentic;

public sealed class AgenticOptions
{
    internal string? ApiKey { get; private set; }
    internal string? DefaultModel { get; private set; }
    internal bool OpenAIConfigured { get; private set; }

    internal HashSet<string> TrustedMcpEndpoints { get; } = new(StringComparer.Ordinal);

    public void AllowTrustedMcpEndpoint(Uri endpoint)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        if (!endpoint.IsAbsoluteUri || endpoint.Scheme != Uri.UriSchemeHttps ||
            endpoint.IsLoopback || !string.IsNullOrEmpty(endpoint.UserInfo) ||
            !string.IsNullOrEmpty(endpoint.Fragment))
            throw new ArgumentException("A trusted HTTPS endpoint is required.", nameof(endpoint));
        TrustedMcpEndpoints.Add(endpoint.AbsoluteUri);
    }

    public void UseOpenAI(string? apiKey, string? defaultModel = null)
    {
        ApiKey = apiKey;
        DefaultModel = defaultModel;
        OpenAIConfigured = true;
    }
}
