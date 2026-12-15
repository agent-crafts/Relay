# Changelog

All notable changes to the YuMes.Agentic SDK (formerly Relay.Agentic) are documented here. 

## [0.1.0-preview.2] — Unreleased

- Distribute both SDK assemblies in one Relay.Agentic package; no separate abstractions package dependency.
- Validate runtime exported types and clean consumer DI registration in packaging CI.
- Preserve namespaces and internal runtime implementation.

## [0.1.0-preview.1]

### Added

- Framework-independent agent, tool, middleware and MCP contracts in `Relay.Agentic.Abstractions`.
- Agent execution with Microsoft Agent Framework and Microsoft.Extensions.AI, including text and typed structured responses and host-supplied conversation history.
- OpenAI configuration and dependency injection integration.
- Delegate-backed function tools and schema generation.
- MCP tool discovery and authorized execution with Bearer, Basic and API key authentication.
- Scoped tool middleware, cooperative deadlines, invocation budgets and optional runtime lifecycle logging.
- NuGet packaging metadata, MIT license, Relay icon, README and symbol packages for both SDK packages.

### Compatibility and limitations

- Requires .NET 10.
- Preview APIs may change before 1.0.
- Hosts own identity, authorization, secrets, persistence and business validation.
- Persistent MAF sessions, context retrieval and durable workflows are not included.
