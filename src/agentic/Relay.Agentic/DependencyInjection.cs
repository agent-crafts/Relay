using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Runtime;
using Relay.Agentic.Abstractions.Runtime;

namespace Relay.Agentic;

public static class DependencyInjection
{
    /// <summary>Registers the runtime. The host must register an IChatClientFactory.</summary>
    public static IServiceCollection AddRelayAgentic(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IAgentRuntime, AgentRuntime>();
        return services;
    }
}
