using Mediator;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed record SetMcpServerStatusCommand(Guid ServerId, bool Enabled) : ICommand<bool>;
