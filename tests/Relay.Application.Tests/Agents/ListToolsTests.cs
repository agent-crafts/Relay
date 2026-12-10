using System.Linq.Expressions;
using Relay.Application.Tools.Queries;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Tests.Agents;

public class ListToolsTests
{
    [Fact]
    public async Task Lists_persisted_tools_with_status_and_permissions()
    {
        var tool = Tool.Create("list_engineering_agents", "Persisted display name", "Persisted description", ToolType.Native);
        var agentId = Guid.NewGuid();
        tool.GrantPermission(agentId);
        var repository = new Repository(tool);
        var result = Assert.Single(await new ListToolsHandler(repository).HandleAsync());
        Assert.Equal(tool.Id, result.Id);
        Assert.Equal(tool.DisplayName, result.DisplayName);
        Assert.Equal(tool.Description, result.Description);
        Assert.Equal(ToolStatus.Disabled, result.Status);
        Assert.Equal(agentId, Assert.Single(result.AssignedAgentIds));
    }

    [Fact]
    public async Task Profile_uses_repository_lookup()
    {
        var tool = Tool.Create("list_engineering_agents", "List agents", "Description", ToolType.Native);
        var handler = new GetToolHandler(new Repository(tool));
        Assert.Equal(tool.Id, (await handler.HandleAsync(tool.Id))!.Id);
        Assert.Null(await handler.HandleAsync(Guid.NewGuid()));
    }

    internal sealed class Repository(Tool tool) : IToolRepository
    {
        public async Task<IReadOnlyList<AuthorizedTool>> ListAuthorizedAsync(Guid agentId, Guid userId, CancellationToken token = default) =>
            (await ListAllowedNamesAsync(agentId, userId, ToolType.Native, token)).Count == 0
                ? [] : [new(tool.Id, tool.Name, tool.Description, tool.Type)];
        public async Task<bool> IsAuthorizedAsync(AuthorizedTool candidate, Guid agentId, Guid userId, CancellationToken token = default) =>
            (await ListAuthorizedAsync(agentId, userId, token)).Contains(candidate);

        public Task<IReadOnlyList<Tool>> ListFilteredAsync(ToolType type, Guid? serverId, CancellationToken token)
        {
            if (type == ToolType.Mcp)
                throw new NotSupportedException("MCP server filtering requires a repository implementation.");

            return Task.FromResult<IReadOnlyList<Tool>>(tool.Type == type ? [tool] : []);
        }

        public Task<IReadOnlyList<string>> ListAllowedNamesAsync(Guid agentId, Guid userId, ToolType type, CancellationToken token = default) =>
            Task.FromResult<IReadOnlyList<string>>(tool.Type == type && tool.Status == ToolStatus.Active
                && tool.DeletedAtUtc is null && tool.IsAllowed(agentId) && userId != Guid.Empty && tool.UserPermissions.Any(p => p.Role == UserRole.Owner) ? [tool.Name] : []);
        public Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token) => Task.FromResult<IReadOnlyList<Tool>>([tool]);
        public Task<Tool?> GetNativeByNameIncludingDeletedAsync(string name, CancellationToken token = default) => throw new NotSupportedException();
        public Task<Tool?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<Tool?>(id == tool.Id ? tool : null);
        public Task<Tool?> SingleOrDefaultAsync(Expression<Func<Tool, bool>> predicate, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<Tool>> ListAsync(int skip = 0, int take = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public void Add(Tool entity) => throw new NotSupportedException();
        public void Update(Tool entity) => throw new NotSupportedException();
        public void Remove(Tool entity) => throw new NotSupportedException();
    }
}
