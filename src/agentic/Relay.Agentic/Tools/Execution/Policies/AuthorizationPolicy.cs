using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Execution.Policies;

/// <summary>Additional authorization for a configured tool, before discovery or invocation.</summary>
public sealed record AuthorizationContext(string ToolName, bool IsDiscovery);

internal sealed class AuthorizationPolicy : IToolPolicy<AuthorizationContext, bool>
{
    public Task<bool> EvaluateAsync(AuthorizationContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(true);
    }
}
