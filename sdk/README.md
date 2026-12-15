<p align="center">
  <img src="https://raw.githubusercontent.com/agent-crafts/YuMes/main/learning-hub/static/img/favicon.svg" alt="YuMes logo" width="96" />
</p>

<h1 align="center">YuMes.Agentic</h1>

<p align="center"><strong>Build intelligent agents. Keep your architecture clean.</strong></p>

<p align="center">
  <a href="https://www.nuget.org/packages/YuMes.Agentic"><img src="https://img.shields.io/nuget/vpre/YuMes.Agentic?label=NuGet" alt="NuGet version" /></a>
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4" alt=".NET 10" />
  <a href="https://github.com/agent-crafts/YuMes/blob/main/sdk/LICENSE"><img src="https://img.shields.io/badge/license-MIT-256E4B" alt="MIT license" /></a>
  <a href="https://github.com/agent-crafts/YuMes/actions/workflows/agentic-pack.yml"><img src="https://github.com/agent-crafts/YuMes/actions/workflows/agentic-pack.yml/badge.svg" alt="Agentic packages CI" /></a>
</p>

**YuMes.Agentic** is a lightweight, extensible .NET 10 SDK for building and executing AI agents, powered by Microsoft Agent Framework (MAF), Microsoft.Extensions.AI, and the Model Context Protocol (MCP).

It provides a clean, unified API for agent execution, structured responses, tool integration, and execution policies, while keeping applications decoupled from the underlying agent framework and independent of the YuMes platform.

## Features

- **Agent Execution** — Execute AI agents powered by Microsoft Agent Framework, with OpenAI integration.
- **Structured Outputs** — Generate text responses and strongly typed results.
- **Conversation Context** — Maintain multi-turn conversations through host-managed message history.
- **Function Calling** — Expose .NET delegates as agent tools with automatic input schema generation.
- **MCP Integration** — Discover and execute remote tools through the Model Context Protocol.
- **Tool Authorization & Authentication** — Control tool access with authorization policies and Bearer, Basic, and API key authentication for MCP servers.
- **Extensible Middleware** — Customize tool execution through scoped middleware.
- **Execution Control** — Configure execution timeouts, tool invocation budgets, and cooperative cancellation.
- **Observability** — Enable agent lifecycle logging for execution monitoring and diagnostics.
- **Dependency Injection** — Integrate with .NET applications through standard dependency injection and fluent configuration.

## Installation

### Prerequisites

- .NET 10 SDK
- OpenAI API key
- OpenAI model identifier

### Install from NuGet

Once version `0.1.0-preview.3` is published, install YuMes.Agentic:

```console
$ dotnet add package YuMes.Agentic --version 0.1.0-preview.3
```

For standalone console applications, also install:

```console
$ dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.15
```

A single NuGet package delivers the complete agent execution SDK, including the runtime and public APIs.

For local package installation, see the [Getting Started guide](https://github.com/agent-crafts/YuMes/blob/main/sdk/getting-started.md).

## Quick Start

Build and execute your first AI agent in four steps.

### 1. Create a console application

```console
$ dotnet new console -n AgentDemo --framework net10.0
$ cd AgentDemo

$ dotnet add package YuMes.Agentic --version 0.1.0-preview.3
$ dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.15
```

### 2. Configure OpenAI

Set your API key and model using environment variables.

**PowerShell**

```powershell
$env:OPENAI_API_KEY = "<your-api-key>"
$env:OPENAI_MODEL = "<your-model>"
```

**Bash**

```bash
export OPENAI_API_KEY="<your-api-key>"
export OPENAI_MODEL="<your-model>"
```

Never commit API keys to source control.

### 3. Create and execute an agent

Replace the contents of `Program.cs`:

![C# quick start with VS Code syntax colors](https://raw.githubusercontent.com/agent-crafts/YuMes/docs/agentic-sdk-guides/sdk/assets/quick-start-dark.svg)

<details>
<summary>Copy C# source</summary>

```csharp
using Microsoft.Extensions.DependencyInjection;
using YuMes.Agentic;
using YuMes.Agentic.Abstractions.Core;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("OPENAI_API_KEY is required.");

var model = Environment.GetEnvironmentVariable("OPENAI_MODEL")
    ?? throw new InvalidOperationException("OPENAI_MODEL is required.");

// Configure the SDK
var services = new ServiceCollection();

services.AddAgenticAI()
    .UseOpenAI(apiKey, model);

// Resolve the agent runner
await using var provider = services.BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();

var runner = scope.ServiceProvider
    .GetRequiredService<IAgentRunner>();

// Define the agent
var agent = new AgentDefinition(
    "Assistant",
    "You are a helpful AI assistant."
);

// Execute the agent
var response = await runner.RunAsync(new AgentRunRequest
{
    Agent = agent,
    Input = "Explain CQRS in simple terms."
});

Console.WriteLine(response.Output);
```

</details>

### 4. Run the application

```console
$ dotnet run
```

The agent processes your input using the configured OpenAI model and returns a text response.

A live execution requires valid credentials, model access, and network connectivity. Provider charges may apply.

## Documentation

- [Getting started](https://github.com/agent-crafts/YuMes/blob/main/sdk/getting-started.md) — installation, configuration and practical examples.
- [Technical guide](https://github.com/agent-crafts/YuMes/blob/main/sdk/yumes-agentic.md) — architecture, execution lifecycle and resource ownership.
- [Console sample](https://github.com/agent-crafts/YuMes/tree/main/samples/YuMes.Agentic.Console) — repository examples.

## Scope and limitations

YuMes.Agentic provides execution primitives, not a complete agent platform. The host owns identity, authorization, secrets, conversation persistence and business validation. Persistent MAF sessions, streaming responses, retrieval and durable workflows are not exposed by the current public API.

Concrete runtime types are internal; the public contracts and configuration API are the intended integration surface. Preview releases may introduce breaking changes.

## License

The SDK is distributed under the [MIT license](https://github.com/agent-crafts/YuMes/blob/main/sdk/LICENSE).
