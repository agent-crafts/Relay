using Microsoft.Extensions.AI;
using Relay.Agentic.Tools.Execution.Policies;

namespace Relay.Agentic.Tools.Execution;

internal sealed class AuthorizedFunction(AIFunction inner, Func<CancellationToken, Task<bool>>? authorize, Action? beforeInvocation) : DelegatingAIFunction(inner)
{
    private readonly AuthorizationPolicy _policy = new(authorize);

    protected override async ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken cancellationToken)
    {
        beforeInvocation?.Invoke();
        if (!await _policy.IsAllowedAsync(cancellationToken)) throw new UnauthorizedAccessException("Tool access denied.");
        return await inner.InvokeAsync(arguments, cancellationToken);
    }
}
