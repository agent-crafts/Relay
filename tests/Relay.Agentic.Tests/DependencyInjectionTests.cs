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
        var registration = Assert.Single(services, s => s.ServiceType == typeof(IAgentRunner));
        Assert.Equal(ServiceLifetime.Scoped, registration.Lifetime);
        Assert.NotNull(registration.ImplementationType);
        Assert.False(registration.ImplementationType!.IsVisible);
        Assert.True(typeof(IAgentRunner).IsAssignableFrom(registration.ImplementationType));
        Assert.DoesNotContain(services, s => s.ServiceType == typeof(IChatClient));
        Assert.DoesNotContain(services, s => s.ServiceType == registration.ImplementationType);
    }

    [Fact]
    public void AddAgenticAI_PreservesHostRegistration()
    {
        var services = new ServiceCollection();
        services.AddTransient<IAgentRunner>(_ => new StubRuntime());
        services.AddAgenticAI(options => options.UseOpenAI(null));
        Assert.Equal(ServiceLifetime.Transient, Assert.Single(services, s => s.ServiceType == typeof(IAgentRunner)).Lifetime);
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

        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IAgentRunner>());
    }

    [Fact]
    public void FluentConfiguration_RegistersRuntimeOptions()
    {
        var services = new ServiceCollection();
        services.AddAgenticAI()
            .UseOpenAI(null)
            .ConfigureRuntime(options =>
            {
                options.RunTimeout = TimeSpan.FromMinutes(5);
                options.EnableLogging = true;
            });

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<AgentOptions>();
        Assert.Equal(TimeSpan.FromMinutes(5), options.RunTimeout);
        Assert.True(options.EnableLogging);
    }

    [Fact]
    public void RuntimeOptions_RejectInvalidTimeout()
    {
        var options = new AgentOptions(new ServiceCollection());
        Assert.Throws<ArgumentOutOfRangeException>(() => options.RunTimeout = TimeSpan.Zero);
        Assert.False(options.EnableLogging);
    }

    private sealed class StubRuntime : IAgentRunner
    {
        public Task<AgentRunResponse<T>> RunAsync<T>(AgentRunRequest request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException("Structured output is not used by this test double.");

        public Task<AgentRunResponse> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
            => Task.FromResult(new AgentRunResponse("stub"));
    }
}
