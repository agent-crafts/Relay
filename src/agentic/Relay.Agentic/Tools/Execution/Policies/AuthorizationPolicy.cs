using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Policies;

namespace Relay.Agentic.Tools.Execution.Policies;

internal sealed class AuthorizationPolicy : IToolPolicy<AuthorizationContext, bool>
{
    public Task<bool> EvaluateAsync(AuthorizationContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(true);
    }
}
