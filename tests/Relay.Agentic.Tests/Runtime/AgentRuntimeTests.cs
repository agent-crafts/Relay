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
    public void Implementation_ExposesOnlyCompositionEntryPoint()
    {
        Assert.Equal(typeof(DependencyInjection), Assert.Single(typeof(DependencyInjection).Assembly.GetExportedTypes()));
    }
}
