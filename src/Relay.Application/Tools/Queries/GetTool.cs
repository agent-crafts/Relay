using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Queries;

public sealed class GetToolHandler(IToolRepository repository)
{
    public async Task<ToolSummary?> HandleAsync(string name, CancellationToken token = default)
    {
        var tool = await repository.GetByNameAsync(name, token);
        return tool is null ? null : ToolSummary.From(tool);
    }
}
