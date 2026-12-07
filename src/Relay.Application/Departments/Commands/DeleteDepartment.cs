using Relay.Application.Persistence;
using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Commands;

public sealed record DeleteDepartmentCommand(Guid DepartmentId);

public sealed class DeleteDepartmentHandler(IDepartmentRepository departments, IUnitOfWork work)
{
    public Task<DepartmentSaveResult> HandleAsync(DeleteDepartmentCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => departments.DeleteAsync(command.DepartmentId, ct), DepartmentSaveResult.Saved, _ => DepartmentSaveResult.Conflict, token);
}
