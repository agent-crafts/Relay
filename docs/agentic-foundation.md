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
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic;

services.AddSingleton<IChatClient>(chatClient);
services.AddRelayAgentic();
```

The host owns model configuration, credentials and client lifetime. Scoped registration is idempotent. No existing use case or Web composition root is wired yet.

## Validation

Run dotnet restore Relay.slnx, dotnet build Relay.slnx --no-restore, and dotnet test Relay.slnx --no-build. DI and assembly boundary tests are included; build, tests and model execution remain unverified.

## Runnable sample

See [Relay.Agentic.Console](../src/samples/Relay.Agentic.Console/README.md) for a GitHub Models smoke test. Provider configuration stays in the sample composition root.
