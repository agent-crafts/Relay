using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Commands;

public sealed record DeleteDepartmentCommand(Guid DepartmentId);

public sealed class DeleteDepartmentHandler(IDepartmentRepository departments)
{
    public Task<DepartmentSaveResult> HandleAsync(DeleteDepartmentCommand command, CancellationToken token = default) =>
        departments.DeleteAsync(command.DepartmentId, token);
}
