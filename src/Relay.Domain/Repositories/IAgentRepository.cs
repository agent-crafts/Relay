using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Domain.Repositories;

public interface IAgentRepository
{
    Task<IReadOnlyList<AgentSummary>> ListAsync(CancellationToken token);
    Task<Agent?> GetAsync(Guid id, CancellationToken token);
    Task<AgentSaveResult> AddAsync(Agent agent, CancellationToken token);
    Task<AgentSaveResult> TrySaveChangesAsync(CancellationToken token);
    Task<AgentSaveResult> SaveActivationAsync(AgentVersion? previous, CancellationToken token);
}

public sealed record AgentSummary(Guid Id, string Name, AgentRole Role, AgentStatus Status, int? ActiveVersionNumber, string? ActiveModel, string? Description = null);

public enum AgentSaveResult { Saved, NotFound, DuplicateName, Conflict, InvalidTransition, ConfirmationMismatch }