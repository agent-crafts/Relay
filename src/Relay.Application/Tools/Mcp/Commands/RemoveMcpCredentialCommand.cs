using Mediator;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed record RemoveMcpCredentialCommand(Guid ServerId) : ICommand<McpAuthenticationResult>;
