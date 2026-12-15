using Microsoft.Extensions.AI;

namespace YuMes.Agentic.Providers;

/// <summary>Internal contract for resolving a requested or default model client.</summary>
internal interface IChatClientFactory
{
    IChatClient Create(string? model = null);
}
