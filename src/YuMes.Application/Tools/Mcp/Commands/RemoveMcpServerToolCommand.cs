using Mediator;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Mcp.Commands;

public sealed record RemoveMcpServerToolCommand(Guid ServerId, Guid ToolId, string ConfirmationName) : ICommand<bool>;

public sealed class RemoveMcpServerToolHandler(
    IMcpToolRepository remoteTools,
    IToolRepository tools,
    IUnitOfWork unitOfWork) : ICommandHandler<RemoveMcpServerToolCommand, bool>
{
    public async ValueTask<bool> Handle(RemoveMcpServerToolCommand command, CancellationToken token) =>
        await unitOfWork.ExecuteAsync(async ct =>
        {
            var remote = await remoteTools.GetByToolIdAsync(command.ToolId, ct);
            if (remote is null || remote.McpServerId != command.ServerId)
                return false;

            var tool = await tools.GetByIdAsync(command.ToolId, ct);
            if (tool is null || !string.Equals(tool.DisplayName, command.ConfirmationName, StringComparison.Ordinal))
                return false;

            tool.SoftDelete();

            return true;
        }, true, _ => false, token);
}
