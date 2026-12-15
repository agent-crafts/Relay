using Relay.Agentic.Abstractions.Middleware;
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tests.Runtime;

public sealed class ExecutionBudgetTests
{
    [Fact]
    public void Budget_IsOptIn()
    {
        var services = new ServiceCollection();
        services.AddAgenticAI(options => options.UseOpenAI(null));
        Assert.DoesNotContain(services, s => s.ServiceType == typeof(IToolMiddleware));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Budget_RejectsInvalidLimits(int limit)
    {
        var services = new ServiceCollection();
        Assert.Throws<ArgumentOutOfRangeException>(() => services.AddAgenticAI(options =>
        {
            options.UseOpenAI(null);
            options.UseExecutionBudget(budget => budget.MaxToolInvocations = limit);
        }));
    }

    [Theory]
    [InlineData(10, false)]
    [InlineData(2, true)]
    public async Task Budget_EnforcesLimitAndIsScoped(int limit, bool configure)
    {
        var services = new ServiceCollection();
        services.AddAgenticAI(options =>
        {
            options.UseOpenAI(null);
            if (configure)
                options.UseExecutionBudget(budget => budget.MaxToolInvocations = limit);
            else
                options.UseExecutionBudget();
        });
        using var provider = services.BuildServiceProvider();
        using var first = provider.CreateScope();
        using var second = provider.CreateScope();
        var middleware = first.ServiceProvider.GetRequiredService<IToolMiddleware>();
        var other = second.ServiceProvider.GetRequiredService<IToolMiddleware>();
        Assert.NotSame(middleware, other);
        var calls = 0;
        string? reason = null;
        var context = new ToolInvocationContext("tool", new Dictionary<string, object?>(), value => reason = value);
        ValueTask<object?> Next(CancellationToken token)
        {
            calls++;
            return ValueTask.FromResult<object?>(42);
        }

        for (var i = 0; i < limit; i++)
            await middleware.InvokeAsync(context, Next, default);
        await Assert.ThrowsAsync<InvalidOperationException>(() => middleware.InvokeAsync(context, Next, default).AsTask());
        Assert.Equal(limit, calls);
        Assert.NotNull(reason);
        await other.InvokeAsync(context, Next, default);
        Assert.Equal(limit + 1, calls);
    }

    [Fact]
    public void CustomMiddleware_CanBeRegisteredWithoutBuiltInBudget()
    {
        var services = new ServiceCollection();
        services.AddAgenticAI(options =>
        {
            options.UseOpenAI(null);
            options.UseMiddleware<CustomMiddleware>();
        });
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        Assert.IsType<CustomMiddleware>(Assert.Single(scope.ServiceProvider.GetServices<IToolMiddleware>()));
    }

    public sealed class CustomMiddleware : IToolMiddleware
    {
        public ValueTask<object?> InvokeAsync(ToolInvocationContext context,
            Func<CancellationToken, ValueTask<object?>> next, CancellationToken cancellationToken)
            => next(cancellationToken);
    }
}
