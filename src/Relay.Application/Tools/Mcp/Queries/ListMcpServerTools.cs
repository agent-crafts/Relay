using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class ListMcpServerToolsHandler(IMcpToolRepository remoteTools)
{
    public Task<IReadOnlyList<(McpTool RemoteTool, Tool Detail)>> HandleAsync(Guid id, CancellationToken token) =>
        remoteTools.ListCatalogByServerIdAsync(id, token);
}
