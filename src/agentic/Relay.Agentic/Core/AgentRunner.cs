using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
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
    AgentRuntimeOptions options,
    ILogger<AgentRunner>? logger = null) : IAgentRunner
{
    private readonly IChatClientFactory _chatClientFactory =
        chatClientFactory ?? throw new ArgumentNullException(nameof(chatClientFactory));

    private readonly ILogger<AgentRunner> _logger = options.EnableLogging
        ? logger ?? NullLogger<AgentRunner>.Instance
        : NullLogger<AgentRunner>.Instance;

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

        // Share a cooperative deadline across tool resolution and agent execution.
        using var deadline = CreateDeadline(cancellationToken);
        string? abortReason = null;

        // Middleware can abort the entire run; preserve the first reason across concurrent calls.
        void AbortRun(string reason)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(reason);
            Interlocked.CompareExchange(ref abortReason, reason, null);
            deadline.Cancel();
        }

        var stage = "ToolResolution";
        var started = Stopwatch.GetTimestamp();
        var runId = Guid.NewGuid();
        _logger.LogInformation("Agent {AgentName} run {RunId} started", request.Agent.Name, runId);

        try
        {
            TResponse response;
            {
                // Isolate scoped dependencies, including stateful middleware, for each run.
                await using var runScope = scopeFactory.CreateAsyncScope();
                // Credentials are optional until an authenticated MCP connection is required.
                var credentialProvider = runScope.ServiceProvider.GetService<IMcpCredentialProvider>();
                // Reuse MCP clients by connection identity and dispose them before scoped services.
                await using var mcpScope = new McpClientScope(mcpClientFactory, credentialProvider);
                // Validate and resolve Relay tool definitions into Microsoft AI tools without invoking them.
                var tools = await ToolResolver.ResolveAsync(request.Tools, mcpScope, deadline.Token);
                _logger.LogDebug("Agent run {RunId} resolved {ToolCount} tools", runId, tools.Count);

                stage = "ModelSetup";
                var agent = BuildAgent(
                    request,
                    tools,
                    runScope.ServiceProvider,
                    AbortRun,
                    deadline.Token);
                var messages = BuildMessages(request);
                _logger.LogDebug("Agent run {RunId} configured agent and middleware", runId);

                stage = "AgentExecution";
                response = await execute(agent, messages, deadline.Token);
                deadline.Token.ThrowIfCancellationRequested();

                // Leaving this block disposes MCP clients and then the DI scope.
                stage = "ToolCleanup";
            }
            _logger.LogInformation("Agent run {RunId} completed in {ElapsedMilliseconds} ms", runId, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            return response;
        }
        // Distinguish an internal deadline or middleware abort from caller cancellation.
        catch (Exception exception) when (deadline.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            var reason = Volatile.Read(ref abortReason);
            _logger.LogWarning(
                "Agent run {RunId} {Outcome} at {ExecutionStage} after {ElapsedMilliseconds} ms",
                runId, reason is null ? "timed out" : "aborted", stage,
                Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw CreateTimeoutException(exception, stage, reason);
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug(
                "Agent run {RunId} cancelled at {ExecutionStage} after {ElapsedMilliseconds} ms",
                runId, stage, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            throw;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            _logger.LogError(
                "Agent run {RunId} failed at {ExecutionStage} with {ExceptionType} after {ElapsedMilliseconds} ms",
                runId, stage, exception.GetType().Name, Stopwatch.GetElapsedTime(started).TotalMilliseconds);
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

        // Adapt framework-independent middleware to the MAF function invocation pipeline.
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

        // Preserve chronological user/assistant turns before appending the current input.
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
