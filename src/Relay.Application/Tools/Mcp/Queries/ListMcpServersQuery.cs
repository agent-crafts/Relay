using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class ListMcpServersHandler(IMcpServerRepository servers)
{
    public Task<IReadOnlyList<McpServer>> HandleAsync(CancellationToken token) =>
        servers.ListByStatusAsync(enabled: null, token);
}
