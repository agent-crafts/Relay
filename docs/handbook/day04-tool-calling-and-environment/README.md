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
  - [Agent and Environment Interaction](#agent-and-environment-interaction)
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
- [Part 6 — External systems integration](#part-6--external-systems-integration)
- [Part 7 — Tool security and authorization](#part-7--tool-security-and-authorization)
- [Part 8 — Reliability and error recovery](#part-8--reliability-and-error-recovery)
- [Part 9 — Atlas repository intelligence](#part-9--atlas-repository-intelligence-practical-integration)
- [Part 10 — Integrated verification and mastery](#part-10--integrated-verification-and-mastery)
- [Part 11 — Relay architecture](#part-11--relay-architecture)
- [Scenario-based architecture review](#scenario-based-architecture-review)
- [Key takeaways](#key-takeaways)
- [Further reading and practice](#further-reading-and-practice)

## Part 1 — Tool calling and environment

### Agent and Environment Interaction

**Concept:** An agentic system connects a model's reasoning to the environment through a trusted runtime and executable tools. The model interprets the user's goal and proposes actions, while the runtime manages the interaction and controls which operations can actually be performed.

**Why:** Understanding these boundaries helps distinguish reasoning from execution and explains how an agent obtains real information without giving the model direct access to databases, APIs or external systems.

**How it works:**

<p align="center">
  <img src="images/agent-environment-interaction.svg" alt="Agent and environment interaction architecture" width="440" />
</p>

| Component | Responsibility |
|---|---|
| User | Defines the goal. |
| Model (LLM) | Reasons about the request and decides whether to request a tool or answer. |
| Agent Runtime | Orchestrates the interaction, enforces policies and manages execution. |
| Tools | Provide executable capabilities and return results. |
| Environment | Provides information and receives actions. |

Native tools can also call external systems, and MCP servers can expose internal systems. The diagram illustrates Relay's current integration pattern rather than a universal restriction.

**Relay example:** Atlas receives an engineer's request through Relay Studio. MAF manages the interaction with the model, while Relay controls access to native and public MCP tools. The native team-list tool retrieves internal application data; a permitted MCP tool communicates with a remote server. Results return through the runtime to the model.

> [!IMPORTANT]
> **Key principle:** The model reasons, the runtime controls, and tools connect the agentic system to its environment.

This diagram explains the structure of the system. The [Tool calling lifecycle](#tool-calling-lifecycle) sequence diagram explains how its components interact over time.

### Agent environment

**Concept:** An agent's environment is everything outside its reasoning process that it can observe or interact with. For a software engineering agent, this includes repositories, issue trackers, databases, build systems and people. The model does not automatically have access to these systems. The application must provide interfaces through which the agent can obtain information or request actions.

**Why:** Without access to its environment, an agent can only reason from the information already supplied to it. Connecting it to real systems allows it to base decisions on current evidence and receive feedback about the effects of its actions.

**How it works:**

1. The user provides a goal to the agent.
2. The model identifies information or actions needed to achieve that goal.
3. The runtime uses an authorized tool to interact with the relevant system.
4. The resulting observation is returned to the model, which can revise its answer or request another action.

<p align="center">
  <img src="images/agent-environment-cycle.svg" alt="Agent environment interaction cycle" width="340" />
</p>

The agent requests an action through authorized tools, receives observations from the environment and uses that feedback to decide what to do next. The environment systems shown are illustrative, not a list of all current Relay integrations.

**Relay example:** Atlas can retrieve configured engineering agents from Relay's application data through a native tool. It can also use permitted public MCP capabilities. These are real integration boundaries; merely instructing Atlas to inspect GitHub does not give it authenticated repository access.

> [!IMPORTANT]
> **Key principle:** An environment is the world an agent interacts with; tools are the controlled interfaces into that world.

**Source reference:** [ListEngineeringAgentsTool.cs](../../../src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [McpToolDiscovery.cs](../../../src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs)

### Tool anatomy

**Concept:** A tool is an executable capability that an application makes available to an agent. It has two sides: a description that tells the model what it can do and an implementation that actually performs the operation. The description includes a name, purpose and input requirements; the implementation may query a database, calculate a value or call an external service.

**Why:** The model needs enough information to choose and request the right operation without understanding the internal implementation. The application needs a clear contract so it can interpret the request and control execution.

**How it works:**

1. The application registers a capability with its name, description and input contract.
2. The runtime exposes the permitted definition to the model.
3. The model selects the tool and supplies arguments when needed.
4. The runtime invokes the implementation and returns the actual result.

| Element | Relay example |
|---|---|
| Name | list_engineering_agents |
| Description | Lists configured agents |
| Input | No business arguments |
| Result | Agent IDs, names, roles, descriptions and configuration status |

**Relay example:** Relay exposes list_engineering_agents as a native tool. Its implementation retrieves configured agents and returns their IDs, names, roles, descriptions and configuration status. The description explicitly excludes workload availability, so the model should not infer who is free to take a task.

> [!IMPORTANT]
> **Key principle:** A tool definition describes a capability; its implementation performs it.

**Source reference:** [ListEngineeringAgentsTool.cs](../../../src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs)

### Tool classification

**Concept:** Tool classification groups capabilities according to what they do and the consequences of executing them. A read tool retrieves information, a write tool changes external state, and a computational tool performs a calculation or transformation. High-impact operations are those whose effects may be sensitive, costly or difficult to reverse; they can overlap with the other categories.

**Why:** Different operations require different safeguards. Reading a public document and deploying production code should not receive the same level of access or approval. Even read operations can expose confidential information or introduce untrusted content into model context.

**How it works:**

| Category | Purpose | Illustrative example |
|---|---|---|
| Read-only | Retrieve information | Read an issue |
| Write | Change business state | Update an issue |
| Computational | Calculate or transform | Validate a schema |
| High-impact | Perform a consequential operation | Merge a PR or deploy production |

Classify tools by their actual behavior, not just their names. Use the classification to decide access, approval and verification requirements.

**Relay example:** Relay's team-list tool is read-only. An imported MCP tool may read or modify external state, so an owner must review its behavior before enabling it. Catalog administration is not itself an agent-exposed capability.

> [!IMPORTANT]
> **Key principle:** Classify a tool by its effects and risk, not by its integration technology.

**Source reference:** [ListEngineeringAgentsTool.cs](../../../src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [ImportMcpServerCommand.cs](../../../src/Relay.Application/Tools/Mcp/Commands/ImportMcpServerCommand.cs) · [DiscoverMcpToolsQuery.cs](../../../src/Relay.Application/Tools/Mcp/Queries/DiscoverMcpToolsQuery.cs)

### Tool calling versus tool execution

**Concept:** Tool calling is the model producing a structured request to use a capability. Tool execut…9941 tokens truncated… application code as an AI capability. MCP defines a standard AI-facing protocol for discovering and using external capabilities. REST is a general-purpose HTTP API approach that can be used by applications with or without agents.

**Why:** Choosing the wrong boundary introduces unnecessary complexity. A local calculation does not need a remote server, while a reusable external integration may benefit from standardized discovery. A direct API can be appropriate when precise provider-specific behavior is required.

**How it works:**

| Approach | Best fit | Example |
|---|---|---|
| Native function | Existing internal business logic | List configured agents |
| MCP | Discoverable external capabilities | Connect a compatible tool server |
| REST | Direct provider-specific operations | Retrieve an issue through an API |

These approaches can coexist. A native function or MCP server can call a REST API internally.

**Relay example:** Relay uses native functions for internal engineering information and MCP for public remote capabilities. Authenticated GitHub access remains a future integration decision rather than a completed feature.

> [!IMPORTANT]
> **Key principle:** Choose the simplest boundary that meets the business need; MCP is not mandatory for every tool.

**Source reference:** [ListEngineeringAgentsTool.cs](../../../src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs) · [McpToolDiscovery.cs](../../../src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs)

## Part 6 — External systems integration

**Concept:** Connect agents to external systems through trusted application integrations rather than relying on model knowledge alone.

**Why:** External systems provide current, authoritative context and controlled operations. Integration choices should reflect ownership, security, operational cost and reuse.

**How it works:**

1. **Native functions:** Choose a native function backed by an API client when a narrow provider-specific contract or domain operation needs direct control.
2. **MCP integration:** Choose MCP when standardized discovery and reusable external tool contracts provide value.
3. **Hybrid integration:** Support both approaches within the same runtime without exposing transport details to the model.

| Scenario | Appropriate approach |
|---|---|
| List configured engineering agents | Native function |
| Calculate project cost deterministically | Native function |
| Read GitHub issues | MCP or native REST, depending on requirements |
| Enterprise runtime with internal and external capabilities | Hybrid integration |

Native REST offers direct control over contracts and provider-specific behavior; remote MCP reduces repeated adapter work but adds a protocol and trust boundary. Local MCP additionally requires process or hosting lifecycle management. Neither MCP discovery nor a tool schema grants permission. Keep credentials, resource authorization and execution policies in trusted software.

**Key principle:** The model requests, the runtime controls, and the integration executes. See Part 11 for the concrete Relay architecture.

## Part 7 — Tool security and authorization

Discovery is not authentication, authorization or approval. A server may advertise a capability that an agent must never invoke. Authenticate the external connection, authorize the user and agent at exposure and invocation, validate the target resource and operation, and require human approval for high-impact actions. Approval must bind to the exact operation, resource, revision, identity and expiry where applicable.

| Agent | Proposed GitHub access |
|---|---|
| Atlas | Read authorized issues and repository context |
| Forge | Read and explicitly authorized implementation writes |
| Sentinel | Read and review; no automatic merge |

Use least-privilege credentials, deny by default, and keep secrets outside model context. Treat tool results as untrusted data, not instructions. RBAC controls role-level access; resource and contextual policies refine it. Fail closed when authorization cannot be established; fail open may be appropriate for optional telemetry, not access control.

Relay currently rechecks authorization through AuthorizedFunction, but its callback receives only a cancellation token, not tool arguments. Repository-level policy therefore needs an additional trusted enforcement boundary. The anonymous MCP factory is not authenticated connectivity.

## Part 8 — Reliability and error recovery

| Failure | Recovery |
|---|---|
| Transient read failure (503) | Bounded retry with backoff and jitter |
| Forbidden (403) | Inspect reason; deny on permission failure, handle rate limits separately |
| Throttling (429) | Respect Retry-After within the remaining deadline |
| Invalid arguments or credentials | Correct or stop; no blind retry |
| Timeout after a write | Outcome unknown; reconcile before considering another write |
| Invalid or misleading result | Validate and report failure |

A timeout bounds waiting; cancellation is cooperative and does not prove that a remote operation stopped. Use a shared run budget and bounded per-attempt timeouts. Exponential backoff increases delay between attempts; jitter reduces synchronized retries. Circuit breakers isolate failing dependencies: closed permits calls, open rejects locally, half-open permits limited probes. Choose the scope by failure domain.

Idempotency prevents repeated intended effects; reconciliation determines actual state after ambiguity. For a timed-out create-PR operation, search the authorized repository and head/base branches, return an existing matching PR, and stop with an unknown outcome if verification fails. Absence alone may not prove the first request cannot still complete.

Keep retries deterministic and avoid nested retry amplification (three attempts at each of three layers can produce 27 external requests). Return structured errors with category, retryability, attempts and outcome certainty. The agent may replan or escalate within the remaining budget; it must not bypass policy.

Relay already propagates a run deadline. ToolMiddlewareAdapter permits next only once, so a conventional retry middleware cannot simply call next repeatedly. Evaluate operation-aware retries at the integration boundary; do not blindly retry MCP POST requests. Retry and circuit-breaker behavior remain unverified.

## Part 9 — Atlas repository intelligence (practical integration)

Target: Atlas reads issue #11 and relevant files from agent-crafts/Relay, then produces an evidence-grounded architecture proposal. Compare native REST with remote MCP; remote MCP is the proposed direction, subject to actual authentication and tool contract verification.

Reuse MAF for the agent loop, MEAI for function abstractions, MCP SDK for protocol communication and Relay for application policy. Extend the existing anonymous connectivity with isolated credentials, enforce repository and operation authorization, then add bounded recovery and verify through Playground. Never expose credentials to the model or weaken existing outbound network protections. Credential-aware client reuse must not mix identities.

All remaining Day 4/M3 work belongs to one feature branch and draft PR, with incremental reviewable commits. See [Lab](Lab.md) for exercises. No authenticated execution is claimed.

## Part 10 — Integrated verification and mastery

Verify authorized reads, denied writes and unauthorized repositories, missing issues, unavailable dependencies, cancellation, bounded retries and untrusted tool content. Capture commit, environment, prompt, actual tool trace, result and pass/fail. Complete the daily assessment and an independent architectural exercise; conceptual quiz success is not practical mastery. Build, tests, live execution and owner review are required before merge.

## Part 11 — Relay architecture

**Concept:** Relay separates the responsibilities of business capabilities, application policies and AI framework integration. The application decides which operations are available and permitted. The Agentic runtime manages interaction with the model and adapts native and MCP capabilities into functions that MAF can invoke.

**Why:** Business rules should not depend on the details of a particular model provider or protocol SDK. Separating these boundaries allows Relay to add capabilities and evolve integrations without duplicating authorization logic or coupling every business service to the AI framework.

**How it works:**

1. Relay Studio receives the user's request and selected agent.
2. The application resolves capabilities permitted for that user and agent.
3. The Agentic runtime adapts native and MCP definitions and exposes them to the model through MAF.
4. When the model requests a tool, Relay applies execution controls and invokes the appropriate implementation.
5. The result returns through the runtime to the model, which continues reasoning or generates its final answer.

```mermaid
flowchart TD
 U[Relay Studio] --> A[Application and permissions]
 A --> R[Agentic runtime / MAF]
 R --> N[Native functions]
 R --> M[MCP client]
 N --> D[Internal systems]
 M --> E[External servers]
```

The diagram represents logical responsibilities rather than a complete project dependency graph. Microsoft Agent Framework manages the agent interaction loop; Microsoft.Extensions.AI provides function abstractions; the MCP SDK handles remote protocol communication. Relay owns business capabilities and application authorization.

**Relay example:** Atlas can use the native team-list tool and permitted public MCP tools through the same agent runtime. Reading GitHub issue #11 through authenticated access remains a future business capability. The Lab provides implementation examples and verification exercises.

> [!IMPORTANT]
> **Key principle:** Keep business logic, application policy, model orchestration and protocol communication separate.

**Source references:** [AuthorizedToolProvider.cs](../../../src/Relay.Application/Tools/AuthorizedToolProvider.cs) · [AgentRuntime.cs](../../../src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs) · [ToolResolver.cs](../../../src/agentic/Relay.Agentic/Tools/Resolution/ToolResolver.cs)

**Current and target boundaries:** The existing runtime supports native and anonymous public MCP tools. Authenticated connectivity, resource-level authorization and operation-aware recovery are proposed M3 extensions, not verified capabilities. See Parts 7–10 and the Lab for constraints and verification criteria.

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
