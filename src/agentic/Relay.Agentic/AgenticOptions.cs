using Relay.Agentic.Tools.Execution.Middleware;

namespace Relay.Agentic;

public sealed class AgenticOptions
{
    internal List<Type> MiddlewareTypes { get; } = [];

    public void UseMiddleware<TMiddleware>() where TMiddleware : class, IToolMiddleware
    {
        if (!MiddlewareTypes.Contains(typeof(TMiddleware)))
            MiddlewareTypes.Add(typeof(TMiddleware));
    }

    internal string? ApiKey { get; private set; }
    internal string? DefaultModel { get; private set; }
    internal bool OpenAIConfigured { get; private set; }

    public void UseOpenAI(string? apiKey, string? defaultModel = null)
    {
        ApiKey = apiKey;
        DefaultModel = defaultModel;
        OpenAIConfigured = true;
    }
}
