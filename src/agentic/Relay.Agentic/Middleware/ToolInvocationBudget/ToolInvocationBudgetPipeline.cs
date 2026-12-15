using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Middleware;

namespace Relay.Agentic.Middleware.ToolInvocationBudget;

/// <summary>Applies a request-specific budget without changing shared configuration.</summary>
internal static class ToolInvocationBudgetPipeline
{
    public static IEnumerable<IToolMiddleware> Resolve(IServiceProvider services, int? limit)
    {
        var middleware = services.GetServices<IToolMiddleware>().ToList();

        if (limit is null)
            return middleware;

        var budget = new ToolInvocationBudgetMiddleware(limit.Value);
        var index = middleware.FindIndex(item => item is ToolInvocationBudgetMiddleware);

        if (index >= 0)
            middleware[index] = budget;
        else
            middleware.Insert(0, budget);

        return middleware;
    }
}
