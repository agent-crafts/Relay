using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Domain.Repositories;

public interface IAgentRepository : IGenericRepository<Agent>
{
    Task<IReadOnlyList<AgentSummary>> ListAsync(CancellationToken token);
    Task<Agent?> GetAsync(Guid id, CancellationToken token);
    Task<bool> ArchiveActiveVersionAsync(AgentVersion? previous, CancellationToken token);
}

public sealed record AgentSummary(Guid Id, string Name, AgentRole Role, AgentStatus Status, int? ActiveVersionNumber, string? ActiveModel);

public enum AgentSaveResult { Saved, NotFound, DuplicateName, Conflict, InvalidTransition, ConfirmationMismatch }