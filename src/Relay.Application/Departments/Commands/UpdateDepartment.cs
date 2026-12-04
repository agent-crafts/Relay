using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Commands;

public sealed record UpdateDepartmentCommand(Guid DepartmentId, string Name);

public sealed class UpdateDepartmentHandler(ITeamDirectoryRepository directory)
{
    public Task<DepartmentSaveResult> HandleAsync(UpdateDepartmentCommand command, CancellationToken token = default) =>
        directory.SaveDepartmentAsync(Department.Create(command.Name), command.DepartmentId, token);
}
