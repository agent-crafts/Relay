using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class DiscoverMcpToolsHandler(IMcpToolDiscovery discovery)
{
    public Task<IReadOnlyList<McpToolDescriptor>> HandleAsync(string endpoint, CancellationToken token) =>
        discovery.DiscoverAsync(new Uri(endpoint, UriKind.Absolute), token);
}
