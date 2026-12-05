using Microsoft.Extensions.AI;

namespace Relay.Agentic.Models;

/// <summary>Internal contract for resolving a requested or default model client.</summary>
internal interface IChatClientFactory
{
    IChatClient Create(string? model = null);
}
