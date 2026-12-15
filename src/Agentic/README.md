# Relay.Agentic

A reusable .NET 10 SDK for executing AI agents with Microsoft Agent Framework (MAF), Microsoft.Extensions.AI and the Model Context Protocol (MCP) SDK.

Build agent-enabled applications using a small public API without coupling your application to the underlying agent implementation or the Relay platform.

## Features

- Text and typed structured responses.
- Host-managed conversation history.
- Delegate-backed function tools and input schema generation.
- MCP tool discovery and authorized execution with Bearer, Basic or API key authentication.
- Scoped tool middleware, invocation budgets and cooperative cancellation.
- Opt-in agent lifecycle logging.

## Installation

Requires the .NET 10 SDK. The public provider configuration currently supports OpenAI.

Install the single SDK package once preview.2 is available on NuGet.org:

```sh
dotnet add package Relay.Agentic --version 0.1.0-preview.2
```

For a standalone console application, also install the DI container:

```sh
dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.15
```

The SDK package includes both runtime and contract assemblies. No separate Relay.Agentic.Abstractions package is required.

## Quick start

Set OPENAI_API_KEY and OPENAI_MODEL in your environment using your local secret configuration. In a .NET 10 console application:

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

var runner = scope.ServiceProvider.GetRequiredService<IAgentRunner>();
var response = await runner.RunAsync(new AgentRunRequest
{
    Agent = new AgentDefinition("Assistant", "Explain technical concepts clearly."),
    Input = "What is CQRS?"
});

Console.WriteLine(response.Output);
```

Run with `dotnet run`. A live run requires valid credentials, a supported model and network access; provider charges may apply.

## Documentation

- [Getting started](https://github.com/agent-crafts/Relay/blob/main/src/Agentic/getting-started.md) — installation, configuration and practical examples.
- [Technical guide](https://github.com/agent-crafts/Relay/blob/main/src/Agentic/relay-agentic.md) — architecture, execution lifecycle and resource ownership.
- [Console sample](https://github.com/agent-crafts/Relay/tree/main/samples/Relay.Agentic.Console) — repository examples.

## Scope and limitations

Relay.Agentic provides execution primitives, not a complete agent platform. The host owns identity, authorization, secrets, conversation persistence and business validation. Persistent MAF sessions, streaming responses, retrieval and durable workflows are not exposed by the current public API.

Concrete runtime types are internal; the public contracts and configuration API are the intended integration surface. Preview releases may introduce breaking changes.

## License

The SDK is distributed under the [MIT license](https://github.com/agent-crafts/Relay/blob/main/src/Agentic/LICENSE).
