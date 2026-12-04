using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Commands;

public sealed record CreateDepartmentCommand(string Name);

public sealed class CreateDepartmentHandler(IDepartmentRepository departments)
{
    public Task<DepartmentSaveResult> HandleAsync(CreateDepartmentCommand command, CancellationToken token = default) =>
        departments.CreateAsync(Department.Create(command.Name), token);
}
