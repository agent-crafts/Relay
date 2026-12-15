using System.Linq.Expressions;
using Relay.Agentic.Abstractions.Core;
using Relay.Agentic.Abstractions.Tools;
using Relay.Application.Agents.Commands;
using Relay.Application.Agents.Enums;
using Relay.Application.Agents.Queries;
using Relay.Application.Tools;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Application.Tests.Agents;

public class RunAgentPlaygroundTests
{
    [Theory]
    [InlineData(AgentRole.Architect, true)]
    [InlineData(AgentRole.Architect, false)]
    [InlineData(AgentRole.Coder, true)]
    [InlineData(AgentRole.Coder, false)]
    [InlineData(AgentRole.Reviewer, false)]
    [InlineData(AgentRole.Qa, false)]
    [InlineData(AgentRole.Researcher, false)]
    [InlineData(AgentRole.Docs, false)]
    [InlineData(AgentRole.DevOps, false)]
    [InlineData(AgentRole.Planner, false)]
    public async Task Only_assigned_agents_receive_the_explicitly_allowed_tool(AgentRole role, bool allowed)
    {
        var agent = Agent.Create("Test agent", role, null);
        agent.Activate(agent.AddDraft("Test instructions", "test-model", 0.2m));
        var runtime = new CapturingRuntime();
        var handler = new RunAgentPlaygroundHandler(new GetAgentHandler(new TestRepository(agent)), runtime,
            new AuthorizedToolProvider(Catalog(allowed ? agent.Id : Guid.NewGuid()),
                [new TestTool("list_engineering_agents"), new TestTool("create_agent_draft")]), new TestContext());

        var result = await handler.HandleAsync(agent.Id, "Plan a feature", [], null, default);

        Assert.Equal(PlaygroundResultStatus.Completed, result.Status);
        var request = Assert.IsType<AgentRunRequest>(runtime.Request);
        if (allowed)
        {
            var tool = Assert.IsType<FunctionToolDefinition>(Assert.Single(request.Tools!));
            Assert.Equal("list_engineering_agents", tool.Name);
            Assert.NotNull(tool.Authorize);
        }
        else
            Assert.Empty(request.Tools!);
    }

    [Fact]
    public async Task Disabled_architect_cannot_run()
    {
        var agent = Agent.Create("Test architect", AgentRole.Architect, null);
        agent.Activate(agent.AddDraft("Test instructions", "test-model", 0.2m));
        agent.Update(agent.Name, agent.Role, null, AgentStatus.Disabled);
        var runtime = new CapturingRuntime();
        var handler = new RunAgentPlaygroundHandler(new GetAgentHandler(new TestRepository(agent)), runtime,
            new AuthorizedToolProvider(Catalog(agent.Id), [new TestTool("list_engineering_agents")]), new TestContext());

        var result = await handler.HandleAsync(agent.Id, "Plan a feature", [], null, default);

        Assert.Equal(PlaygroundResultStatus.Unavailable, result.Status);
        Assert.Null(runtime.Request);
    }

    private static IToolRepository Catalog(Guid agentId)
    {
        var tool = Tool.Create("list_engineering_agents", "List agents", "Description", ToolType.Native);
        tool.Enable();
        tool.GrantPermission(agentId);
        tool.SetUserPermissions([UserRole.Owner]);
        return new ListToolsTests.Repository(tool);
    }

    private sealed class TestContext : IApplicationContext { public Guid? UserId { get; } = Guid.NewGuid(); }

    private sealed class TestTool(string name) : IFunctionToolProvider
    {
        public FunctionToolDefinition GetDefinition() => new FunctionToolDefinition(name, "Test tool", (Func<string>)(() => "test"));
    }

    private sealed class CapturingRuntime : IAgentRunner
    {
        public AgentRunRequest? Request { get; private set; }

        public Task<AgentRunResponse<T>> RunAsync<T>(AgentRunRequest request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Structured output is not used by this test double.");

        public Task<AgentRunResponse> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
        {
            Request = request;
            return Task.FromResult(new AgentRunResponse("Test output"));
        }
    }

    private sealed class TestRepository(Agent agent) : IAgentRepository
    {
        public Task<Agent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult<Agent?>(agent.Id == id ? agent : null);

        public Task<bool> ExistAllAsync(IReadOnlyCollection<Guid> ids, CancellationToken token = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<AgentSummary>> ListAsync(CancellationToken token) => throw new NotSupportedException();
        public Task<bool> ArchiveActiveVersionAsync(AgentVersion? previous, CancellationToken token) => throw new NotSupportedException();
        public Task<Agent?> SingleOrDefaultAsync(Expression<Func<Agent, bool>> predicate, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<Agent>> ListAsync(int skip = 0, int take = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public void Add(Agent entity) => throw new NotSupportedException();
        public void Update(Agent entity) => throw new NotSupportedException();
        public void Remove(Agent entity) => throw new NotSupportedException();
    }
}
