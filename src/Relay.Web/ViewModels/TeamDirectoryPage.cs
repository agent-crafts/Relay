using Relay.Domain.Repositories;

namespace Relay.Web.ViewModels;

public sealed record TeamDirectoryPage(TeamDirectoryResult Directory, IReadOnlyList<AgentSummary> Agents, bool CanManage);
public sealed record TeamMemberEditPage(Guid? Id, TeamMemberForm Form, TeamDirectoryResult Directory, IReadOnlyList<AgentSummary> Agents);
