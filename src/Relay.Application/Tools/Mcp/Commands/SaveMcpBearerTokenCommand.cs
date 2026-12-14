using Mediator;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed record SaveMcpBearerTokenCommand(Guid ServerId, string? BearerToken, DateTimeOffset? ExpiresAtUtc) : ICommand<McpAuthenticationResult>
{
    public override string ToString() => nameof(SaveMcpBearerTokenCommand);
}
