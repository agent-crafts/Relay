using Relay.Domain.Extensions;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Commands;

public sealed record CreateDepartmentCommand(string Name, string? Description = null);

public sealed class CreateDepartmentHandler(IDepartmentRepository departments, IUnitOfWork work)
{
    public Task<DepartmentSaveResult> HandleAsync(CreateDepartmentCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => departments.CreateAsync(Department.Create(command.Name, command.Description), ct), DepartmentSaveResult.Saved, _ => DepartmentSaveResult.Conflict, token);
}
