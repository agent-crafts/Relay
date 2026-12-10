using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class ListMcpServerToolsHandler(IMcpToolRepository remoteTools, IToolRepository tools)
{
    public async Task<IReadOnlyList<McpTool>> HandleAsync(Guid id, CancellationToken token)
    {
        var active = (await tools.ListFilteredAsync(ToolType.Mcp, id, token)).Select(t => t.Id).ToHashSet();
        return (await remoteTools.ListByServerIdAsync(id, token)).Where(t => active.Contains(t.ToolId)).ToArray();
    }
}
