namespace Relay.Agentic.Tools.Execution.Policies;

internal sealed class AuthorizationPolicy(Func<CancellationToken, Task<bool>>? authorize)
{
    public async Task<bool> IsAllowedAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return authorize is null || await authorize(cancellationToken);
    }
}
