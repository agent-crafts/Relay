using Mediator;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed record RemoveMcpServerToolCommand(Guid ServerId, Guid ToolId, string ConfirmationName) : ICommand<bool>;
