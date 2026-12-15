using Relay.Agentic.Abstractions.Middleware;
using System.Collections.ObjectModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Execution.Middleware;

internal sealed class ToolMiddlewareAdapter(IToolMiddleware middleware, Action<string> abortRun, CancellationToken runToken)
{
    public async ValueTask<object?> InvokeAsync(
        AIAgent agent,
        FunctionInvocationContext context,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        using var invocationDeadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, runToken);
        cancellationToken = invocationDeadline.Token;
        cancellationToken.ThrowIfCancellationRequested();
        var invocation = new ToolInvocationContext(
            context.Function.Name,
            new ReadOnlyDictionary<string, object?>(
                context.Arguments.ToDictionary(pair => pair.Key, pair => pair.Value)), abortRun);
        var invoked = 0;

        return await middleware.InvokeAsync(invocation, InvokeNextAsync, cancellationToken);

        async ValueTask<object?> InvokeNextAsync(CancellationToken token)
        {
            if (Interlocked.Exchange(ref invoked, 1) != 0)
                throw new InvalidOperationException("Middleware may invoke next only once.");

            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, token);
            linked.Token.ThrowIfCancellationRequested();
            return await next(context, linked.Token);
        }
    }
}
