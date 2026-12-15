using Microsoft.Extensions.AI;
using OpenAI;
using Relay.Agentic.Providers;

namespace Relay.Agentic.Providers.OpenAI;

internal sealed class OpenAIChatClientFactory(string? apiKey, string? defaultModel) : IChatClientFactory
{
    public IChatClient Create(string? model = null)
    {
        var selectedModel = string.IsNullOrWhiteSpace(model) ? defaultModel : model;

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("OpenAI API key is not configured.");

        if (string.IsNullOrWhiteSpace(selectedModel))
            throw new InvalidOperationException("OpenAI model is not configured.");

        // The Responses adapter is experimental in the pinned SDK; required for reasoning with tools.
#pragma warning disable OPENAI001
        return new OpenAIClient(apiKey).GetResponsesClient().AsIChatClient(selectedModel);
#pragma warning restore OPENAI001
    }
}
