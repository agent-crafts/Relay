using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;

namespace Relay.Agentic.ConsoleSample;

internal sealed class ArchitectSample(IAgentRuntime runtime)
{
    public Task<AgentRunResult> RunAsync(string input, CancellationToken cancellationToken)
        => runtime.RunAsync(
            new AgentRunRequest(
                new AgentDefinition("SoftwareArchitect", "You are an expert software architect. Explain trade-offs and keep recommendations concise."),
                input),
            cancellationToken);
}
