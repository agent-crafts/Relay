using Mediator;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed record ListMcpServerToolsQuery(Guid ServerId) : IQuery<IReadOnlyList<(McpTool RemoteTool, Tool Detail)>>;

public sealed class ListMcpServerToolsHandler(IMcpToolRepository remoteTools)
    : IQueryHandler<ListMcpServerToolsQuery, IReadOnlyList<(McpTool RemoteTool, Tool Detail)>>
{
    public async ValueTask<IReadOnlyList<(McpTool RemoteTool, Tool Detail)>> Handle(ListMcpServerToolsQuery query, CancellationToken token) =>
        await remoteTools.ListCatalogByServerIdAsync(query.ServerId, token);
}
