using Microsoft.Extensions.AI;

namespace Relay.Agentic.Models;

/// <summary>Host composition contract for resolving a requested or default model client.</summary>
public interface IChatClientFactory
{
    IChatClient Create(string? model = null);
}
