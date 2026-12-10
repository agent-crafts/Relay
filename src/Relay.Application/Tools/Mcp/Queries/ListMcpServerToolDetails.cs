using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class ListMcpServerToolDetailsHandler(IToolRepository tools)
{
    public Task<IReadOnlyList<Tool>> HandleAsync(Guid id, CancellationToken token) =>
        tools.ListFilteredAsync(ToolType.Mcp, id, token);
}
