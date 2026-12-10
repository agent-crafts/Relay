using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class GetMcpServerHandler(IMcpServerRepository servers)
{
    public Task<McpServer?> HandleAsync(Guid id, CancellationToken token) => servers.GetByIdAsync(id, token);
}
