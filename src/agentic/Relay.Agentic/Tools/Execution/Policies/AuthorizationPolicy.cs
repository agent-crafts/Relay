using Relay.Agentic.Abstractions.Policies;

namespace Relay.Agentic.Tools.Execution.Policies;

internal sealed class AuthorizationPolicy : IPolicy<AuthorizationContext, bool>
{
    public ValueTask<bool> EvaluateAsync(AuthorizationContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(true);
    }
}
