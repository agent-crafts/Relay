using Microsoft.Extensions.AI;
using OpenAI;
using Relay.Agentic.Models;

namespace Relay.Web.Agents;

internal sealed class OpenAIChatClientFactory(IConfiguration configuration) : IChatClientFactory
{
    public IChatClient Create(string? model = null)
    {
        var key = configuration["OPENAI_API_KEY"];
        var selectedModel = string.IsNullOrWhiteSpace(model) ? configuration["OPENAI_MODEL"] : model;

        if (string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException("OpenAI API key is not configured.");

        if (string.IsNullOrWhiteSpace(selectedModel))
            throw new InvalidOperationException("OpenAI model is not configured.");

        return new OpenAIClient(key).GetChatClient(selectedModel).AsIChatClient();
    }
}
