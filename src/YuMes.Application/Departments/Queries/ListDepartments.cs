using Relay.Domain.Repositories;

namespace Relay.Application.Departments.Queries;

public sealed class ListDepartmentsHandler(IDepartmentRepository departments)
{
    public Task<IReadOnlyList<DepartmentSummary>> HandleAsync(CancellationToken token = default) =>
        departments.ListAsync(token);
}
