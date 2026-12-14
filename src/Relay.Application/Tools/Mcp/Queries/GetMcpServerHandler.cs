using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class GetMcpServerHandler(IMcpServerRepository servers)
{
    public Task<McpServer?> HandleAsync(Guid id, CancellationToken token) =>
        servers.GetByIdAsync(id, token);
}
