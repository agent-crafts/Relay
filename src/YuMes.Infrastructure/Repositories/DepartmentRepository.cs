using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Z.EntityFramework.Plus;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class DepartmentRepository(RelayDbContext context) : GenericRepository<Department>(context), IDepartmentRepository
{
    public async Task<IReadOnlyList<DepartmentSummary>> ListAsync(CancellationToken token) =>
        await context.Departments.AsNoTracking().OrderBy(d => d.Name).ThenBy(d => d.Id)
            .Select(d => new DepartmentSummary(d.Id, d.Name, d.Description)).ToListAsync(token);

    public Task<DepartmentSaveResult> CreateAsync(Department department, CancellationToken token)
    {
        Add(department);
        return Task.FromResult(DepartmentSaveResult.Saved);
    }

    public async Task<DepartmentSaveResult> UpdateAsync(Guid id, string name, string? description, CancellationToken token)
    {
        var department = await SingleOrDefaultAsync(d => d.Id == id, token);
        if (department is null) return DepartmentSaveResult.NotFound;
        department.Update(name, description);
        return DepartmentSaveResult.Saved;
    }

    public async Task<DepartmentSaveResult> DeleteAsync(Guid id, CancellationToken token)
    {
        var departments = context.Departments.Where(d => d.Id == id).Future();
        var members = context.TeamMembers.Where(m => m.DepartmentId == id).DeferredAny().FutureValue();
        var department = (await departments.ToListAsync(token)).SingleOrDefault();
        if (department is null) return DepartmentSaveResult.NotFound;
        if (members.Value) return DepartmentSaveResult.HasMembers;
        department.SoftDelete();
        return DepartmentSaveResult.Saved;
    }
}
