namespace Relay.Agentic.Tools.Execution.Middleware;

/// <summary>Tracks middleware registration order and prevents duplicate types.</summary>
internal sealed class MiddlewareOptions
{
    private readonly HashSet<Type> _registered = [];

    internal bool TryRegister(Type type) => _registered.Add(type);
}
