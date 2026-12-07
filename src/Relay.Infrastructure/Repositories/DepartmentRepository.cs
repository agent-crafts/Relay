using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Z.EntityFramework.Plus;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class DepartmentRepository(RelayDbContext context) : IDepartmentRepository
{
    public async Task<IReadOnlyList<DepartmentSummary>> ListAsync(CancellationToken token) =>
        await context.Departments.AsNoTracking().OrderBy(d => d.Name).ThenBy(d => d.Id)
            .Select(d => new DepartmentSummary(d.Id, d.Name)).ToListAsync(token);

    public Task<DepartmentSaveResult> CreateAsync(Department department, CancellationToken token) =>
        SaveDepartmentAsync(department, token);

    public Task<DepartmentSaveResult> UpdateAsync(Guid id, string name, CancellationToken token) =>
        StageAsync(async () =>
        {
            var department = await context.Departments.SingleOrDefaultAsync(d => d.Id == id, token);
            if (department is null) return DepartmentSaveResult.NotFound;
            department.Rename(name);
            return DepartmentSaveResult.Saved;
        }, token);

    private Task<DepartmentSaveResult> SaveDepartmentAsync(Department department, CancellationToken token) =>
        StageAsync(() =>
        {
            context.Departments.Add(department);
            return Task.FromResult(DepartmentSaveResult.Saved);
        }, token);

    public Task<DepartmentSaveResult> DeleteAsync(Guid id, CancellationToken token) =>
        StageAsync(async () =>
        {
            var departments = context.Departments.Where(d => d.Id == id).Future();
            var members = context.TeamMembers.Where(m => m.DepartmentId == id).DeferredAny().FutureValue();
            var department = (await departments.ToListAsync(token)).SingleOrDefault();
            if (department is null) return DepartmentSaveResult.NotFound;
            if (members.Value) return DepartmentSaveResult.HasMembers;
            department.SoftDelete();
            return DepartmentSaveResult.Saved;
        }, token);

    private static Task<DepartmentSaveResult> StageAsync(Func<Task<DepartmentSaveResult>> action, CancellationToken token) => action();
}
