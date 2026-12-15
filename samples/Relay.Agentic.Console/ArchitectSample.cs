using Relay.Agentic.Abstractions.Core;

namespace Relay.Agentic.ConsoleSample;

internal sealed class ArchitectSample(IAgentRuntime runtime)
{
    public Task<AgentRunResponse> RunAsync(string input, CancellationToken cancellationToken)
        => runtime.RunAsync(
            new AgentRunRequest(
                new AgentDefinition("SoftwareArchitect", "You are an expert software architect. Explain trade-offs and keep recommendations concise."),
                input),
            cancellationToken);
}
