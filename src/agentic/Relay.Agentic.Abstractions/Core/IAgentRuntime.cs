namespace Relay.Agentic.Abstractions.Core;

/// <summary>Executes agents without exposing the underlying AI framework.</summary>
public interface IAgentRuntime
{
    /// <summary>Executes an agent with the supplied conversation and tools.</summary>
    /// <param name="request">Agent configuration, input, history and tools.</param>
    /// <param name="cancellationToken">Token used to request cancellation of the run.</param>
    /// <returns>The completed agent response.</returns>
    Task<AgentRunResponse> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default);

    /// <summary>Executes an agent and requests structured output from a compatible model.</summary>
    /// <typeparam name="T">The requested output type.</typeparam>
    /// <param name="request">Agent configuration, input, history and tools.</param>
    /// <param name="cancellationToken">Token used to request cancellation of the run.</param>
    /// <returns>The completed structured response.</returns>
    Task<AgentRunResponse<T>> RunAsync<T>(AgentRunRequest request, CancellationToken cancellationToken = default);
}
