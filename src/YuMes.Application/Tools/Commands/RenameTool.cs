using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Commands;

public sealed class RenameToolHandler(IToolRepository repository, IUnitOfWork work)
{
    public Task<ToolManagementResult> HandleAsync(Guid id, string? displayName, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(displayName) || displayName.Trim().Length > YuMes.Domain.Entities.Tool.DisplayNameLimit)
            return Task.FromResult(ToolManagementResult.Invalid);
        return work.ExecuteAsync(async ct =>
        {
            var tool = await repository.GetByIdAsync(id, ct);
            if (tool is null || tool.DeletedAtUtc is not null) return ToolManagementResult.NotFound;
            tool.Rename(displayName.Trim());
            return ToolManagementResult.Saved;
        }, ToolManagementResult.Saved, _ => ToolManagementResult.Conflict, token);
    }
}
