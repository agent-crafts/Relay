using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Commands;

public sealed record SaveDepartmentCommand(Guid? DepartmentId, string Name);

public sealed class SaveDepartmentHandler(ITeamDirectoryRepository directory)
{
    public Task<DepartmentSaveResult> HandleAsync(SaveDepartmentCommand command, CancellationToken token = default) =>
        directory.SaveDepartmentAsync(Department.Create(command.Name), command.DepartmentId, token);
}
