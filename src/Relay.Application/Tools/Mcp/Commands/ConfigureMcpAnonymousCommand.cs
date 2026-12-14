using Mediator;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed record ConfigureMcpAnonymousCommand(Guid ServerId) : ICommand<McpAuthenticationResult>;
