namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Wraps a tool invocation. Call next at most once and await it before returning.</summary>
public interface IToolMiddleware
{
    ValueTask<object?> InvokeAsync(
        ToolInvocationContext context,
        Func<CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken);
}
