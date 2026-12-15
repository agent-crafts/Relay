using System.Collections.ObjectModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using YuMes.Agentic.Abstractions.Middleware;
using YuMes.Agentic.Abstractions.Core;

namespace YuMes.Agentic.Middleware;

/// <summary>Adapts YuMes tool middleware to the Microsoft Agent Framework function invocation pipeline.</summary>
internal sealed class ToolMiddlewareAdapter(
    IToolMiddleware middleware,
    AgentRunRequest request,
    Action<string> abortRun,
    CancellationToken runToken)
{
    public async ValueTask<object?> InvokeAsync(
        AIAgent agent,
        FunctionInvocationContext context,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        using var invocationScope = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken, runToken);

        var invocationToken = invocationScope.Token;
        invocationToken.ThrowIfCancellationRequested();

        var invocation = CreateContext(context);
        var invoked = 0;

        return await middleware.InvokeAsync(invocation, InvokeNextAsync, invocationToken);

        async ValueTask<object?> InvokeNextAsync(CancellationToken token)
        {
            if (Interlocked.Exchange(ref invoked, 1) != 0)
                throw new InvalidOperationException("Middleware may invoke next only once.");

            using var nextScope = CancellationTokenSource.CreateLinkedTokenSource(invocationToken, token);
            nextScope.Token.ThrowIfCancellationRequested();
            return await next(context, nextScope.Token);
        }
    }
    private ToolInvocationContext CreateContext(FunctionInvocationContext context)
    {
        var arguments = new ReadOnlyDictionary<string, object?>(
            context.Arguments.ToDictionary(pair => pair.Key, pair => pair.Value));

        return new ToolInvocationContext(request, context.Function.Name, arguments, abortRun);
    }
}
