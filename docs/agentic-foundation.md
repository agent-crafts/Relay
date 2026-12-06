# Relay.Agentic — Single-agent runtime

Relay.Application references only Relay.Agentic.Abstractions for agent execution. The contracts project has no package or project dependencies. Relay.Agentic implements the runtime internally using Microsoft Agent Framework.

## Application usage

```csharp
using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;

public sealed class TranslateHandler(IAgentRuntime runtime)
{
    public Task<AgentRunResult> HandleAsync(string input, CancellationToken ct)
        => runtime.RunAsync(new AgentRunRequest(new AgentDefinition("Translator", "Translate into English."), input), ct);
}
```

The result is text-only. Instructions must come from trusted configuration. Each run creates a new agent and can replay bounded conversation history through framework chat messages; no native session storage, tools or persistence yet.

## Host composition

```csharp
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic;

services.AddAgenticAI(options => options.UseOpenAI(apiKey, defaultModel));
```

The host supplies credentials and an optional default model through the composition API. Relay.Agentic owns the internal factory and OpenAI client creation. Both Web and Console use the same registration method. Credentials and model availability are checked when execution needs a client; no AI framework types are exposed through the application contracts.

## Validation

Run dotnet restore Relay.slnx, dotnet build Relay.slnx --no-restore, and dotnet test Relay.slnx --no-build. DI and assembly boundary tests are included; build, tests and model execution remain unverified.

## Runnable sample

See [Relay.Agentic.Console](../samples/Relay.Agentic.Console/README.md) for a OpenAI API smoke test. Provider configuration stays in the sample composition root.

## Agent profile playground

The shared Owner-only Playground dialog opens in place from the roster or agent profile and tests the current active version of enabled agents using their stored model, instructions and temperature. The temporary chat replays completed user/assistant turns from browser memory. No tools, persistence or assignment side effects. History is untrusted conversational context, never agent instructions. A changed active version requires a new chat. Responses are currently returned as complete text, not streamed. Web configuration uses AgenticAI:OpenAI:ApiKey and AgenticAI:OpenAI:DefaultModel in appsettings.json. The committed values are empty placeholders; set the API key using Web user secrets (`dotnet user-secrets set "AgenticAI:OpenAI:ApiKey" "YOUR_API_KEY" --project src/Relay.Web`) or the AgenticAI__OpenAI__ApiKey environment variable. DefaultModel is optional for requests with an explicit model. The console sample retains its OPENAI_API_KEY and OPENAI_MODEL environment variables. The browser sends the prompt, bounded history and a conversation version marker (not a version selector) with the agent ID in the route; the server loads the current active version from the database and validates eligibility. Draft and archived versions are not executable in this playground. Cancellation is cooperative and a 90-second server timeout bounds the request. Provider billing may still apply after cancellation.
