using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class ListMcpServersByStatusHandler(IMcpServerRepository servers)
{
    public Task<IReadOnlyList<McpServer>> HandleAsync(bool? enabled, CancellationToken token) =>
        servers.ListByStatusAsync(enabled, token);
}
