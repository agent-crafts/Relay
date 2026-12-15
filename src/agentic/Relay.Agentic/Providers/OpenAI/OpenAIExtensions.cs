using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Providers;
using Relay.Agentic.Providers.OpenAI;

namespace Relay.Agentic;

/// <summary>Provides extensions for configuring OpenAI as an agent model provider.</summary>
public static class OpenAIExtensions
{
    /// <summary>Registers the OpenAI chat client factory for agent execution.</summary>
    /// <param name="options">The agent configuration.</param>
    /// <param name="apiKey">The OpenAI API key.</param>
    /// <param name="defaultModel">The model used when an agent does not specify one.</param>
    /// <returns>The agent configuration for further customization.</returns>
    /// <remarks>Preserves an existing chat client factory registration. Credentials and model selection are validated when a client is created.</remarks>
    public static AgentOptions UseOpenAI(
        this AgentOptions options,
        string? apiKey,
        string? defaultModel = null)
    {
        ArgumentNullException.ThrowIfNull(options);

        options.Services.TryAddSingleton<IChatClientFactory>(_ =>
            new OpenAIChatClientFactory(apiKey, defaultModel));

        return options;
    }
}
