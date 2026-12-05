using Microsoft.Extensions.AI;
using OpenAI;
using Relay.Agentic.Models;

namespace Relay.Agentic.ConsoleSample;

internal sealed class OpenAIChatClientFactory(string apiKey, string defaultModel) : IChatClientFactory
{
    public IChatClient Create(string? model = null)
    {
        var selectedModel = string.IsNullOrWhiteSpace(model) ? defaultModel : model;

        return new OpenAIClient(apiKey).GetChatClient(selectedModel).AsIChatClient();
    }
}
