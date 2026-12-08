using System.Linq.Expressions;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.IntegrationTests.Web;

internal sealed class TestTeamDirectory : ITeamDirectoryRepository
{
    public Task<TeamDirectoryResult> ListAsync(CancellationToken token) => Task.FromResult(new TeamDirectoryResult([], []));
    public Task<string?> GetAdditionalInstructionsAsync(Guid id, CancellationToken token) => Task.FromResult<string?>(null);
    public Task<TeamMember?> GetByIdAsync(Guid id, CancellationToken token = default) => Task.FromResult<TeamMember?>(null);
    public Task<TeamMember?> SingleOrDefaultAsync(Expression<Func<TeamMember, bool>> predicate, CancellationToken token = default) => throw new NotSupportedException();
    public Task<IReadOnlyList<TeamMember>> ListAsync(int skip = 0, int take = 50, CancellationToken token = default) => Task.FromResult<IReadOnlyList<TeamMember>>([]);
    public void Add(TeamMember entity) => throw new NotSupportedException();
    public void Update(TeamMember entity) => throw new NotSupportedException();
    public void Remove(TeamMember entity) => throw new NotSupportedException();
    public Task<TeamMemberSaveResult> CreateAsync(TeamMember member, Guid? reportsToId, CancellationToken token) => throw new NotSupportedException();
    public Task<TeamMemberSaveResult> UpdateAsync(Guid id, TeamMember member, Guid? reportsToId, CancellationToken token) => throw new NotSupportedException();
    public Task<TeamMemberSaveResult> DeleteAsync(Guid id, CancellationToken token) => throw new NotSupportedException();
}
