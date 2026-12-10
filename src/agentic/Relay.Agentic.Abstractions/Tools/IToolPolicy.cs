namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Evaluates a tool policy using a strongly typed context and result.</summary>
public interface IToolPolicy<in TContext, TResult>
{
    Task<TResult> EvaluateAsync(TContext context, CancellationToken cancellationToken = default);
}
