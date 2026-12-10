using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.Models;
using Relay.Agentic.Tools;
using Relay.Agentic.Tools.Execution.Middleware;
using Relay.Agentic.Tools.Mcp;

namespace Relay.Agentic.Runtime;

internal sealed class AgentRuntime(IChatClientFactory chatClientFactory, McpClientFactory mcpClientFactory) : IAgentRuntime
{
    private const int MaxToolInvocations = 10;
    private static readonly TimeSpan RunTimeout = TimeSpan.FromMinutes(2);

    private readonly IChatClientFactory _chatClientFactory = chatClientFactory ?? throw new ArgumentNullException(nameof(chatClientFactory));

    public async Task<AgentRunResult> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
    {
        ValidateRequest(request, cancellationToken);

        using var deadline = CreateDeadline(cancellationToken);
        var invocationCount = 0;
        var stage = "ToolResolution";

        try
        {
            await using var scope = new McpClientScope(mcpClientFactory);
            var tools = await ToolResolver.ResolveAsync(request.Tools, scope, deadline.Token);

            stage = "ModelSetup";
            var budgetMiddleware = new ExecutionBudgetMiddleware(
                () => CheckInvocationBudget(deadline, ref invocationCount));
            var agent = CreateAgent(request, tools)
                .AsBuilder()
                .Use(budgetMiddleware.InvokeAsync)
                .Build();
            var messages = BuildMessages(request);

            stage = "AgentExecution";
            var response = await agent.RunAsync(messages, cancellationToken: deadline.Token);
            deadline.Token.ThrowIfCancellationRequested();

            stage = "ToolCleanup";
            return new AgentRunResult(response.Text);
        }
        catch (Exception exception) when (deadline.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            throw CreateTimeoutException(exception, stage, invocationCount);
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

    private static CancellationTokenSource CreateDeadline(CancellationToken cancellationToken)
    {
        var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(RunTimeout);
        return deadline;
    }

    private static void CheckInvocationBudget(CancellationTokenSource deadline, ref int invocationCount)
    {
        deadline.Token.ThrowIfCancellationRequested();
        if (Interlocked.Increment(ref invocationCount) <= MaxToolInvocations) return;

        deadline.Cancel();
        throw new InvalidOperationException($"Agent tool invocation budget exceeded ({MaxToolInvocations} calls).");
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

    private static TimeoutException CreateTimeoutException(Exception exception, string stage, int invocationCount)
    {
        var failure = new TimeoutException(invocationCount > MaxToolInvocations
            ? $"Agent tool invocation budget exceeded ({MaxToolInvocations} calls)."
            : "Agent execution exceeded the two-minute deadline.", exception);

        failure.Data["Relay.ExecutionStage"] = stage;
        return failure;
    }
}
