using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Domain.Repositories;

public interface IAgentRepository : IGenericRepository<Agent>
{
    Task<IReadOnlyList<AgentSummary>> ListAsync(CancellationToken token);
    Task<IReadOnlyList<AgentSummary>> SearchAsync(string query, CancellationToken token) => throw new NotSupportedException();
    Task<bool> ExistAllAsync(IReadOnlyCollection<Guid> ids, CancellationToken token = default);
    Task<bool> ArchiveActiveVersionAsync(AgentVersion? previous, CancellationToken token);
}

public sealed record AgentSummary(Guid Id, string Name, AgentRole Role, AgentStatus Status, int? ActiveVersionNumber, string? ActiveModel, string? Description = null);

public enum AgentSaveResult { Saved, NotFound, DuplicateName, Conflict, InvalidTransition, ConfirmationMismatch }