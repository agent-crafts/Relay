using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Tools.Execution.Policies.Authorization;
using Microsoft.Extensions.AI;

namespace Relay.Agentic.Tools.Execution;

internal sealed class AuthorizedFunction(
    AIFunction inner,
    Func<CancellationToken, Task<bool>>? authorize,
    Action? beforeInvocation,
    IToolPolicy<AuthorizationContext, bool>? policy = null,
    string? configuredName = null) : DelegatingAIFunction(inner)
{
    protected override async ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        beforeInvocation?.Invoke();
        if (authorize is not null && !await authorize(cancellationToken))
            throw new UnauthorizedAccessException("Tool access denied.");
        if (policy is not null && !await policy.EvaluateAsync(new AuthorizationContext(configuredName ?? inner.Name, false), cancellationToken))
            throw new UnauthorizedAccessException("Tool access denied.");
        cancellationToken.ThrowIfCancellationRequested();
        return await inner.InvokeAsync(arguments, cancellationToken);
    }
}
