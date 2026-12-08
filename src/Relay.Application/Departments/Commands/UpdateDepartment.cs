using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Commands;

public sealed record UpdateDepartmentCommand(Guid DepartmentId, string Name, string? Description = null);

public sealed class UpdateDepartmentHandler(IDepartmentRepository departments, IUnitOfWork work)
{
    public Task<DepartmentSaveResult> HandleAsync(UpdateDepartmentCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => departments.UpdateAsync(command.DepartmentId, command.Name, command.Description, ct), DepartmentSaveResult.Saved, _ => DepartmentSaveResult.Conflict, token);
}
