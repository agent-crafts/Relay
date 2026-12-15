# Changelog

All notable changes to the Relay.Agentic SDK packages are documented here. Both packages share a Semantic Versioning release version.

## [0.1.0-preview.1] — Unreleased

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
- Public NuGet publication is pending.
