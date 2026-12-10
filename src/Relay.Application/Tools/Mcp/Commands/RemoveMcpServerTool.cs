using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
using Relay.Application.Tools.Mcp.Queries;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class RemoveMcpServerToolHandler(IMcpToolRepository remoteTools, IToolRepository tools, IUnitOfWork work)
{
    public Task<bool> HandleAsync(Guid id, Guid toolId, string confirmationName, CancellationToken token) =>
        work.ExecuteAsync(async ct =>
        {
            var remote = await remoteTools.GetByToolIdAsync(toolId, ct);
            if (remote is null || remote.McpServerId != id) return false;
            var tool = await tools.GetByIdAsync(toolId, ct);
            if (tool is null || !string.Equals(tool.DisplayName, confirmationName, StringComparison.Ordinal)) return false;
            tool.SoftDelete();
            return true;
        }, true, _ => false, token);
}
