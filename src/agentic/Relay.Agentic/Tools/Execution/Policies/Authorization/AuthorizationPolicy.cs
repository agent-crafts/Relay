using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Execution.Policies.Authorization;

internal sealed class AuthorizationPolicy : IToolPolicy<AuthorizationContext, bool>
{
    public Task<bool> EvaluateAsync(AuthorizationContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(true);
    }
}
