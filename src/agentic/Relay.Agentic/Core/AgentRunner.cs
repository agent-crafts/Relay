using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Core;
using Relay.Agentic.Abstractions.Mcp.Authentication;
using Relay.Agentic.Abstractions.Middleware;
using Relay.Agentic.Models;
using Relay.Agentic.Tools.Execution.Middleware;
using Relay.Agentic.Tools.Mcp;
using Relay.Agentic.Tools.Resolution;

namespace Relay.Agentic.Core;

/// <summary>Executes agent requests through Microsoft Agent Framework.</summary>
internal sealed class AgentRunner(
    IChatClientFactory chatClientFactory,
    McpClientFactory mcpClientFactory,
    IServiceScopeFactory scopeFactory,
    AgenticOptions options) : IAgentRunner
{
    private readonly IChatClientFactory _chatClientFactory =
        chatClientFactory ?? throw new ArgumentNullException(nameof(chatClientFactory));

    public Task<AgentRunResponse> RunAsync(
        AgentRunRequest request,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(request, async (agent, messages, token) =>
        {
            var response = await agent.RunAsync(messages, cancellationToken: token);
            return new AgentRunResponse(response.Text);
        }, cancellationToken);

    public Task<AgentRunResponse<T>> RunAsync<T>(
        AgentRunRequest request,
        CancellationToken cancellationToken = default)
        => ExecuteAsync(request, async (agent, messages, token) =>
        {
            var response = await agent.RunAsync<T>(messages, cancellationToken: token);
            return new AgentRunResponse<T>(response.Result);
        }, cancellationToken);

    private async Task<TResponse> ExecuteAsync<TResponse>(
        AgentRunRequest request,
        Func<AIAgent, IReadOnlyList<ChatMessage>, CancellationToken, Task<TResponse>> execute,
        CancellationToken cancellationToken)
    {
        ValidateRequest(request, cancellationToken);

        using var deadline = CreateDeadline(cancellationToken);
        string? abortReason = null;

        void AbortRun(string reason)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reason);
            Interlocked.CompareExchange(ref abortReason, reason, null);
            deadline.Cancel();
        }

        var stage = "ToolResolution";

        try
        {
            await using var runScope = scopeFactory.CreateAsyncScope();
            var credentialProvider = runScope.ServiceProvider.GetService<IMcpCredentialProvider>();
            await using var mcpScope = new McpClientScope(mcpClientFactory, credentialProvider);
            var tools = await ToolResolver.ResolveAsync(request.Tools, mcpScope, deadline.Token);

            stage = "ModelSetup";
            var agent = BuildAgent(
                request,
                tools,
                runScope.ServiceProvider,
                AbortRun,
                deadline.Token);
            var messages = BuildMessages(request);

            stage = "AgentExecution";
            var response = await execute(agent, messages, deadline.Token);
            deadline.Token.ThrowIfCancellationRequested();

            stage = "ToolCleanup";
            return response;
        }
        catch (Exception exception) when (deadline.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw CreateTimeoutException(exception, stage, Volatile.Read(ref abortReason));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            exception.Data["Relay.ExecutionStage"] = stage;
            throw;
        }
    }

    private static void ValidateRequest(AgentRunRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Agent);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Agent.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Agent.Instructions);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Input);
        cancellationToken.ThrowIfCancellationRequested();
    }

    private CancellationTokenSource CreateDeadline(CancellationToken cancellationToken)
    {
        var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(options.RunTimeout);
        return deadline;
    }

    private AIAgent BuildAgent(
        AgentRunRequest request,
        IReadOnlyList<AITool> tools,
        IServiceProvider services,
        Action<string> abortRun,
        CancellationToken cancellationToken)
    {
        var builder = CreateAgent(request, tools).AsBuilder();

        foreach (var middleware in services.GetServices<IToolMiddleware>())
        {
            var adapter = new ToolMiddlewareAdapter(middleware, abortRun, cancellationToken);
            builder.Use(adapter.InvokeAsync);
        }

        return builder.Build();
    }

    private AIAgent CreateAgent(AgentRunRequest request, IReadOnlyList<AITool> tools)
    {
        var client = _chatClientFactory.Create(request.Agent.Model);

        return client.AsAIAgent(new ChatClientAgentOptions
        {
            Name = request.Agent.Name,
            ChatOptions = new ChatOptions
            {
                Instructions = request.Agent.Instructions,
                Temperature = request.Agent.Temperature,
                Tools = tools.Count == 0 ? null : tools.ToList()
            }
        });
    }

    private static List<ChatMessage> BuildMessages(AgentRunRequest request)
    {
        var messages = new List<ChatMessage>();

        foreach (var turn in request.History ?? [])
        {
            messages.Add(new ChatMessage(ChatRole.User, turn.User));
            messages.Add(new ChatMessage(ChatRole.Assistant, turn.Assistant));
        }

        messages.Add(new ChatMessage(ChatRole.User, request.Input));
        return messages;
    }

    private static TimeoutException CreateTimeoutException(Exception exception, string stage, string? abortReason)
    {
        var failure = new TimeoutException(
            abortReason ?? "Agent execution exceeded the configured deadline.",
            exception);

        failure.Data["Relay.ExecutionStage"] = stage;
        return failure;
    }
}
