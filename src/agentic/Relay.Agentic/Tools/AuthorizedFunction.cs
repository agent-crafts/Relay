using Microsoft.Extensions.AI;

namespace Relay.Agentic.Tools.Execution;

internal sealed class AuthorizedFunction(
    AIFunction inner,
    Func<CancellationToken, Task<bool>> authorize,
    Func<IReadOnlyDictionary<string, object?>, bool>? authorizeArguments = null)
    : DelegatingAIFunction(inner)
{
    protected override async ValueTask<object?> InvokeCoreAsync(
        AIFunctionArguments arguments,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!await authorize(cancellationToken) ||
            (authorizeArguments is not null && !authorizeArguments(arguments.ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal))))
            throw new UnauthorizedAccessException("Tool access denied.");

        cancellationToken.ThrowIfCancellationRequested();

        return await inner.InvokeAsync(arguments, cancellationToken);
    }
}
