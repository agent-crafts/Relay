# Relay.Agentic — Technical tutorial

Relay.Agentic is a .NET 10 agent runtime built on Microsoft Agent Framework (MAF) and Microsoft.Extensions.AI. The contracts are independent of the Relay application and framework implementation packages.

## Architecture

```mermaid
flowchart TD
    Host[Consumer application] --> Contracts[Relay.Agentic.Abstractions]
    Host --> Runtime[Relay.Agentic]
    Runtime --> Contracts
    Runtime --> MAF[Microsoft Agent Framework]
    Runtime --> MEAI[Microsoft.Extensions.AI]
    Runtime --> MCP[MCP SDK]
```

## Core contracts

| Contract | Responsibility |
| --- | --- |
| AgentDefinition | Name, instructions, optional model and temperature |
| IAgentRunner | Asynchronous agent execution |
| AgentRunRequest | Agent definition, input, optional history and tools |
| AgentRunResponse | Text output |
| AgentConversationTurn | Completed user and assistant message pair |

All five contracts use the namespace `Relay.Agentic.Abstractions.Core`.

```mermaid
sequenceDiagram
    participant Host
    participant Runtime as IAgentRunner
    participant MAF as MAF agent
    Host->>Runtime: RunAsync(AgentRunRequest)
    Note over Runtime: Resolve authorized tools and configure model
    Runtime->>MAF: RunAsync(messages)
    MAF-->>Runtime: Response
    Runtime-->>Host: AgentRunResponse
```

The runtime creates a fresh agent per run. The host supplies conversation history; the non-generic response exposes text, while the generic response exposes typed output. The response name distinguishes Relay contracts from MAF's AgentResponse.

Tools, middleware and MCP contracts have been relocated into their dedicated folders; individual contract reviews remain pending. No execution or authorization behavior is intentionally changed by the Core reorganization.

See [getting started](getting-started.md) for usage and [the foundation guide](../../docs/agentic-foundation.md) for implementation details.

## Structured output

`RunAsync<T>` uses MAF's native generic execution and maps its Result to `AgentRunResponse<T>.Output`. Both overloads share validation, history, tool resolution, middleware, cancellation and cleanup. A compatible model is required; failures propagate without manual text fallback. Consumers remain responsible for business validation.

## Abstractions folder layout

The physical layout is now Core, Tools, Middleware and Mcp (with Authentication). Existing public namespaces and type names are preserved until the individual contract review is approved.

## Tool contracts

`ToolDefinition` is the common base; `FunctionDefinition` describes a delegate-backed function. `IFunctionProvider` supplies its definition and `IToolSchemaProvider<FunctionDefinition>` exposes its input schema.

Schema generation uses `IToolSchemaProvider<TDefinition>` constrained to `ToolDefinition`. The registered implementation handles `FunctionDefinition` only; MCP schemas remain part of discovery.

Middleware contracts reside in `Relay.Agentic.Abstractions.Middleware`. The invocation context contains the tool name, arguments and run-abort callback; it does not carry the agent name.
