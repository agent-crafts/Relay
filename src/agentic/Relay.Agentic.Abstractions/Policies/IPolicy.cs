namespace Relay.Agentic.Abstractions.Policies;

/// <summary>Evaluates a typed context. Implementations registered as singletons must be thread-safe.</summary>
public interface IPolicy<in TContext, TResult>
{
    ValueTask<TResult> EvaluateAsync(TContext context, CancellationToken cancellationToken = default);
}
