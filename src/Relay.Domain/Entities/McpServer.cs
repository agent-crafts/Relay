using Relay.Domain.Enums;

namespace Relay.Domain.Entities;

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
    public ToolStatus Status { get; private set; } = ToolStatus.Disabled;

    public static McpServer Create(string name, string endpoint) => new(name, endpoint);

    public void Enable() => SetStatus(ToolStatus.Active);
    public void Disable() => SetStatus(ToolStatus.Disabled);

    private void SetStatus(ToolStatus status)
    {
        if (Status == status) return;
        Status = status;
        MarkUpdated();
    }
}
