# YuMes

**A human-supervised agentic engineering platform built with C# and .NET.**

YuMes aims to turn engineering goals into verifiable outcomes through a team of specialized AI agents. Rather than relying on an external assistant to manually coordinate engineering tasks, YuMes is designed to enable its own agents to reason, collaborate, interact with engineering tools, and execute bounded workflows under human supervision.

## Vision

- Accept engineering goals and requirements.
- Coordinate specialized agents with distinct responsibilities.
- Interact with repositories, issues, files, APIs, and CI systems through authorized tools.
- Verify outcomes using deterministic checks and independent review.
- Preserve human control over sensitive actions, permissions, and final approvals.

Agent Studio configures agents and their versions. Office and Team Directory represent the operational engineering team. Configuration and operational execution remain distinct.

## Reusable agent SDK: YuMes.Agentic

[YuMes.Agentic](sdk/README.md) is a reusable .NET 10 SDK built on Microsoft Agent Framework (MAF), Microsoft.Extensions.AI and the Model Context Protocol (MCP). It provides framework-independent contracts so external .NET applications can execute agents without depending on the YuMes web application.

The current SDK supports:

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

It currently exposes OpenAI provider configuration through dependency injection. The SDK ships as one `YuMes.Agentic` NuGet package containing runtime and abstractions assemblies. **Version 0.1.0-preview.3 is documented as unreleased**; the installation instructions do not imply public availability.

The SDK is an execution foundation, not an end-to-end platform. Host applications remain responsible for identity, authorization, secrets, persistent conversation storage and business validation. Public SDK APIs do not currently expose persistent sessions, streaming responses, retrieval or durable workflows.

**SDK documentation:** [Overview and quick start](sdk/README.md) · [Getting started](sdk/getting-started.md) · [Technical guide](sdk/yumes-agentic.md) · [Console sample](samples/YuMes.Agentic.Console/) · [Changelog](sdk/CHANGELOG.md)

## Target architecture

YuMes uses .NET 10, ASP.NET Core MVC, PostgreSQL, Microsoft Agent Framework and Microsoft.Extensions.AI. Its reusable agent runtime separates application-facing contracts from framework and provider implementation details.

The following diagram describes the **target architecture**, not a claim that all capabilities already exist.

![YuMes target architecture showing human oversight, orchestration, specialized agents, runtime, and tool integration](docs/images/agentic/yumes-target-architecture.svg)

### Component interaction chart

```mermaid
flowchart TD
    H[Human: goals and approvals] --> O[YuMes Orchestrator]
    O --> A[Atlas: Architect]
    O --> F[Forge: Developer]
    O --> S[Sentinel: Reviewer]
    A --> R[YuMes.Agentic Runtime]
    F --> R
    S --> R
    R --> T[Tool Integration / MCP]
    R --- M[Sessions and memory]
    R --- V[Evaluation and telemetry]
    R --- P[Guardrails and permissions]
    T --> G[GitHub]
    T --> L[Files]
    T --> C[CI/CD]
    T --> X[APIs]
```

The orchestrator, platform-level tool integrations, persistent memory and governance capabilities in this diagram are planned. **SDK-level tool calling and MCP execution already exist**, but this does not mean autonomous repository operations or end-to-end tool governance are implemented in the YuMes application. Human approvals and least-privilege access must be enforced before sensitive operations are enabled.

## Engineering roadmap

The milestones below describe **YuMes platform integration**, not just the reusable SDK. SDK functionality may be implemented while its platform integration remains incomplete.

| Milestone | Capability | Status |
| --- | --- | --- |
| M1 | Agentic foundation: abstractions, dependency injection, architecture boundaries | Implemented |
| M2 | Agent execution: Microsoft Agent Framework, OpenAI, contextual Playground | Implemented |
| M3 | Integrate SDK tool calling and MCP into authorized platform workflows | Next |
| M4 | Integrate structured outputs with platform-specific deterministic validation | Planned |
| M5 | Agent sessions and execution state | Planned |
| M6 | Agent memory, persistence and retrieval | Planned |
| M7 | Evaluation, observability and error analysis | Planned |
| M8 | Multi-agent orchestration, delegation and handoff | Planned |
| M9 | Governance, permissions, approvals and guardrails | Planned |
| M10 | Integrated engineering workflow | Planned |

The current Playground supports real model execution and temporary conversation history replay. Native persistent sessions, autonomous repository interaction and automated multi-agent orchestration are not yet implemented. Governance is a cross-cutting requirement from the first tool integration, not something deferred until M9.

## First tool-enabled engineering use case

[Issue #11 — Establish continuous integration for YuMes](https://github.com/agent-crafts/YuMes/issues/11) is an engineering requirement used to guide incremental capability development.

The first platform integration target is to enable Atlas to retrieve the issue through an authorized read-only GitHub tool, analyze its actual requirements and produce a grounded architecture proposal. The SDK already provides the primitives for tool definitions and execution; the platform must still supply the connection, permissions, approved tools and orchestration.

Later milestones will enable approved implementation, independent review, deterministic CI verification and human-authorized integration. This section describes the agent-enabled workflow objective, not the current implementation status of issue #11 or its CI pipeline.

## Learning and engineering

YuMes also serves as a practical project for GH-600 (Developing in Agentic AI Systems). Concepts are translated into reusable engineering capabilities rather than relying on repeated manual agent handoffs.

See the [Agentic AI Engineering Handbook](learning-hub/handbook/README.md) for detailed study material, the [21-day progress tracker](learning-hub/handbook/outline.md), and [repository engineering instructions](AGENTS.md) for contribution and validation requirements.

## Development

Use the .NET 10 SDK from the repository root:

```sh
dotnet restore YuMes.slnx
dotnet build YuMes.slnx --no-restore
dotnet test YuMes.slnx --no-build
```

See [PostgreSQL configuration](docs/postgresql.md) for database setup and migrations. Keep credentials outside source control.
