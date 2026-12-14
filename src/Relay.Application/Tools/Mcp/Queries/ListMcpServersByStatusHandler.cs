using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class ListMcpServersByStatusHandler(IMcpServerRepository servers)
{
    public Task<IReadOnlyList<McpServer>> HandleAsync(bool? enabled, CancellationToken token) =>
        servers.ListByStatusAsync(enabled, token);
}
