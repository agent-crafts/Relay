namespace YuMes.Agentic.Abstractions.Middleware;

/// <summary>Intercepts tool invocations to apply cross-cutting behavior.</summary>
public interface IToolMiddleware
{
    /// <summary>Processes a tool invocation, optionally invoking the remainder of the pipeline.</summary>
    /// <param name="context">The current tool invocation context.</param>
    /// <param name="next">The continuation; invoke at most once and await before returning.</param>
    /// <param name="cancellationToken">Cancellation token for the invocation.</param>
    /// <returns>The tool result or a short-circuit result.</returns>
    ValueTask<object?> InvokeAsync(
        ToolInvocationContext context,
        Func<CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken = default);
}
