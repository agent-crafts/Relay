# Getting started with Relay.Agentic

## Prerequisites

- .NET 10 SDK
- An OpenAI API key and model identifier
- A checkout of this repository

## Installation

NuGet distribution is planned; package publication is not established by this guide. For now, add project references to both SDK projects from your own .NET console application. Adjust paths to your checkout.

```sh
dotnet add reference /path/to/Relay/src/agentic/Relay.Agentic.Abstractions/Relay.Agentic.Abstractions.csproj
dotnet add reference /path/to/Relay/src/agentic/Relay.Agentic/Relay.Agentic.csproj
dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.15
```

Set OPENAI_API_KEY and OPENAI_MODEL environment variables using your local secret configuration. Never commit credentials.

## Run an agent

```csharp
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic;
using Relay.Agentic.Abstractions.Core;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("OPENAI_API_KEY is required.");
var model = Environment.GetEnvironmentVariable("OPENAI_MODEL")
    ?? throw new InvalidOperationException("OPENAI_MODEL is required.");

var services = new ServiceCollection();
services.AddAgenticAI(options => options.UseOpenAI(apiKey, model));

await using var provider = services.BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();
var runtime = scope.ServiceProvider.GetRequiredService<IAgentRunner>();

var request = new AgentRunRequest { Agent = new AgentDefinition("Assistant", "Explain software architecture concisely."), Input = "What is CQRS?" };

AgentRunResponse response = await runtime.RunAsync(request);
Console.WriteLine(response.Output);
```

The runtime is scoped. Keep the scope alive until execution completes. The host can supply prior user/assistant turns through the request's History property.

See the [console sample](../../samples/Relay.Agentic.Console/) for additional examples and the [technical tutorial](relay-agentic.md) for architecture. Tool and middleware usage chapters will be expanded as their contracts are reviewed.

## Structured output

Define a DTO and request it at execution time using a model that supports structured output:

```csharp
var decision = await runtime.RunAsync<ArchitectureDecision>(request);
Console.WriteLine(decision.Output.Recommendation);

public sealed record ArchitectureDecision(string Recommendation);
```

No consumer JSON parsing is required. Unsupported model capabilities and invalid structured responses can fail the run. Validate business constraints separately.

## Agent runner logging

Lifecycle logging is disabled by default. Call `.UseLogging()` or set `options.EnableLogging = true` in the registration callback to enable it. Configure a logging provider in the host; host log-level filters still apply. This option does not control logging emitted independently by model providers or other host components.

## Fluent configuration

```csharp
services.AddAgenticAI()
    .UseOpenAI(apiKey, defaultModel)
    .UseLogging()
    .UseExecutionBudget();
```

### Per-run tool invocation budget

Set `MaxToolInvocations` on the request to override the configured budget for that execution. A positive override also enables the budget when no global budget is registered. Omit it to retain the default behavior.
