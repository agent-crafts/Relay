# Relay.Agentic — Single-agent runtime

Relay.Agentic is a provider-neutral application-level integration layer over Microsoft Agent Framework. It is not a replacement for the framework and does not prescribe a task-specific output schema.

## First use case

A consumer supplies an already configured Microsoft.Extensions.AI IChatClient, an agent name and trusted instructions, and a user task. The runtime creates a framework agent and returns its native AgentResponse.

```csharp
using Relay.Agentic.Agents;
using Relay.Agentic.Runtime;

// chatClient is an IChatClient configured by the host.
var runtime = new AgentRuntime(chatClient);
var definition = new AgentDefinition("Translator", "Translate text into English.");
var response = await runtime.RunAsync(definition, "Bonjour");
Console.WriteLine(response);
```

The host owns provider configuration, credentials, client lifetime and authorization. Instructions must come from trusted configuration. This first increment creates a new agent per run and does not maintain conversational sessions.

## Scope

Microsoft.Agents.AI 1.28.0 provides the underlying agent implementation and Microsoft.Extensions.AI abstractions transitively. No custom tool contract, software planning schema, state machine, orchestration or persistence is introduced. Add capabilities only when a concrete use case requires them. No existing Relay feature is wired to the runtime yet.

## Validation

Run from the repository root:

```sh
dotnet restore Relay.slnx
dotnet build Relay.slnx --no-restore
dotnet test Relay.slnx --no-build
```

A constructor guard test is included. A provider-backed smoke test and further behavioral tests remain required; no build or model call has been verified in the editing environment.
