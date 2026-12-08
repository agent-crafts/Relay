using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Commands;

public enum ToolManagementAction { Enable, Disable, Delete }
public enum ToolManagementResult { Saved, NotFound, Invalid, ConfirmationMismatch, Conflict }

public sealed class ManageToolHandler(IToolRepository repository, IUnitOfWork work)
{
    public Task<ToolManagementResult> HandleAsync(string name, ToolManagementAction action, string? confirmationName, CancellationToken token = default)
    {
        if (!Enum.IsDefined(action)) return Task.FromResult(ToolManagementResult.Invalid);
        return work.ExecuteAsync(async ct =>
        {
            var tool = await repository.GetByNameAsync(name, ct);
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
