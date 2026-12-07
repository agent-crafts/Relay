using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Domain.Repositories;

public interface IAgentRepository
{
    Task<IReadOnlyList<AgentSummary>> ListAsync(CancellationToken token);
    Task<Agent?> GetAsync(Guid id, CancellationToken token);
    void Add(Agent agent);
    Task<bool> TryArchiveActiveVersionAsync(AgentVersion? previous, CancellationToken token);
}

public sealed record AgentSummary(Guid Id, string Name, AgentRole Role, AgentStatus Status, int? ActiveVersionNumber, string? ActiveModel);

public enum AgentSaveResult { Saved, NotFound, DuplicateName, Conflict, InvalidTransition, ConfirmationMismatch }