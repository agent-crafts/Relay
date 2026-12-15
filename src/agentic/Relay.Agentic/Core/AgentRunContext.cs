using Relay.Agentic.Abstractions.Core;

namespace Relay.Agentic.Core;

/// <summary>Holds the request associated with the current execution scope.</summary>
internal sealed class AgentRunContext
{
    public AgentRunRequest? Request { get; set; }
}
