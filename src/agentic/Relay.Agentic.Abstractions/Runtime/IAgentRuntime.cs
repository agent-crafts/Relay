namespace Relay.Agentic.Abstractions.Runtime;

/// <summary>Executes agents without exposing the underlying AI framework.</summary>
public interface IAgentRuntime
{
    /// <summary>Executes an agent with the supplied conversation and tools.</summary>
    /// <param name="request">Agent configuration, input, history and tools.</param>
    /// <param name="cancellationToken">Token used to request cancellation of the run.</param>
    /// <returns>The completed agent response.</returns>
    Task<AgentRunResult> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default);
}
