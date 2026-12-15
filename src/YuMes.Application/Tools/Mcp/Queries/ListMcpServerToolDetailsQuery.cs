using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Mcp.Queries;

public sealed class ListMcpServerToolDetailsHandler(IToolRepository tools)
{
    public Task<IReadOnlyList<Tool>> HandleAsync(Guid id, CancellationToken token) =>
        tools.ListFilteredAsync(ToolType.Mcp, id, token);
}
