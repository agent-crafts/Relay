using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Queries;

public sealed class GetToolHandler(IToolRepository repository)
{
    public async Task<ToolSummary?> HandleAsync(Guid id, CancellationToken token = default)
    {
        var tool = await repository.GetByIdAsync(id, token);
        return tool is null ? null : ToolSummary.From(tool, includeSchema: true);
    }
}
