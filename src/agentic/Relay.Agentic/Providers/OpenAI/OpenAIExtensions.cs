using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Providers;
using Relay.Agentic.Providers.OpenAI;

namespace Relay.Agentic;

/// <summary>Registers OpenAI model services.</summary>
public static class OpenAIExtensions
{
    /// <summary>Configures OpenAI as the model provider.</summary>
    public static AgentOptions UseOpenAI(this AgentOptions options, string? apiKey, string? defaultModel = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Services.TryAddSingleton<IChatClientFactory>(_ =>
            new OpenAIChatClientFactory(apiKey, defaultModel));
        return options;
    }
}
