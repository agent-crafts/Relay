using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Abstractions.Middleware;

namespace Relay.Agentic;

/// <summary>Registers custom tool middleware.</summary>
public static class MiddlewareExtensions
{
    /// <summary>Registers scoped middleware in pipeline order, ignoring duplicate types.</summary>
    public static AgentOptions UseMiddleware<TMiddleware>(this AgentOptions options)
        where TMiddleware : class, IToolMiddleware
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Services.TryAddEnumerable(ServiceDescriptor.Scoped<IToolMiddleware, TMiddleware>());
        return options;
    }
}
