using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Commands;

public sealed record CreateDepartmentCommand(string Name);

public sealed class CreateDepartmentHandler(ITeamDirectoryRepository directory)
{
    public Task<DepartmentSaveResult> HandleAsync(CreateDepartmentCommand command, CancellationToken token = default) =>
        directory.SaveDepartmentAsync(Department.Create(command.Name), null, token);
}
