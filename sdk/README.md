# YuMes.Agentic

A reusable .NET 10 agent execution library built on Microsoft Agent Framework (MAF), Microsoft.Extensions.AI and the MCP SDK. It is independent of the YuMes application.

## Package

`YuMes.Agentic` includes the runtime and public contracts in a single NuGet package. Import `YuMes.Agentic.Core`, `YuMes.Agentic.Tools` or `YuMes.Agentic.Mcp` according to the capability you need. Concrete runtime types are internal.

## Capabilities

- Text and typed structured agent responses
- Host-supplied conversation history
- Delegate-backed function tools and schema generation
- MCP tool discovery and authorized execution
- Bearer, Basic and API key MCP authentication
- Scoped tool middleware, cooperative deadlines and invocation budgets
- Optional runtime lifecycle logging

## Installation and usage

Requires .NET 10 and an OpenAI API key and model identifier. Once the YuMes package is published, install only `YuMes.Agentic` as follows:

```sh
dotnet add package YuMes.Agentic --version 0.1.0-preview.3
```

See the [getting started guide](getting-started.md) for local packaging.

Start with AddAgenticAI and UseOpenAI, resolve IAgentRunner from a service scope, and call RunAsync with an AgentRunRequest.

- [Getting started: installation, configuration and examples](getting-started.md)
- [Technical tutorial: architecture, contracts and lifetimes](yumes-agentic.md)

## Scope

The library provides execution primitives, not a complete enterprise agent platform. The host owns identity, authorization, secrets, persistence and business validation. Persistent MAF sessions, context retrieval and durable workflows are future work.
