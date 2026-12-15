using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Mcp.Queries;

public sealed class ListMcpServersHandler(IMcpServerRepository servers)
{
    public Task<IReadOnlyList<McpServer>> HandleAsync(CancellationToken token) =>
        servers.ListByStatusAsync(enabled: null, token);
}
