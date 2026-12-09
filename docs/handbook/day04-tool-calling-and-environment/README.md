# Day 4 — Tool Calling And Environment

[Progress outline](../outline.md) · [Handbook index](../README.md) · [Lab](Lab.md)

## Summary

Tools enable agents to interact with external systems, access information, and perform actions beyond reasoning.

## Business Story

Imagine asking Atlas to analyze GitHub issue #11. Without an authorized connection, it must rely on information an engineer supplies. With a controlled read tool, it could gather evidence itself. Giving it that ability also creates a new responsibility: deciding what it may access.

## Purpose of the Day

Begin with the environment and tool anatomy, then follow a tool request through discovery, selection, validation and execution. Native C# functions and MCP illustrate different integration boundaries.

![NOTE: Version awareness: Verify the MCP protocol revision and SDK compatibility before adopting wire-level examples.](images/callouts/01-note.svg)

![TIP: Integration strategy: Start with an authorized read-only business capability and verify actual tool results before expanding scope.](images/callouts/02-tip.svg)

## Contents

- [Part 1 — Tool calling and environment](#part-1--tool-calling-and-environment)
  - [Agent environment](#agent-environment)
  - [Tool anatomy](#tool-anatomy)
  - [Tool classification](#tool-classification)
  - [Tool calling versus tool execution](#tool-calling-versus-tool-execution)
  - [Tool calling lifecycle](#tool-calling-lifecycle)
  - [Tool discovery](#tool-discovery)
  - [Tool selection](#tool-selection)
- [Part 2 — Tool contracts and structured arguments](#part-2--tool-contracts-and-structured-arguments)
  - [Tool contract and JSON Schema](#tool-contract-and-json-schema)
  - [Structured arguments and validation](#structured-arguments-and-validation)
  - [Tool results and structured output](#tool-results-and-structured-output)
- [Part 3 — Tool execution and middleware](#part-3--tool-execution-and-middleware)
  - [Execution host and invocation pipeline](#execution-host-and-invocation-pipeline)
  - [Middleware and cross-cutting concerns](#middleware-and-cross-cutting-concerns)
  - [Short-circuiting and execution limits](#short-circuiting-and-execution-limits)
  - [Tool execution context](#tool-execution-context)
  - [Automatic versus manual invocation](#automatic-versus-manual-invocation)
- [Part 4 — Native functions](#part-4--native-functions)
  - [Native function anatomy](#native-function-anatomy)
- [Part 5 — Model Context Protocol (MCP)](#part-5--model-context-protocol-mcp)
  - [What is MCP](#what-is-mcp)
  - [Host client and server](#host-client-and-server)
  - [Data layer and transport layer](#data-layer-and-transport-layer)
  - [MCP primitives](#mcp-primitives)
  - [Lifecycle and capability negotiation](#lifecycle-and-capability-negotiation)
  - [MCP discovery and authorization](#mcp-discovery-and-authorization)
  - [End-to-end MCP execution](#end-to-end-mcp-execution)
  - [MCP transports](#mcp-transports)
  - [Native functions MCP and REST](#native-functions-mcp-and-rest)
- [Part 6 — Relay architecture](#part-6--relay-architecture)
- [Scenario-based architecture review](#scenario-based-architecture-review)
- [Key takeaways](#key-takeaways)
- [Further reading and practice](#further-reading-and-practice)

## Part 1 — Tool calling and environment

### Agent environment

**Concept:** The systems and information an agent can observe or act on.

**Why:** An agent needs real evidence to make useful decisions.

**How it works:** The agent uses tools to interact with its environment and receives results.
```mermaid
flowchart LR
 A[Agent] --> T[Tools]
 T --> E[Environment]
 E -->|Evidence| A
```


**Relay example:** Relay agents can read configured engineering team information through a native tool and access permitted public MCP tools. GitHub issue access is a future authenticated integration.

**Source reference:** [ListEngineeringAgentsTool.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [McpToolDiscovery.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs)

### Tool anatomy

**Concept:** A tool is a capability with a name, description, inputs, implementation and result.

**Why:** The model needs to understand what a capability does without knowing its internal code.

**How it works:** The description guides selection; the input contract guides arguments; the implementation performs the work.

| Element | Relay example |
|---|---|
| Name | list_engineering_agents |
| Description | Lists configured agents |
| Input | No business arguments |
| Result | Agent IDs, names, roles and configuration status |

**Relay example:** The team-list tool retrieves existing application data. It does not report workload availability.

**Source reference:** [ListEngineeringAgentsTool.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs)

### Tool classification

**Concept:** Tools can read information, change state or perform computation. Some actions have high impact.

**Why:** Different capabilities require different levels of control.

**How it works:** Reading an issue is different from merging a PR. Even reads may expose sensitive information or untrusted content.

**Relay example:** The team-list tool is read-only. Imported MCP tools must be reviewed before enabling them; administrative catalog actions are not agent tools.

**Source reference:** [ListEngineeringAgentsTool.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [McpCatalogHandler.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Mcp/McpCatalogHandler.cs)

### Tool calling versus tool execution

**Concept:** Calling is the model requesting a capability; execution is trusted software actually performing it.

**Why:** A model request is not proof of permission or success.

**How it works:** The model proposes, the runtime checks and executes, and the result returns to the model.
```mermaid
flowchart LR
 M[Model request] --> R[Runtime checks]
 R --> T[Tool execution]
 T --> O[Actual result]
```


**Relay example:** MAF manages function invocation while Relay controls which tools are available and authorized.

**Source reference:** [AgentRuntime.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs) · [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs)

### Tool calling lifecycle

**Concept:** The interaction loop between the user, agent runtime, model (LLM) and tools. The model decides what information or action it needs; the runtime controls execution; the tool performs the operation.

**Why:** The model may need external evidence before answering, and one tool result may lead to another tool call.

**How it works:**

1. The user sends a request to the agent runtime.
2. The runtime sends the request, context and authorized tool definitions to the model.
3. The model decides whether to answer directly or request a tool with structured arguments.
4. The runtime checks the requested call against its authorization and execution limits, then invokes the tool if allowed.
5. The tool returns its result to the runtime, which passes it back to the model.
6. The model evaluates the result and may request another tool. When ready, it generates the final answer, which the runtime delivers to the user.

```mermaid
sequenceDiagram
    participant U as User
    participant R as Agent Runtime
    participant M as Model (LLM)
    participant T as Tool

    U->>R: Send request
    R->>M: Request, context and authorized tools
    loop While the model requests tools
        M->>R: Tool call with arguments
        R->>R: Check authorization and execution limits
        R->>T: Execute permitted tool
        T-->>R: Tool result
        R->>M: Return tool result
    end
    M-->>R: Final answer
    R-->>U: Deliver response
```

The diagram shows the successful path. The model can answer without calling any tool. Denied calls must not reach the tool, and the runtime stops execution when its limits are exhausted.

**Relay example:** An engineer asks Atlas to list configured engineering agents. The model selects `list_engineering_agents` from the authorized tools. Relay checks permission and execution limits, and the native tool retrieves the configured agents. MAF manages the interaction loop, returning the tool result to the model so it can generate an evidence-based team summary. This is an illustrative trace, not a recorded execution.

**Key principle:** The model decides, the runtime controls, the tool executes, and the model interprets the result.

**Source reference:** [ListEngineeringAgentsTool.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [AgentRuntime.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs)


### Tool discovery

**Concept:** Finding available capabilities and their descriptions.

**Why:** Agents cannot select capabilities they do not know about.

**How it works:** Discovery can be static, dynamic or semantic. Discovery identifies candidates; authorization decides access.
```mermaid
flowchart LR
 N[Native tools] --> C[Tool catalog]
 M[MCP server] --> C
 C --> P[Permission filter]
 P --> A[Agent]
```


**Relay example:** Relay discovers native and public MCP tools and registers selected capabilities. Semantic ranking is not implemented.

**Source reference:** [McpCatalogHandler.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Mcp/McpCatalogHandler.cs) · [McpToolDiscovery.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs) · [AuthorizedToolProvider.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/AuthorizedToolProvider.cs)

### Tool selection

**Concept:** Choosing a suitable capability for the task.

**Why:** Giving an agent every available tool increases ambiguity and risk.

**How it works:** Selection may be model-driven, rule-driven or hybrid. Relay uses a hybrid approach: the application filters and the model chooses.
```mermaid
flowchart LR
 C[Catalog] --> P[Allowed tools]
 P --> M[Model chooses]
 M --> V[Runtime recheck]
```


**Relay example:** An agent only receives tools allowed by its assignments and the user's role.

**Source reference:** [AuthorizedToolProvider.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/AuthorizedToolProvider.cs) · [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs)

## Part 2 — Tool contracts and structured arguments

### Tool contract and JSON Schema

**Concept:** A contract describes how a tool is used. JSON Schema describes the structure of its inputs.

**Why:** Clear contracts help models produce suitable arguments and help applications validate them.

**How it works:** For an illustrative issue-reading tool, the inputs could be repository name and an integer issue number. Schema describes shape, not permission or factual correctness.

**Relay example:** Relay stores tool input schemas and displays them in the Tool Profile Schema tab. Native schemas are generated; MCP schemas come from the server. Stored and live schemas may differ.

**Source reference:** [ListEngineeringAgentsTool.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [McpToolDiscovery.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs)

### Structured arguments and validation

**Concept:** Structured arguments are named values supplied to a tool; binding maps them to the implementation's inputs.

**Why:** A well-formed request can still be invalid or unauthorized.

**How it works:** Check three distinct concerns: structure (correct types), meaning (valid business values), and authorization (allowed operation).
```mermaid
flowchart LR
 A[Arguments] --> S[Structure]
 S --> B[Business meaning]
 B --> P[Permission]
 P --> T[Execution]
```


**Relay example:** The team-list tool has no business arguments. MCP tools use server-provided schemas. Relay also checks permissions independently; the diagram is a conceptual validation model, not a claim that every validation stage is implemented.

**Source reference:** [ListEngineeringAgentsTool.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs) · [AuthorizedToolProvider.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/AuthorizedToolProvider.cs)

### Tool results and structured output

**Concept:** Tool results report execution outcomes; structured output is a machine-readable model response.

**Why:** A generated response must not be confused with external evidence.

**How it works:** A tool may return data or an error. The model can use that evidence to produce a structured answer. Invalid arguments may need correction; denied access must stop; uncertain writes must be reconciled before retry.

**Relay example:** The native team-list tool returns typed records. Relay does not require every tool to use a single result envelope.

**Source reference:** [ListEngineeringAgentsTool.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs)

## Part 3 — Tool execution and middleware

### Execution host and invocation pipeline

**Concept:** The execution host runs tools; the pipeline organizes the checks and work around invocation.

**Why:** Central controls make behavior consistent across native and remote capabilities.

**How it works:** A conceptual pipeline checks permission and execution limits before invoking a tool, then handles its outcome.
```mermaid
flowchart TD
 A[Tool request] --> B[Runtime checks]
 B --> C{Allowed?}
 C -->|Yes| D[Execute tool]
 C -->|No| E[Stop]
 D --> F[Return result]
```


**Relay example:** Relay uses an authorization wrapper around functions and a run budget. It does not implement a general-purpose middleware engine.

**Source reference:** [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs) · [AgentRuntime.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs)

### Middleware and cross-cutting concerns

**Concept:** Middleware intercepts an operation before, after or instead of execution.

**Why:** Authorization, logging, timeouts and error handling should not be duplicated in every tool.

**How it works:** Pre-execution checks can prevent work; post-execution processing can classify results and record evidence. These are general patterns, not all current Relay features.

**Relay example:** Relay's function wrapper checks authorization before forwarding a call. Advanced execution history and observability are outside this scope.

**Source reference:** [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs)

### Short-circuiting and execution limits

**Concept:** Short-circuiting stops an operation when a required condition is not met.

**Why:** Agents must not continue indefinitely or execute denied actions.

**How it works:** If permission is denied or a budget is exhausted, stop before the underlying tool runs. Cancellation is cooperative and does not guarantee remote work stops.

**Relay example:** Relay uses a two-minute run deadline and a ten-call budget; the eleventh attempted call cancels the run.

**Source reference:** [AgentRuntime.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs) · [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs)

### Tool execution context

**Concept:** Trusted information about who is acting and under which rules.

**Why:** The model must not grant itself privileges through its arguments.

**How it works:** Business arguments come from the model; identity, permissions and execution limits come from the host.

**Relay example:** Relay uses the authenticated user and selected agent to check access, then rechecks authorization before invocation.

**Source reference:** [AuthorizedToolProvider.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/AuthorizedToolProvider.cs) · [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs)

### Automatic versus manual invocation

**Concept:** Automatic invocation delegates the function-call loop to a framework; manual invocation manages it in application code.

**Why:** Framework reuse reduces unnecessary infrastructure, while custom control may be useful for specialized cases.

**How it works:** MAF can execute registered functions and return results to the model. Application policies remain the application's responsibility.

**Relay example:** Relay uses MAF for agent execution and Microsoft.Extensions.AI for function abstractions, rather than building a custom model invocation loop.

**Source reference:** [AgentRuntime.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs) · [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs)

## Part 4 — Native functions

### Native function anatomy

**Concept:** A native function is application code exposed as an AI capability.

**Why:** Existing business logic can become an agent tool without creating a separate remote service.

**How it works:** Microsoft.Extensions.AI adapts a method or delegate into an AIFunction; MAF uses it during agent execution.
```mermaid
flowchart LR
 B[Business method] --> F[AI function]
 F --> A[MAF agent]
 A -->|Invoke| F
```


**Relay example:** ListEngineeringAgentsTool exposes an existing application query as a native tool. Creating a function, invoking it directly and invoking it through a model are different operations; the Lab explores these separately.

**Source reference:** [ListEngineeringAgentsTool.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs) · [AgentRuntime.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs)

## Part 5 — Model Context Protocol (MCP)

### What is MCP

**Concept:** An open protocol for connecting AI applications to external tools, resources and prompts.

**Why:** A standard integration boundary reduces the need for a different AI-facing contract for each provider.

**How it works:** The host communicates with servers through MCP clients. MCP is not a model, agent runtime or authorization engine.
```mermaid
flowchart LR
 A[AI application] --> C[MCP client]
 C --> S[MCP server]
 S --> E[External system]
```


**Relay example:** Relay integrates public MCP tools alongside native functions. Authenticated GitHub and Jira integrations are future possibilities, not current capabilities.

**Source reference:** [McpToolDiscovery.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs) · [McpClientFactory.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpClientFactory.cs)

### Host client and server

**Concept:** The host manages the AI application, the client communicates, and the server exposes capabilities.

**Why:** Separating responsibilities keeps protocol details away from the model.

**How it works:** The host controls exposure; the client exchanges protocol messages; the server executes or delegates operations.

**Relay example:** Relay is the host. It manages a client per endpoint per run and disposes clients when the run ends.

**Source reference:** [McpClientScope.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpClientScope.cs) · [AgentRuntime.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs)

### Data layer and transport layer

**Concept:** The data layer defines messages and operations; the transport delivers them.

**Why:** The same concepts can be communicated through different supported transports.

**How it works:** JSON-RPC represents requests, responses, errors and notifications. A request ID correlates a response; it does not make a write safe to retry.

**Relay example:** Relay uses the MCP SDK for protocol communication rather than implementing JSON-RPC itself.

**Source reference:** [McpToolDiscovery.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs) · [McpClientFactory.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpClientFactory.cs)

### MCP primitives

**Concept:** Tools execute operations, resources provide addressable information, and prompts provide reusable interaction templates.

**Why:** Not every external capability needs to be an executable tool.

**How it works:** | Primitive | Purpose | Example |
|---|---|---|
| Tools | Perform an operation | Read an issue |
| Resources | Supply context | Architecture guidelines |
| Prompts | Prepare messages | Architecture review template |

These examples are conceptual; typical control patterns are not mandatory.

**Relay example:** Relay currently integrates tools only, not MCP resources or prompts.

**Source reference:** [McpToolDiscovery.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs)

### Lifecycle and capability negotiation

**Concept:** The client and server establish compatible communication and supported features.

**Why:** A capability must be supported before it can be used.

**How it works:** In the initialization-based protocol lifecycle, connect and negotiate, discover capabilities, invoke a tool, then release resources. Exact lifecycle details depend on protocol revision.
```mermaid
flowchart LR
 C[Connect] --> N[Negotiate]
 N --> D[Discover]
 D --> I[Invoke]
 I --> X[Release]
```


**Relay example:** Relay delegates protocol lifecycle to the SDK. Capability, availability, permission and approval remain distinct.

**Source reference:** [McpClientFactory.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpClientFactory.cs) · [McpClientScope.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpClientScope.cs)

### MCP discovery and authorization

**Concept:** Discovery retrieves available tools; authorization determines which can be used.

**Why:** A server advertising a tool does not grant an agent permission to execute it.

**How it works:** The owner selects tools, enables them and assigns access before runtime exposure.
```mermaid
flowchart TD
 A[Discover server tools] --> B[Import selected tools]
 B --> C[Enable and assign access]
 C --> D[Expose allowed tools]
 D --> E[Recheck before execution]
```


**Relay example:** Imported tools start disabled. Relay checks agent assignment, user role, tool and server status. Automatic schema synchronization is not implemented.

**Source reference:** [McpCatalogHandler.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Mcp/McpCatalogHandler.cs) · [AuthorizedToolProvider.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/AuthorizedToolProvider.cs) · [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs)

### End-to-end MCP execution

**Concept:** A model tool request becomes an MCP operation through the trusted host.

**Why:** Model tool calling and remote protocol invocation are separate boundaries.

**How it works:** The model proposes a call; the host checks it; the client invokes the server; the result returns to the model.
```mermaid
sequenceDiagram
 participant M as Model
 participant H as Relay host
 participant S as MCP server
 M->>H: Tool request
 H->>H: Check policy and budget
 H->>S: tools/call via client
 S-->>H: Result or error
 H-->>M: Tool result
```


**Relay example:** Relay resolves authorized MCP tools using live discovery and uses MAF to invoke them. This is a conceptual trace, not recorded live evidence.

**Source reference:** [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs) · [AgentRuntime.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs)

### MCP transports

**Concept:** Transports define how client and server messages travel.

**Why:** Deployment and security requirements influence the choice.

**How it works:** | Transport | Typical use |
|---|---|
| stdio | Local process communication |
| Streamable HTTP | HTTP-based local or remote service |
| Legacy HTTP+SSE | Compatibility with older implementations |

**Relay example:** Relay supports anonymous Streamable HTTP over public HTTPS with outbound network restrictions. STDIO, private networks and authenticated MCP are not supported in this scope.

**Source reference:** [McpClientFactory.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpClientFactory.cs)

### Native functions MCP and REST

**Concept:** Native functions expose host code, MCP standardizes AI-facing capabilities, and REST provides general-purpose HTTP APIs.

**Why:** Choose the simplest integration that satisfies the business need.

**How it works:** | Approach | Best fit |
|---|---|
| Native | Existing internal business logic |
| MCP | Discoverable external capabilities |
| REST | Direct provider-specific integration |

An MCP server can itself call a REST API.

**Relay example:** Relay uses native functions for internal team information and MCP for public remote capabilities.

**Source reference:** [ListEngineeringAgentsTool.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [McpToolDiscovery.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs)

## Part 6 — Relay architecture

**Concept:** Keep business capabilities, application policies and framework integration separate.

**Why:** Relay can evolve its integrations without coupling every business use case to an external SDK.

**How it works:** The application selects authorized capabilities; the Agentic runtime adapts them for MAF and MCP.

```mermaid
flowchart TD
 U[Relay Studio] --> A[Application and permissions]
 A --> R[Agentic runtime / MAF]
 R --> N[Native functions]
 R --> M[MCP client]
 N --> D[Internal systems]
 M --> E[External servers]
```

**Relay example:** Atlas can use the native team-list tool and permitted public MCP tools. The target of reading GitHub issue #11 through authenticated access remains future work.

**Source references:** [AuthorizedToolProvider.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/AuthorizedToolProvider.cs) · [AgentRuntime.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs) · [ToolResolver.cs](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs)

## Scenario-based architecture review

| Scenario | Decision |
|---|---|
| A server advertises read and delete tools, but Atlas is read-only | Expose permitted reads and recheck each invocation |
| Relay needs a local calculation and reusable external access | Prefer native for local logic; evaluate MCP or REST for external access |
| Authorization is unavailable | Fail closed; do not execute the operation |

## Key takeaways

- The model requests; trusted software executes.
- Discovery, selection and authorization are different responsibilities.
- Schemas describe inputs, not permissions or successful outcomes.
- MAF manages agent execution; MCP standardizes external capability communication.
- Use the simplest appropriate integration and verify actual outcomes.

## Further reading and practice

- [Practical Lab and technical examples](Lab.md)
- [MCP architecture](https://modelcontextprotocol.io/docs/learn/architecture)
- [MCP specification](https://modelcontextprotocol.io/specification/)
- [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)
