using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class RemoveMcpServerToolHandler(
    IMcpToolRepository remoteTools,
    IToolRepository tools,
    IUnitOfWork unitOfWork)
{
    public Task<bool> HandleAsync(Guid id, Guid toolId, string confirmationName, CancellationToken token) =>
        unitOfWork.ExecuteAsync(async ct =>
        {
            var remote = await remoteTools.GetByToolIdAsync(toolId, ct);
            if (remote is null || remote.McpServerId != id)
                return false;

            var tool = await tools.GetByIdAsync(toolId, ct);
            if (tool is null || !string.Equals(tool.DisplayName, confirmationName, StringComparison.Ordinal))
                return false;

            tool.SoftDelete();

            return true;
        }, true, _ => false, token);
}
