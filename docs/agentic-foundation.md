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

The result is text-only. Instructions must come from trusted configuration. Each run creates a new agent; no sessions, tools or persistence yet.

## Host composition

```csharp
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic;
using Relay.Agentic.Models;

services.AddSingleton<IChatClientFactory, OpenAIChatClientFactory>();
services.AddRelayAgentic();
```

The host owns model configuration, credentials and client lifetime. Scoped registration is idempotent. The host supplies its own factory implementation. The runtime depends on that single factory, which resolves an explicit model or a configured default. Both Web and Console use AddRelayAgentic(); provider clients are created only when a run needs one. The factory contract is a composition-only API in Relay.Agentic, not an application contract.

## Validation

Run dotnet restore Relay.slnx, dotnet build Relay.slnx --no-restore, and dotnet test Relay.slnx --no-build. DI and assembly boundary tests are included; build, tests and model execution remain unverified.

## Runnable sample

See [Relay.Agentic.Console](../samples/Relay.Agentic.Console/README.md) for a OpenAI API smoke test. Provider configuration stays in the sample composition root.

## Agent profile playground

The Owner-only profile dialog tests saved active or draft versions of enabled agents using their stored model, instructions and temperature. Each run is independent, with no tools, persistence or assignment side effects. Configure OPENAI_API_KEY in Web user secrets or environment configuration. OPENAI_MODEL is the optional default for requests without an explicit model. The browser sends only the version ID and prompt; the server resolves configuration and validates eligibility. Cancellation is cooperative and a 90-second server timeout bounds the request. Provider billing may still apply after cancellation.
