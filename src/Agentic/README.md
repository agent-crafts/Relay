# Relay.Agentic

A reusable .NET 10 agent execution library built on Microsoft Agent Framework (MAF), Microsoft.Extensions.AI and the MCP SDK. It is independent of the Relay application.

## Packages

| Package | Purpose |
| --- | --- |
| Relay.Agentic.Abstractions | Framework-independent agent, tool, middleware and MCP contracts |
| Relay.Agentic | Runtime, OpenAI configuration, tool execution, MCP integration and dependency injection |

## Capabilities

- Text and typed structured agent responses
- Host-supplied conversation history
- Delegate-backed function tools and schema generation
- MCP tool discovery and authorized execution
- Bearer, Basic and API key MCP authentication
- Scoped tool middleware, cooperative deadlines and invocation budgets
- Optional runtime lifecycle logging

## Installation and usage

Requires .NET 10 and an OpenAI API key and model identifier. Public NuGet publication has not been established. Use project references or follow the local packaging instructions in the [getting started guide](getting-started.md).

Start with AddAgenticAI and UseOpenAI, resolve IAgentRunner from a service scope, and call RunAsync with an AgentRunRequest.

- [Getting started: installation, configuration and examples](getting-started.md)
- [Technical tutorial: architecture, contracts and lifetimes](relay-agentic.md)

## Scope

The library provides execution primitives, not a complete enterprise agent platform. The host owns identity, authorization, secrets, persistence and business validation. Persistent MAF sessions, context retrieval and durable workflows are future work.
