using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Relay.Agentic.Tools.Execution.Middleware;

/// <summary>Consumer extension for the native MAF function invocation pipeline.</summary>
public interface IToolMiddleware
{
    ValueTask<object?> InvokeAsync(
        AIAgent agent,
        FunctionInvocationContext context,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken);
}
