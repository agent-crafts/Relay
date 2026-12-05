using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.AI;
using Relay.Agentic.Runtime;

namespace Relay.Agentic.Tests;

public sealed class DependencyInjectionTests
{
    [Fact]
    public void AddRelayAgentic_RegistersScopedRuntimeOnlyOnce()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddRelayAgentic());
        services.AddRelayAgentic();

        var registration = Assert.Single(services, service => service.ServiceType == typeof(AgentRuntime));
        Assert.Equal(ServiceLifetime.Scoped, registration.Lifetime);
        Assert.Equal(typeof(AgentRuntime), registration.ImplementationType);
        Assert.DoesNotContain(services, service => service.ServiceType == typeof(IChatClient));
    }

    [Fact]
    public void AddRelayAgentic_PreservesHostRuntimeRegistration()
    {
        var services = new ServiceCollection();
        services.AddTransient<AgentRuntime>();

        services.AddRelayAgentic();

        var registration = Assert.Single(services, service => service.ServiceType == typeof(AgentRuntime));
        Assert.Equal(ServiceLifetime.Transient, registration.Lifetime);
    }

    [Fact]
    public void RuntimeResolution_RequiresHostModelClient()
    {
        var services = new ServiceCollection();
        services.AddRelayAgentic();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        Assert.Throws<InvalidOperationException>(() =>
            scope.ServiceProvider.GetRequiredService<AgentRuntime>());
    }
}
