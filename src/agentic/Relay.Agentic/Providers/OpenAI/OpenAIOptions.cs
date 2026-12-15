namespace Relay.Agentic.Providers.OpenAI;

/// <summary>Holds host-provided OpenAI configuration.</summary>
internal sealed class OpenAIOptions(string? apiKey, string? defaultModel)
{
    internal string? ApiKey { get; } = apiKey;
    internal string? DefaultModel { get; } = defaultModel;
}
