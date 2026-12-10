using Microsoft.Extensions.AI;

namespace Relay.Agentic.Tools.Execution;

internal sealed class AuthorizedFunction(
    AIFunction inner,
    Func<CancellationToken, Task<bool>>? authorize,
    Action? beforeInvocation) : DelegatingAIFunction(inner)
{
    protected override async ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        beforeInvocation?.Invoke();
        if (authorize is not null && !await authorize(cancellationToken))
            throw new UnauthorizedAccessException("Tool access denied.");
        cancellationToken.ThrowIfCancellationRequested();
        return await inner.InvokeAsync(arguments, cancellationToken);
    }
}
