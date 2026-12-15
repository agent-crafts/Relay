using YuMes.Agentic.Abstractions.Core;

namespace YuMes.Agentic.ConsoleSample;

internal sealed class ArchitectSample(IAgentRunner runtime)
{
    public Task<AgentRunResponse> RunAsync(string input, CancellationToken cancellationToken)
        => runtime.RunAsync(
            new AgentRunRequest { Agent = new AgentDefinition("SoftwareArchitect", "You are an expert software architect. Explain trade-offs and keep recommendations concise."), Input = input },
            cancellationToken);
}
