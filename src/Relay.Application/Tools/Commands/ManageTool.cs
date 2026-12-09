using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Commands;

public enum ToolManagementAction { Enable, Disable, Delete }
public enum ToolManagementResult { Saved, NotFound, Invalid, ConfirmationMismatch, Conflict }

public sealed class ManageToolHandler(IToolRepository repository, IUnitOfWork work)
{
    public Task<ToolManagementResult> RenameAsync(Guid id, string? displayName, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(displayName) || displayName.Trim().Length > Relay.Domain.Entities.Tool.DisplayNameLimit)
            return Task.FromResult(ToolManagementResult.Invalid);
        return work.ExecuteAsync(async ct =>
        {
            var tool = await repository.GetByIdAsync(id, ct);
            if (tool is null || tool.DeletedAtUtc is not null) return ToolManagementResult.NotFound;
            tool.Rename(displayName.Trim());
            return ToolManagementResult.Saved;
        }, ToolManagementResult.Saved, _ => ToolManagementResult.Conflict, token);
    }

    public Task<ToolManagementResult> HandleAsync(Guid id, ToolManagementAction action, string? confirmationName, CancellationToken token = default)
    {
        if (!Enum.IsDefined(action)) return Task.FromResult(ToolManagementResult.Invalid);
        return work.ExecuteAsync(async ct =>
        {
            var tool = await repository.GetByIdAsync(id, ct);
            if (tool is null) return ToolManagementResult.NotFound;
            if (!string.Equals(tool.DisplayName, confirmationName, StringComparison.Ordinal))
                return ToolManagementResult.ConfirmationMismatch;
            switch (action)
            {
                case ToolManagementAction.Enable: tool.Enable(); break;
                case ToolManagementAction.Disable: tool.Disable(); break;
                case ToolManagementAction.Delete: tool.SoftDelete(); break;
            }
            return ToolManagementResult.Saved;
        }, ToolManagementResult.Saved, _ => ToolManagementResult.Conflict, token);
    }
}
