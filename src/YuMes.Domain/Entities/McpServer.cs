using YuMes.Domain.Catalogs;
using YuMes.Domain.Enums;

namespace YuMes.Domain.Entities;

public sealed class McpServer : Base
{
    public const int NameLimit = 100;
    public const int EndpointLimit = 2048;

    private McpServer(string name, string endpoint)
    {
        Name = Agent.ValidateText(name, NameLimit, nameof(name));
        if (string.IsNullOrWhiteSpace(endpoint) || endpoint.Length > EndpointLimit ||
            !Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(uri.Host) ||
            !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Fragment))
            throw new ArgumentException("An absolute HTTPS endpoint without credentials or fragment is required.", nameof(endpoint));
        Endpoint = endpoint;
    }

    public string Name { get; private set; }
    public string Endpoint { get; private set; }
    public bool IsEnabled { get; private set; }
    public string Icon { get; private set; } = McpServerIcons.Default;

    public McpAuthenticationType AuthenticationType { get; private set; }
    public string? ProtectedCredential { get; private set; }
    public DateTimeOffset? ExpiresAtUtc { get; private set; }

    public void ConfigureBearerAuthentication(string protectedToken, DateTimeOffset? expiresAtUtc)
    => ConfigureAuthentication(McpAuthenticationType.BearerToken, protectedToken, expiresAtUtc);

    public void ConfigureAuthentication(McpAuthenticationType authenticationType, string protectedCredential, DateTimeOffset? expiresAtUtc)
    {
        if (authenticationType is not (McpAuthenticationType.BearerToken or McpAuthenticationType.Basic or McpAuthenticationType.ApiKey))
            throw new ArgumentOutOfRangeException(nameof(authenticationType));
        ArgumentException.ThrowIfNullOrWhiteSpace(protectedCredential);
        if (expiresAtUtc <= DateTimeOffset.UtcNow)
            throw new ArgumentException("Credential has expired.", nameof(expiresAtUtc));
        AuthenticationType = authenticationType;
        ProtectedCredential = protectedCredential;
        ExpiresAtUtc = expiresAtUtc?.ToUniversalTime();
        MarkUpdated();
    }

    public void RemoveCredential()
    {
        ProtectedCredential = null;
        ExpiresAtUtc = null;
        MarkUpdated();
    }

    public void ConfigureAnonymousAuthentication()
    {
        AuthenticationType = McpAuthenticationType.None;
        RemoveCredential();
    }

    public static McpServer Create(string name, string endpoint,
        McpAuthenticationType authenticationType = McpAuthenticationType.None,
        string icon = McpServerIcons.Default)
    {
        if (!Enum.IsDefined(authenticationType))
            throw new ArgumentOutOfRangeException(nameof(authenticationType));
        if (!McpServerIcons.IsValid(icon))
            throw new ArgumentException("Unknown MCP server icon.", nameof(icon));

        return new McpServer(name, endpoint) { AuthenticationType = authenticationType, Icon = icon };
    }

    public void Enable() => SetEnabled(true);
    public void Disable() => SetEnabled(false);

    private void SetEnabled(bool isEnabled)
    {
        if (IsEnabled == isEnabled) return;
        IsEnabled = isEnabled;
        MarkUpdated();
    }
}
