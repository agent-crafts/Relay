using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Runtime;
using Relay.Agentic.Abstractions.Runtime;

namespace Relay.Agentic;

public static class DependencyInjection
{
    /// <summary>Registers the runtime. The host must register an IChatClient.</summary>
    public static IServiceCollection AddRelayAgentic(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IAgentRuntime, AgentRuntime>();
        return services;
    }

    /// <summary>Registers a runtime using a host-provided model selector.</summary>
    public static IServiceCollection AddRelayAgenticWithModelSelection(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddScoped<IAgentRuntime>(sp => new AgentRuntime(null, sp.GetRequiredService<Func<string, IChatClient>>()));
        return services;
    }
}
