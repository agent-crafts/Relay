namespace Relay.Agentic.Abstractions.Tools.Policies;

/// <summary>Evaluates a tool policy using a strongly typed context and result.</summary>
public interface IToolPolicy<in TContext, TResult>
{
    ValueTask<TResult> EvaluateAsync(TContext context, CancellationToken cancellationToken = default);
}
