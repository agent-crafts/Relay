namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Wraps a tool invocation with cross-cutting behavior.</summary>
public interface IToolMiddleware
{
    /// <summary>Processes an invocation before or after the next middleware, or short-circuits it.</summary>
    /// <param name="context">Invocation metadata and a callback to abort the run.</param>
    /// <param name="next">Continuation; call at most once and await it before returning.</param>
    /// <param name="cancellationToken">Cancellation token for the invocation.</param>
    /// <returns>The tool result or a short-circuit result.</returns>
    ValueTask<object?> InvokeAsync(
        ToolInvocationContext context,
        Func<CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken);
}
