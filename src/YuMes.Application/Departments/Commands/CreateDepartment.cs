using YuMes.Domain.Extensions;
using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Departments.Commands;

public sealed record CreateDepartmentCommand(string Name, string? Description = null);

public sealed class CreateDepartmentHandler(IDepartmentRepository departments, IUnitOfWork work)
{
    public Task<DepartmentSaveResult> HandleAsync(CreateDepartmentCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => departments.CreateAsync(Department.Create(command.Name, command.Description), ct), DepartmentSaveResult.Saved, _ => DepartmentSaveResult.Conflict, token);
}
