# Relay.Agentic

A reusable .NET 10 agent execution library built on Microsoft Agent Framework (MAF), Microsoft.Extensions.AI and the MCP SDK. It is independent of the Relay application.

## Package

`Relay.Agentic` includes the runtime and framework-independent contracts in two assemblies. Concrete runtime types are internal.

## Capabilities

- Text and typed structured agent responses
- Host-supplied conversation history
- Delegate-backed function tools and schema generation
- MCP tool discovery and authorized execution
- Bearer, Basic and API key MCP authentication
- Scoped tool middleware, cooperative deadlines and invocation budgets
- Optional runtime lifecycle logging

## Installation and usage

Requires .NET 10 and an OpenAI API key and model identifier. Starting with preview.2, install only `Relay.Agentic` after the version is published:

```sh
dotnet add package Relay.Agentic --version 0.1.0-preview.2
```

See the [getting started guide](getting-started.md) for local packaging.

Start with AddAgenticAI and UseOpenAI, resolve IAgentRunner from a service scope, and call RunAsync with an AgentRunRequest.

- [Getting started: installation, configuration and examples](getting-started.md)
- [Technical tutorial: architecture, contracts and lifetimes](relay-agentic.md)

## Scope

The library provides execution primitives, not a complete enterprise agent platform. The host owns identity, authorization, secrets, persistence and business validation. Persistent MAF sessions, context retrieval and durable workflows are future work.
