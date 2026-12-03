using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Commands;

public sealed record DeleteDepartmentCommand(Guid DepartmentId);

public sealed class DeleteDepartmentHandler(ITeamDirectoryRepository directory)
{
    public Task<DepartmentSaveResult> HandleAsync(DeleteDepartmentCommand command, CancellationToken token = default) =>
        directory.DeleteDepartmentAsync(command.DepartmentId, token);
}
