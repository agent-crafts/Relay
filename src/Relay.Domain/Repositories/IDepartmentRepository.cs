using Relay.Domain.Entities;

namespace Relay.Domain.Repositories;

public interface IDepartmentRepository : IGenericRepository<Department>
{
    Task<IReadOnlyList<DepartmentSummary>> ListAsync(CancellationToken token);
    Task<DepartmentSaveResult> CreateAsync(Department department, CancellationToken token);
    Task<DepartmentSaveResult> UpdateAsync(Guid id, string name, string? description, CancellationToken token);
    Task<DepartmentSaveResult> DeleteAsync(Guid id, CancellationToken token);
}

public enum DepartmentSaveResult { Saved, NotFound, HasMembers, Conflict, ConfirmationMismatch }
