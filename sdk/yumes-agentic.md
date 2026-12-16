# YuMes.Agentic — Technical guide

YuMes.Agentic is a .NET 10 agent runtime built on Microsoft Agent Framework (MAF) and Microsoft.Extensions.AI. The contracts are independent of the YuMes application and framework implementation packages.

## Design principles

- Keep host applications independent of the underlying agent framework through public contracts.
- Separate execution from host-owned identity, persistence and authorization.
- Use MAF execution and Microsoft.Extensions.AI rather than reimplementing the agent loop.
- Scope tool policies and remote resources to execution; keep startup configuration fixed.

## Package architecture

The SDK ships as one NuGet package containing YuMes.Agentic.dll and YuMes.Agentic.Abstractions.dll. The projects remain separate for dependency direction and contract isolation. Abstractions is not a separately required NuGet dependency. The runtime's concrete implementation types are internal; this is API encapsulation, not protection against decompilation.

## Architecture

```mermaid
flowchart TD
    Host[Consumer application] --> Contracts[YuMes.Agentic.Abstractions]
    Host --> Runtime[YuMes.Agentic]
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

All five contracts use the namespace `YuMes.Agentic.Abstractions.Core`.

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

The runtime creates a fresh agent per run. The host supplies conversation history; the non-generic response exposes text, while the generic response exposes typed output. The response name distinguishes YuMes contracts from MAF's AgentResponse.

Tools, middleware and MCP contracts are organized in dedicated folders. The runtime uses MAF for agent execution and adapts YuMes tool definitions and middleware to framework types.

See [getting started](getting-started.md) for usage and [the foundation guide](../docs/agentic-foundation.md) for implementation details.

## Execution lifecycle

The host constructs a request and calls the scoped runner. The runner creates a separate async execution scope, validates the request, resolves tools, configures the model and adapts tool middleware to MAF. It supplies conversation messages to a fresh agent, maps the completed response to YuMes contracts and disposes execution resources. Cancellation and deadlines are cooperative; they do not roll back external tool side effects.

## Model provider architecture

UseOpenAI registers the internal chat client factory. The host configures a default model and credentials; AgentDefinition can supply a model override. Provider-specific client construction stays behind the runtime boundary. The public configuration surface currently supports OpenAI, not arbitrary provider plugins.

## Structured output

`RunAsync<T>` uses MAF's native generic execution and maps its Result to `AgentRunResponse<T>.Output`. Both overloads share validation, history, tool resolution, middleware, cancellation and cleanup. A compatible model is required; failures propagate without manual text fallback. Consumers remain responsible for business validation.

## Abstractions folder layout

The physical layout is now Core, Tools, Middleware and Mcp (with Authentication). Public configuration extensions remain in YuMes.Agentic; internal MCP namespaces follow their folders.

## Tool contracts

`ToolDefinition` is the common base; `FunctionDefinition` describes a delegate-backed function. `IFunctionProvider` supplies its definition and `IToolSchemaProvider<FunctionDefinition>` exposes its input schema.

Schema generation uses `IToolSchemaProvider<TDefinition>` constrained to `ToolDefinition`. The registered implementation handles `FunctionDefinition` only; MCP schemas remain part of discovery.

Middleware contracts reside in `YuMes.Agentic.Abstractions.Middleware`. The invocation context contains the run request, tool name, arguments and run-abort callback; it does not carry the agent name.

## Middleware and execution policy

Tool middleware adapts host policies to the MAF tool invocation pipeline. A middleware can invoke the continuation at most once or short-circuit it. The invocation budget counts attempts rather than tokens; a positive per-run override replaces the configured default and can enable enforcement without global configuration. The default run deadline is two minutes. Lifecycle logging is opt-in and is not a full telemetry or evaluation system.

## Dependency injection and resource ownership

| Service | Lifetime | Responsibility |
| --- | --- | --- |
| AgentOptions | Singleton | Startup configuration |
| IChatClientFactory | Singleton | OpenAI client creation |
| IAgentRunner | Scoped | Run entry point; creates an independent async scope per execution |
| ToolFactory and IToolFactory implementations | Scoped | Tool validation and resolution |
| IToolSchemaProvider<FunctionDefinition> | Scoped | Function schema generation |
| IToolMiddleware implementations | Scoped | Per-run invocation policies |
| ToolInvocationBudgetOptions | Singleton, when configured | Default attempt limit |
| McpClientFactory | Singleton | Shared anonymous HTTP client; authenticated client creation |
| McpAuthenticationStrategyFactory and keyed strategies | Singleton | Stateless credential-type dispatch |
| McpClientScope | Scoped | Sequential remote client reuse and async disposal |
| IMcpToolDiscovery | Scoped | Independent discovery client disposed after discovery |

The runner resolves tools and middleware inside its own async scope. Host-scoped services are not automatically shared with that scope. Credential providers must therefore resolve authorization and identity explicitly and must not depend on implicit sharing of caller scope state. The singleton client factory does not capture the scoped credential provider. Authenticated requests receive credentials through a request handler; anonymous HTTP transport is shared. MCP client caching is sequential, not thread-safe.

Static review identifies no direct singleton-to-scoped dependency in these registrations. This is not a concurrency or resource-leak certification. Configure options at startup only; repeated provider registration preserves the first factory, while repeated budget configuration updates its default.

## MCP security boundaries

MCP endpoints are restricted to public HTTPS on port 443, with address validation and redirects, proxies and cookies disabled. These controls do not establish trust in a remote server. The host must authorize tools, protect credentials, restrict arguments and decide which servers are trusted. Authentication strategy selection uses keyed DI based on credential type. Discovery uses a separate client; run-scoped clients are reused by endpoint and credential reference and disposed at run completion.

## Host integration and extensibility

Public extension points include delegate-backed functions, tool middleware and MCP credential providers. The host is responsible for authenticating users, resolving credentials securely, validating outputs and maintaining conversation state. Internal provider and tool factory strategies are implementation details, not supported consumer extension points.

## Design trade-offs and current limitations

| Decision | Benefit | Trade-off |
| --- | --- | --- |
| Single package, two assemblies | Simple installation and separate contracts | Packaging must explicitly include both assemblies |
| Fresh agent per run | Explicit execution ownership | Host must supply history; no persistent MAF session |
| Separate execution scope | Isolated policies and resource disposal | Caller-scoped state is not implicitly shared |
| Completed response API | Simple text and typed output contracts | No public streaming event API |
| Restricted MCP transport | Reduced outbound network exposure | Private and local endpoints are not supported |

Context retrieval, durable workflows, evaluation and a reusable UI protocol are not provided by the current SDK API. These are potential future capabilities, not release commitments.

## Verification boundaries

Package CI checks archive contents, exported runtime types and a clean consumer DI smoke test. These checks do not certify every public signature, live model execution, concurrency safety or production readiness. See the [getting started guide](getting-started.md) for consumer integration.
