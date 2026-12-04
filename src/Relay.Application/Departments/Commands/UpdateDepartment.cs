using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Commands;

public sealed record UpdateDepartmentCommand(Guid DepartmentId, string Name);

public sealed class UpdateDepartmentHandler(IDepartmentRepository departments)
{
    public Task<DepartmentSaveResult> HandleAsync(UpdateDepartmentCommand command, CancellationToken token = default) =>
        departments.UpdateAsync(command.DepartmentId, command.Name, token);
}
