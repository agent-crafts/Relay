using Mediator;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed record ImportMcpServerCommand(
    string Name,
    string Endpoint,
    string[] Selected,
    McpAuthenticationType AuthenticationType,
    string? BearerToken,
    DateTimeOffset? ExpiresAtUtc) : ICommand<bool>
{
    public override string ToString() => nameof(ImportMcpServerCommand);
}
