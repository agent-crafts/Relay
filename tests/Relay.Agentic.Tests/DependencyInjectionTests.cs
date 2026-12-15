using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Core;

namespace Relay.Agentic.Tests;

public sealed class DependencyInjectionTests
{
    [Fact]
    public void AddAgenticAI_RegistersScopedContractOnlyOnce()
    {
        var services = new ServiceCollection();
        Assert.Same(services, services.AddAgenticAI(options => options.UseOpenAI(null)));
        services.AddAgenticAI(options => options.UseOpenAI(null));
        var registration = Assert.Single(services, s => s.ServiceType == typeof(IAgentRuntime));
        Assert.Equal(ServiceLifetime.Scoped, registration.Lifetime);
        Assert.NotNull(registration.ImplementationType);
        Assert.False(registration.ImplementationType!.IsVisible);
        Assert.True(typeof(IAgentRuntime).IsAssignableFrom(registration.ImplementationType));
        Assert.DoesNotContain(services, s => s.ServiceType == typeof(IChatClient));
        Assert.DoesNotContain(services, s => s.ServiceType == registration.ImplementationType);
    }

    [Fact]
    public void AddAgenticAI_PreservesHostRegistration()
    {
        var services = new ServiceCollection();
        services.AddTransient<IAgentRuntime>(_ => new StubRuntime());
        services.AddAgenticAI(options => options.UseOpenAI(null));
        Assert.Equal(ServiceLifetime.Transient, Assert.Single(services, s => s.ServiceType == typeof(IAgentRuntime)).Lifetime);
    }

    [Fact]
    public void AddAgenticAI_RequiresProviderConfiguration()
    {
        var services = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(() => services.AddAgenticAI(_ => { }));
    }

    [Fact]
    public void RuntimeResolution_DoesNotRequireCredentialsUntilExecution()
    {
        var services = new ServiceCollection();
        services.AddAgenticAI(options => options.UseOpenAI(null));

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IAgentRuntime>());
    }

    private sealed class StubRuntime : IAgentRuntime
    {
        public Task<AgentRunResponse<T>> RunAsync<T>(AgentRunRequest request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Structured output is not used by this test double.");

        public Task<AgentRunResponse> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
            => Task.FromResult(new AgentRunResponse("stub"));
    }
}
