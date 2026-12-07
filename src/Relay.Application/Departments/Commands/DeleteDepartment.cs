using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Commands;

public sealed record DeleteDepartmentCommand(Guid DepartmentId, string? ConfirmationName = null);

public sealed class DeleteDepartmentHandler(IDepartmentRepository departments, IUnitOfWork work)
{
    public Task<DepartmentSaveResult> HandleAsync(DeleteDepartmentCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(async ct =>
        {
            var entity = await departments.GetByIdAsync(command.DepartmentId, ct);
            if (entity is null || !entity.IsActive) return DepartmentSaveResult.NotFound;
            if (!string.Equals(entity.Name, command.ConfirmationName, StringComparison.Ordinal)) return DepartmentSaveResult.ConfirmationMismatch;
            return await departments.DeleteAsync(command.DepartmentId, ct);
        }, DepartmentSaveResult.Saved, _ => DepartmentSaveResult.Conflict, token);
}
