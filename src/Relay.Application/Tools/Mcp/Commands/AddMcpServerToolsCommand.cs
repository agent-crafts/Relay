using Mediator;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed record AddMcpServerToolsCommand(Guid ServerId, string[] Selected) : ICommand<bool>;
