using Mediator;
using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Mcp.Queries;

public sealed record GetMcpServerQuery(Guid ServerId) : IQuery<McpServer?>;

public sealed class GetMcpServerHandler(IMcpServerRepository servers) : IQueryHandler<GetMcpServerQuery, McpServer?>
{
    public async ValueTask<McpServer?> Handle(GetMcpServerQuery query, CancellationToken token) =>
        await servers.GetByIdAsync(query.ServerId, token);
}
