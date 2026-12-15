using Microsoft.Extensions.AI;

namespace YuMes.Agentic.Tools;

/// <summary>Enforces function and argument authorization before invocation.</summary>
internal sealed class FunctionAccessGuard(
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

        if (!await authorize(cancellationToken))
            throw new UnauthorizedAccessException("Tool access denied.");

        if (!AreArgumentsAuthorized(arguments))
            throw new UnauthorizedAccessException("Tool access denied.");

        cancellationToken.ThrowIfCancellationRequested();

        return await inner.InvokeAsync(arguments, cancellationToken);
    }

    private bool AreArgumentsAuthorized(AIFunctionArguments arguments)
    {
        if (authorizeArguments is null)
            return true;

        var values = arguments.ToDictionary(
            argument => argument.Key,
            argument => argument.Value,
            StringComparer.Ordinal);

        return authorizeArguments(values);
    }
}
