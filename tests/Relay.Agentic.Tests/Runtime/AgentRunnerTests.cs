using Relay.Agentic.Abstractions.Core;

namespace Relay.Agentic.Tests.Runtime;

public sealed class AgentRunnerTests
{
    [Fact]
    public void Contracts_DoNotReferenceAiFrameworkOrImplementation()
    {
        Assert.DoesNotContain(typeof(IAgentRunner).Assembly.GetReferencedAssemblies(), r =>
            r.Name == "Relay.Agentic" || r.Name!.StartsWith("Microsoft.Agents.", StringComparison.Ordinal) ||
            r.Name.StartsWith("Microsoft.Extensions.AI", StringComparison.Ordinal));
    }

    [Fact]
    public void Implementation_ExposesOnlyCompositionContracts()
    {
        var exported = typeof(DependencyInjection).Assembly.GetExportedTypes();

        Assert.Equal(7, exported.Length);
        Assert.Contains(typeof(OpenAIExtensions), exported);
        Assert.Contains(typeof(MiddlewareExtensions), exported);
        Assert.Contains(typeof(ExecutionBudgetExtensions), exported);
        Assert.Contains(typeof(AgentOptionsExtensions), exported);
        Assert.Contains(typeof(Relay.Agentic.Tools.Execution.Middleware.ExecutionBudgetOptions), exported);
        Assert.Contains(typeof(DependencyInjection), exported);
        Assert.Contains(typeof(AgentOptions), exported);
    }
}
