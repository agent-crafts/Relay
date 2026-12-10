using Relay.Agentic.Abstractions.Runtime;

namespace Relay.Agentic.Tests.Runtime;

public sealed class AgentRuntimeTests
{
    [Fact]
    public void Contracts_DoNotReferenceAiFrameworkOrImplementation()
    {
        Assert.DoesNotContain(typeof(IAgentRuntime).Assembly.GetReferencedAssemblies(), r =>
            r.Name == "Relay.Agentic" || r.Name!.StartsWith("Microsoft.Agents.", StringComparison.Ordinal) ||
            r.Name.StartsWith("Microsoft.Extensions.AI", StringComparison.Ordinal));
    }

    [Fact]
    public void Implementation_ExposesOnlyCompositionContracts()
    {
        var exported = typeof(DependencyInjection).Assembly.GetExportedTypes();

        Assert.Equal(3, exported.Length);
        Assert.Contains(typeof(Relay.Agentic.Tools.Execution.Middleware.ExecutionBudgetOptions), exported);
        Assert.Contains(typeof(DependencyInjection), exported);
        Assert.Contains(typeof(AgenticOptions), exported);
    }
}
