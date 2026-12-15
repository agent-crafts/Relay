using YuMes.Domain.Repositories;

namespace YuMes.Application.Departments.Queries;

public sealed class ListDepartmentsHandler(IDepartmentRepository departments)
{
    public Task<IReadOnlyList<DepartmentSummary>> HandleAsync(CancellationToken token = default) =>
        departments.ListAsync(token);
}
