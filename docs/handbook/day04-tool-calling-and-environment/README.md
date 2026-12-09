# Day 4 — Tool Calling And Environment

[Progress outline](../outline.md) · [Handbook index](../README.md) · [Lab](Lab.md)

## Implementation baseline

This handbook preserves Day 4 theory and adds examples from [PR #31](https://github.com/agent-crafts/Relay/pull/31), pinned to commit `31b28b0`. The MCP implementation is a draft branch, not merged main. Examples labelled illustrative are not execution evidence. Earlier CI passes are recorded in the mastery progress file; final build, migrations, browser and live runtime verification remain pending. No mastery status is advanced.

## Summary

An agent can reason about a repository, but reasoning alone cannot retrieve a file. Tools bridge that gap.

## Business Story

Imagine asking Atlas to analyze GitHub issue #11. Without an authorized connection, it must rely on information an engineer supplies. With a controlled read tool, it could gather evidence itself. Giving it that ability also creates a new responsibility: deciding what it may access.

## Purpose of the Day

Begin with the environment and tool anatomy, then follow a tool request through discovery, selection, validation and execution. Native C# functions and MCP illustrate different integration boundaries.

![NOTE: Version awareness: Verify the MCP protocol revision and SDK compatibility before adopting wire-level examples.](images/callouts/01-note.svg)

![TIP: Integration strategy: Start with an authorized read-only business capability and verify actual tool results before expanding scope.](images/callouts/02-tip.svg)

## Contents

- [Scenario-based architecture review](#scenario-based-architecture-review)
  - [Filtering discovered MCP capabilities](#filtering-discovered-mcp-capabilities)
  - [Choosing native functions or MCP](#choosing-native-functions-or-mcp)
  - [Authorization service unavailable](#authorization-service-unavailable)
- [Day 4 — Tool calling and environment interaction](#day-4--tool-calling-and-environment-interaction)
  - [Agent environment](#agent-environment)
  - [Agent tools and their anatomy](#agent-tools-and-their-anatomy)
  - [Tool classification](#tool-classification)
  - [Tool calling versus tool execution](#tool-calling-versus-tool-execution)
  - [Tool calling lifecycle](#tool-calling-lifecycle)
  - [Tool discovery](#tool-discovery)
  - [Tool selection](#tool-selection)
  - [Introductory C# example](#introductory-c-example)
  - [Relay architecture direction](#relay-architecture-direction)
  - [Day 4 takeaways — Part 1](#day-4-takeaways--part-1)
  - [Part 2 — Tool contracts, JSON Schema and structured arguments](#part-2--tool-contracts-json-schema-and-structured-arguments)
    - [Tool contract](#tool-contract)
    - [JSON Schema](#json-schema)
    - [Structured arguments and binding](#structured-arguments-and-binding)
    - [Three validation concerns](#three-validation-concerns)
    - [Native C# functions and generated metadata](#native-c-functions-and-generated-metadata)
    - [Tool result contracts](#tool-result-contracts)
    - [Tool calling versus structured output](#tool-calling-versus-structured-output)
  - [Part 3 — Tool execution, middleware and invocation pipeline](#part-3--tool-execution-middleware-and-invocation-pipeline)
    - [Tool invocation and execution host](#tool-invocation-and-execution-host)
    - [Cross-cutting concerns and middleware](#cross-cutting-concerns-and-middleware)
    - [Invocation pipeline](#invocation-pipeline)
    - [Short-circuiting](#short-circuiting)
    - [Pre-execution and post-execution processing](#pre-execution-and-post-execution-processing)
    - [Tool execution context](#tool-execution-context)
    - [Automatic versus manual function invocation](#automatic-versus-manual-function-invocation)
    - [Framework integration and next practical step](#framework-integration-and-next-practical-step)
  - [Native function anatomy — framework deep dive](#native-function-anatomy--framework-deep-dive)
  - [Part 5 — Model Context Protocol (MCP)](#part-5--model-context-protocol-mcp)
    - [Business motivation and definition](#business-motivation-and-definition)
    - [Host, client and server](#host-client-and-server)
    - [Data layer and transport layer](#data-layer-and-transport-layer)
    - [MCP primitives](#mcp-primitives)
    - [Lifecycle and capability negotiation](#lifecycle-and-capability-negotiation)
    - [Discovery and exposure policy](#discovery-and-exposure-policy)
    - [End-to-end tool execution](#end-to-end-tool-execution)
    - [MCP transports](#mcp-transports)
    - [Native functions, MCP tools and REST APIs](#native-functions-mcp-tools-and-rest-apis)
    - [Relay architecture and business-driven learning](#relay-architecture-and-business-driven-learning)
    - [Key takeaways and references](#key-takeaways-and-references)

## Day 4 — Tool calling and environment interaction

### Agent environment

**Relay example:** Atlas can observe configured agents through `list_engineering_agents` and, when authorized, consume remote public MCP tools. GitHub issue access remains a target scenario, not an implemented authenticated connection.

```mermaid
flowchart LR
 U[Engineer] --> A[Atlas / MAF]
 A --> N[Native tool]
 A --> M[MCP tool]
 N --> D[(Relay database)]
 M --> S[Public MCP server]
 D --> A
 S --> A
 A --> U
```


**Definition:** The external context, systems, resources and interfaces through which an agent observes information, performs actions and receives feedback.

An agent operates within an environment rather than in isolation. In Relay, that environment can include GitHub repositories, issues, pull requests, source files, databases, CI pipelines, external APIs, other agents and human supervisors. Observation retrieves information; action changes state; feedback reports outcomes; communication exchanges information; human intervention supplies decisions or approvals.

![Agent environment](images/day4-environment.svg)

![DANGER: Environment boundary: Instructions claiming access to GitHub do not establish actual access. A real integration, available capability and appropriate credentials and authorization are required.](images/callouts/03-caution.svg)

### Agent tools and their anatomy

**Relay source example — `ListEngineeringAgentsTool.ListEngineeringAgentsAsync`**

[Open exact source lines 17–24](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs#L17-L24)

```csharp
        var agents = await listAgents.HandleAsync(token);

        return agents.Select(agent => new EngineeringTeamMember(
            agent.Id,
            agent.Name,
            agent.Role.ToString(),
            agent.Description,
            agent.Status.ToString())).ToArray();
```

The handler projects existing application data into a minimal typed result; configuration status is not workload availability. This is a source excerpt, not an independently executable sample.


| Contract element | Actual Relay native example |
|---|---|
| Name | list_engineering_agents |
| Description | Lists configured agents; does not indicate workload availability |
| Input schema | Parameterless object; generated from the native function |
| Implementation | ListAgentsHandler, projected into EngineeringTeamMember records |
| Result | ID, name, role, description and configuration status |
| Policy | Catalog status, agent assignment and active user role |

Source: [ListEngineeringAgentsTool](https://github.com/agent-crafts/Relay/blob/31b28b08e8a715527dfa35f629f4b3c4865d89ac/src/Relay.Application/Tools/Native/AgentManagement/ListEngineeringAgentsTool.cs).


**Definition:** An externally implemented capability exposed through a defined interface, allowing an agent to retrieve information, perform computations or execute actions.

A tool may be a local C# method, REST integration, database query or MCP tool. It need not use a network. Its name identifies the capability, its description explains purpose and appropriate use, and its input schema describes arguments. The implementation performs the operation; the result communicates its outcome. Execution policies constrain access and effects independently of the model.

For example, get_github_issue accepts an owner, repository and issue number. Its description explains that it retrieves issue requirements and status. Its implementation calls GitHub using host-managed credentials. Its policy restricts access to authorized repositories.

### Tool classification

Relay's current native team-list tool is read-only. Imported MCP tools are not automatically classified as safe reads: the owner must review their actual behavior. Catalog enable/delete actions are administrative operations, not model-exposed tools. GitHub writes and production deployment below are teaching examples, not current capabilities.


| Category | Meaning | Examples |
|---|---|---|
| Read-only | Retrieves information without intentionally changing business state | Read issue, inspect CI logs |
| Write | Creates, updates or deletes external state | Create branch, update issue |
| High-impact | Produces significant, sensitive or difficult-to-reverse effects | Merge PR, deploy production |
| Computational | Performs specialized or deterministic computation | Validate schema, calculate coverage |

Categories can overlap. A migration against a disposable CI database has a different risk profile from a production migration. Read operations can expose sensitive information or trigger operational side effects such as audit logging.

![DANGER: Read-only is not risk-free: Retrieved content may contain confidential data or prompt injection. Apply authorization, data minimization and untrusted-content handling even to read-only tools.](images/callouts/04-caution.svg)

Knowing which tools exist is only half the story. We now need to follow the boundary between a model requesting an action and the runtime actually performing it.

### Tool calling versus tool execution

**Tool calling:** The model generates a structured request to invoke an available capability.

**Tool execution:** The execution host validates and invokes the requested capability and captures its actual result.

The model interprets the goal, proposes a tool and arguments, and interprets returned evidence. The runtime or tool host validates arguments, enforces authorization, executes code, applies timeouts and cancellation, and captures results. The application may also select mandatory tools deterministically.

![DANGER: Security boundary: The model requests; the runtime validates and executes. A syntactically valid model-generated request is not authorization.](images/callouts/05-caution.svg)

### Tool calling lifecycle

```mermaid
sequenceDiagram
 participant U as Engineer
 participant R as Relay runtime
 participant M as Model
 participant T as Authorized function
 U->>R: List configured engineering agents
 R->>M: Prompt + allowed definitions
 M->>R: list_engineering_agents({})
 R->>T: Recheck policy and invoke
 T-->>R: EngineeringTeamMember records
 R->>M: Actual tool result
 M-->>U: Evidence-based team summary
```

This is an illustrative trace of the implemented path, not a captured execution. The tool cannot establish duty or workload availability.


![Tool calling lifecycle](images/day4-tool-loop.svg)

Consider the request to analyze GitHub issue #11 and verify its implementation. The runtime exposes authorized read tools. The model selects a tool and emits structured arguments, for example:

```json
{
  "id": "call_001",
  "name": "get_github_issue",
  "arguments": {
    "owner": "agent-crafts",
    "repository": "Relay",
    "issueNumber": 11
  }
}
```

This is an illustrative request, not an execution result. The host checks tool availability, schema, semantic constraints, repository authorization and execution budget. The implementation may then perform GET /repos/agent-crafts/Relay/issues/11. A simplified result based on the actual closed issue is:

```json
{
  "number": 11,
  "title": "Establish continuous integration for Relay",
  "state": "closed",
  "state_reason": "completed"
}
```

A closed issue alone does not prove CI success. Further calls can retrieve the associated PR and workflow evidence. The model can then report a grounded conclusion. Correlate results with the originating call identifier, and distinguish tool failures from successful results.

![WARNING: Bounded execution: A single agent run may contain multiple model calls and tool invocations. Enforce iteration limits, timeouts, cancellation and resource budgets outside the model.](images/callouts/06-warning.svg)

### Tool discovery

```mermaid
flowchart TD
 N[DI native providers] --> G[Generate schema]
 M[Public MCP endpoint] --> L[SDK tools/list]
 G --> C[Owner selects registration]
 L --> C
 C --> D[(Unified Tool catalog)]
 D --> P[Filter by agent and user policy]
 P --> R[Runtime tool resolution]
```

Relay implements local DI discovery and remote MCP discovery. Semantic retrieval and relevance ranking remain future concepts. See [NativeCatalogHandler](https://github.com/agent-crafts/Relay/blob/31b28b08e8a715527dfa35f629f4b3c4865d89ac/src/Relay.Application/Tools/Native/NativeCatalogHandler.cs) and [McpCatalogHandler](https://github.com/agent-crafts/Relay/blob/31b28b08e8a715527dfa35f629f4b3c4865d89ac/src/Relay.Application/Tools/Mcp/McpCatalogHandler.cs).


**Definition:** Identifying available capabilities and retrieving their metadata to determine suitability for a task.

Static registration exposes a predefined set of tools. Dynamic discovery determines available candidates at runtime. Semantic discovery uses the meaning of the task and tool descriptions to retrieve relevant candidates. Large catalogs may increase context consumption, latency and selection ambiguity; expose only relevant, authorized capabilities.

For Atlas, a repository analysis task might expose issue and file reading, while a CI investigation might expose workflow status and log retrieval. Discovery can occur through a local registry or a remote integration such as MCP.

![DANGER: Discovery is not authorization: Knowing that a tool exists does not grant permission to invoke it. Relevance, availability and authorization are separate concerns.](images/callouts/07-caution.svg)

### Tool selection

**Relay source example — `AuthorizedToolProvider.ResolveAsync`**

[Open exact source lines 20–26](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/AuthorizedToolProvider.cs#L20-L26)

```csharp
            ToolDefinition? definition = entry.Type switch
            {
                ToolType.Native => native.GetValueOrDefault(entry.Name),
                ToolType.Mcp when entry.Endpoint is not null && entry.RemoteName is not null =>
                    new McpToolDefinition(entry.Name, entry.Description, new Uri(entry.Endpoint), entry.RemoteName),
                _ => null
            };
```

The application resolves only authorized catalog entries into native or MCP definitions; unsupported entries are skipped. This is a source excerpt, not an independently executable sample.


Relay uses hybrid selection: the application determines permitted tools; the model chooses among those exposed by MAF. The runtime rechecks authorization before execution. No semantic ranking implementation is claimed.


**Definition:** Choosing the most appropriate available capability for a particular objective or execution step.

Model-driven selection uses tool descriptions, schemas and context. Deterministic selection uses explicit application rules, such as mandatory CI verification before merging. Hybrid selection lets the model propose actions while the host filters and enforces policy.

A description such as “Gets data” is ambiguous. Prefer “Retrieves a GitHub issue by repository owner, repository name and issue number; use it to inspect requirements, acceptance criteria and status; does not modify the issue.”

![Hybrid tool selection](images/day4-selection.svg)

![DANGER: Defense in depth: Filter tools before model exposure and independently authorize each invocation. Never rely solely on tool descriptions or agent instructions to enforce permissions.](images/callouts/08-caution.svg)

### Introductory C# example

Start with the real Relay registration pattern (excerpt from the native team tool):

```csharp
public NativeToolDefinition GetDefinition() => new(
    Name: ToolName,
    Description: "Lists configured Relay agents with their IDs, names, roles, descriptions and configuration status. Does not indicate duty or workload availability.",
    Handler: (Func<CancellationToken, Task<IReadOnlyList<EngineeringTeamMember>>>)ListEngineeringAgentsAsync);
```

The Application layer supplies a delegate; the Agentic layer adapts it to MEAI. The following smaller example isolates the framework mechanism for learning.


Microsoft.Extensions.AI can wrap a native method as an AI function, which Microsoft Agent Framework can expose to an agent.

```csharp
using System.ComponentModel;
using Microsoft.Extensions.AI;

internal sealed class EngineeringTools
{
    [Description("Gets the technology stack used by Relay.")]
    public string GetTechnologyStack()
    {
        return ".NET 10, ASP.NET Core, PostgreSQL";
    }
}
```

```csharp
var engineeringTools = new EngineeringTools();

var tool = AIFunctionFactory.Create(
    engineeringTools.GetTechnologyStack);

var agent = chatClient.AsAIAgent(
    new ChatClientAgentOptions
    {
        Name = "Atlas",

        ChatOptions = new ChatOptions
        {
            Instructions = "You are a software architect.",

            Tools = [tool]
        }
    });
```

This is an illustrative excerpt, not a complete standalone program or verified Relay implementation. The existing framework should provide function invocation rather than Relay rebuilding that machinery. Application-specific authorization and integration boundaries still require design.

### Relay architecture direction

Keep Relay.Agentic.Abstractions independent of external AI framework types. Keep framework implementation details inside Relay.Agentic and expose only application-level contracts to consumers. Native functions and public MCP integrations are implemented in the PR #31 baseline. GitHub-specific authenticated access remains a future business capability. Do not introduce GitHub-specific behavior into the generic runtime.

### Day 4 takeaways — Part 1

Distinguish the model from its execution host, tool descriptions from implementations, discovery from authorization, and requested actions from observed results. Prefer bounded execution and least privilege. Subsequent lessons will cover schemas, invocation middleware, MCP, security, reliability and the practical implementation.


### Part 2 — Tool contracts, JSON Schema and structured arguments

#### Tool contract

**Definition:** A formal agreement defining how a tool can be invoked, its inputs and outputs, and constraints governing execution.

Unlike a conventional method consumer, a model selects arguments probabilistically. A contract therefore needs both model-readable metadata and executable checks. Names, descriptions and schemas describe the capability; output semantics, preconditions, postconditions, error semantics and execution policy define the wider application contract. Not all of these elements are transmitted to the model. For example, a merge operation can accept a simple PR number while requiring passing CI, current branch state and human authorization.

![IMPORTANT: Key principle: A description is not an implementation or an enforcement mechanism.](images/callouts/09-important.svg)

#### JSON Schema

Relay stores a schema snapshot in the common Tool entity. Native schemas are generated; MCP schemas are received from the remote server. The Tool Profile Schema tab displays top-level parameters and raw JSON with line numbers, dark/light themes and copy. It is read-only, not a schema validator.

```mermaid
flowchart LR
 N[Native method] --> F[MEAI generated schema]
 M[MCP tools/list] --> S[Remote inputSchema]
 F --> D[(Tool.InputSchema)]
 S --> D
 D --> V[Schema tab]
 M --> R[Live runtime schema]
```

Stored and live schemas can diverge; automatic schema synchronization is not implemented.


**Definition:** A declarative language describing JSON structure, types and validation constraints.

```json
{
  "name": "get_github_issue",
  "description": "Retrieve an existing GitHub issue.",
  "parameters": {
    "type": "object",
    "properties": {
      "owner": {"type": "string", "minLength": 1},
      "repository": {"type": "string", "minLength": 1},
      "issueNumber": {"type": "integer", "minimum": 1}
    },
    "required": ["owner", "repository", "issueNumber"],
    "additionalProperties": false
  }
}
```

The outer tool envelope and supported schema subset vary by provider. Common keywords include type, properties, required, enum, minimum, maximum, minLength, maxLength, pattern, items, additionalProperties and description. A required property must be present; its value must separately satisfy type and other constraints. Descriptions explain meaning rather than enforce rules. Schema validation cannot establish resource existence or permission.

#### Structured arguments and binding

**Definition:** Machine-readable parameter values generated according to a tool's declared input contract.

For a request to analyze issue 11 in agent-crafts/Relay, the model may produce owner=agent-crafts, repository=Relay and issueNumber=11. Argument binding converts JSON values into typed .NET parameters, such as string, int, bool, arrays and records. Nullability and conversion failures require explicit handling. The host supplies execution context and cancellation rather than trusting the model to provide identity or credentials.

#### Three validation concerns

```mermaid
flowchart TD
 A[Requested operation] --> B{Arguments valid?}
 B -->|No| X[Reject]
 B -->|Yes| C{Business constraints satisfied?}
 C -->|No| X
 C -->|Yes| D{Authorized?}
 D -->|No| X
 D -->|Yes| E[Execute]
```

Conceptual gates, not a fixed order or a claim of a universal Relay JSON Schema validator. Relay validates catalog metadata and uses framework binding; remote tools must enforce their own argument and resource rules. Authorization must precede sensitive lookups.


![Validation gates](images/day4-validation.svg)

**Schema validation** verifies structure, types and declared constraints. **Semantic validation** verifies meaningful domain values and business rules. **Authorization** determines whether an authenticated principal may perform an operation on a resource.

| Scenario | Schema | Semantic | Authorization |
|---|---|---|---|
| Issue number abc | Fail | Not evaluated | Not evaluated |
| Issue number -5 | Fail | Not evaluated | Not evaluated |
| Missing issue 99999 | Pass | Fail | Depends |
| Existing issue in forbidden repository | Pass | Potentially valid | Fail |
| Merge with failed CI | Pass | Policy fails | Not sufficient |
| Read authorized existing issue | Pass | Pass | Pass |

These are independent concerns, not a mandatory order of all checks. Authorize before sensitive lookups to prevent resource-existence leaks. Some semantic checks require external reads; enforce mutable preconditions at the actual operation boundary to avoid stale decisions.

![DANGER: Key principle: Valid arguments do not imply a valid business operation or an authorized operation.](images/callouts/10-caution.svg)

#### Native C# functions and generated metadata

Microsoft.Extensions.AI can derive function metadata from .NET method signatures and descriptions.

```csharp
using System.ComponentModel;
using Microsoft.Extensions.AI;

internal sealed record GitHubIssue(
    int Number,
    string Title,
    string State,
    string Url);

internal sealed class GitHubTools
{
    [Description("Retrieves an existing GitHub issue.")]
    public Task<GitHubIssue> GetIssueAsync(
        [Description("Repository owner.")] string owner,
        [Description("Repository name.")] string repository,
        [Description("Positive issue number.")] int issueNumber,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        ArgumentException.ThrowIfNullOrWhiteSpace(repository);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(issueNumber);

        cancellationToken.ThrowIfCancellationRequested();

        // Delegate to an authorized integration.
        throw new NotImplementedException();
    }
}
```

```csharp
var githubTools = new GitHubTools();

var tool = AIFunctionFactory.Create(
    githubTools.GetIssueAsync,
    name: "get_github_issue");
```

The cancellation token belongs to host execution control. A description of a positive number does not enforce positivity. A real implementation must authorize the trusted execution identity against the target repository before calling the GitHub integration. These excerpts are illustrative, not compiled or executed, and the method intentionally has no live implementation.

#### Tool result contracts

The actual native team-list tool returns typed records, not a custom success/error envelope. MCP results come through SDK function invocation. Unified result sanitization, truncation and a standardized error envelope are not established in this PR.


**Definition:** A defined representation of an execution outcome, including returned data and relevant failure information.

A success envelope may contain status=success and issue data; a failure envelope may contain status=error, a stable error code, safe message and retryability indication. These are application design examples rather than mandatory framework or MCP formats.

| Failure | Appropriate response |
|---|---|
| Invalid arguments | Correct arguments |
| Access denied | Stop or request authorized access |
| Resource not found | Verify reference |
| Rate limit | Respect retry guidance and budget |
| Timeout | Evaluate whether retry is safe |
| Unexpected failure | Report safely and collect diagnostics |

Keep raw exceptions, credentials and sensitive internal details out of model-visible results. Preserve useful diagnostic evidence in access-controlled logs.

#### Tool calling versus structured output

Tool calling requests an external capability and may produce side effects when executed. Structured output produces machine-readable response data for an application or other consumer; generation alone does not invoke code. Atlas could retrieve issue #11 using a tool and then return a typed architecture assessment. Structured output is covered more deeply in M4.

![DANGER: Key principle: Neither schema-constrained tool arguments nor structured responses establish factual correctness, authorization or successful external execution.](images/callouts/11-caution.svg)


### Part 3 — Tool execution, middleware and invocation pipeline

#### Tool invocation and execution host

**Tool invocation:** Invoking a specific tool with supplied arguments within an execution context and obtaining its outcome.

**Execution host:** The trusted software environment responsible for invoking tools, managing resources, enforcing applicable policies and returning results.

A model-generated call is a request, not evidence of execution. Function resolution identifies a registered capability; argument binding maps structured values to typed parameters; the invocation mechanism runs the applicable policies and implementation, then returns the outcome. Record requested, executed and succeeded as distinct states. Execution may occur in a local C# function, remote API, MCP server, isolated worker or background service. In-process execution is not inherently safe: native code may access files, databases and environment variables.

#### Cross-cutting concerns and middleware

**Cross-cutting concerns:** Responsibilities applying across multiple operations that benefit from consistent management rather than duplication.

**Middleware:** A composable component intercepting an operation to perform processing before, after or instead of forwarding to the next component.

Logging, authorization, validation, approval, timeouts, rate limits, telemetry and error classification are common concerns. Keep domain-specific rules in their appropriate domain or integration boundary. Centralized interception reduces duplication but does not eliminate the need for resource-specific authorization.

A conceptual C# middleware pattern:

```csharp
public async Task<TResult> InvokeAsync<TResult>(
    Func<CancellationToken, Task<TResult>> next,
    CancellationToken cancellationToken)
{
    logger.LogInformation("Tool invocation started");

    var stopwatch = Stopwatch.StartNew();

    try
    {
        return await next(cancellationToken);
    }
    finally
    {
        logger.LogInformation(
            "Tool invocation finished in {Elapsed} ms",
            stopwatch.ElapsedMilliseconds);
    }
}
```

This illustrative excerpt assumes a logger and appropriate imports. It is not a proposed custom Relay middleware framework and has not been compiled or executed.

![IMPORTANT: Key principle: Reuse suitable Microsoft Agent Framework and Microsoft.Extensions.AI interception mechanisms before introducing custom abstractions.](images/callouts/12-important.svg)

#### Invocation pipeline

**Relay source example — `ToolResolver.AuthorizedFunction.InvokeCoreAsync`**

[Open exact source lines 98–100](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/ToolResolver.cs#L98-L100)

```csharp
            beforeInvocation?.Invoke();
            if (authorize is not null && !await authorize(cancellationToken)) throw new UnauthorizedAccessException("Tool access denied.");
            return await inner.InvokeAsync(arguments, cancellationToken);
```

The wrapper charges the invocation budget before checking authorization and invokes the underlying function only when allowed. This is a source excerpt, not an independently executable sample.


```mermaid
flowchart TD
 A[RunAgentPlaygroundHandler] --> B[AuthorizedToolProvider]
 B --> C[AgentRuntime]
 C --> D[ToolResolver]
 D --> E[MAF ChatClientAgent]
 E --> F[AuthorizedFunction]
 F --> G{Budget and permission}
 G -->|Denied| X[Throw / stop invocation]
 G -->|Allowed| H[Native or MCP function]
 H --> E
```

Actual Relay uses a delegating AIFunction wrapper, not a general-purpose middleware engine. See [ToolResolver](https://github.com/agent-crafts/Relay/blob/31b28b08e8a715527dfa35f629f4b3c4865d89ac/src/agentic/Relay.Agentic/Tools/ToolResolver.cs) and [AgentRuntime](https://github.com/agent-crafts/Relay/blob/31b28b08e8a715527dfa35f629f4b3c4865d89ac/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs). The run has a two-minute cancellation deadline and ten-call invocation budget. These are cooperative execution controls, not a hard guarantee that remote work stops.


**Definition:** An ordered composition of processing stages through which an invocation passes before, during and after execution.

![Invocation pipeline](images/day4-invocation.svg)

A conceptual pipeline resolves the call, establishes trusted execution context, validates arguments, authorizes the operation, checks approval and business preconditions, applies execution controls, invokes the tool, sanitizes and classifies results, records outcomes and returns evidence to the model. Observability, error handling and deadlines may wrap the entire pipeline. Authorization must precede sensitive resource lookups; mutable preconditions must be enforced at the operation boundary. This is not an approved Relay implementation or a mandatory framework stage order.

#### Short-circuiting

**Relay source example — `AgentRuntime.RunAsync / BeforeInvocation`**

[Open exact source lines 23–32](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs#L23-L32)

```csharp
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromMinutes(2));
        var invocationCount = 0;
        void BeforeInvocation()
        {
            deadline.Token.ThrowIfCancellationRequested();
            if (Interlocked.Increment(ref invocationCount) <= 10) return;
            deadline.Cancel();
            throw new InvalidOperationException("Agent tool invocation budget exceeded (10 calls).");
        }
```

The run deadline is two minutes; the eleventh attempted invocation cancels the run and throws. This is a source excerpt, not an independently executable sample.


**Definition:** Terminating an invocation pipeline before reaching the underlying implementation when a required condition is not satisfied.

Invalid arguments or denied authorization must prevent execution. Missing required approval can suspend execution; resumption requires a trusted approval bound to the intended operation and revalidation of relevant conditions. Do not treat an unavailable authorization service as permission.

![DANGER: Fail closed: Deny or suspend operations when required authorization or approval cannot be established.](images/callouts/13-caution.svg)

#### Pre-execution and post-execution processing

Pre-execution processing occurs before the underlying operation, including validation, authorization, approval and budget checks. Post-execution processing handles returned outcomes or failures, including output sanitization, error classification and audit evidence. Duration measurement, audit logging and budget accounting can span both phases.

A network timeout after a create-PR request does not prove that no PR was created. Reconcile external state before retrying an operation with potentially duplicated effects.

#### Tool execution context

**Relay source example — `AuthorizedToolProvider.ResolveAsync / Authorize callback`**

[Open exact source lines 30–38](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/Relay.Application/Tools/AuthorizedToolProvider.cs#L30-L38)

```csharp
                Authorize = async ct =>
                {
                    await gate.WaitAsync(ct);
                    try
                    {
                        return await catalog.IsAuthorizedAsync(entry, agentId, userId, ct);
                    }
                    finally { gate.Release(); }
                }
```

The callback captures trusted agent and user IDs and serializes repository checks on the scoped EF context. This is a source excerpt, not an independently executable sample.


Relay obtains the user ID from trusted application context and agent ID from the selected persisted agent. The repository checks active user, allowed role, agent assignment, active nondeleted tool and enabled MCP server. The authorization callback rechecks the specific tool before invocation. No provider credential is supplied by model arguments.


**Definition:** Trusted runtime information associated with an invocation, used to enforce policies, correlate execution and manage resources.

| Model-generated arguments | Host-controlled context |
|---|---|
| Repository owner | Authenticated user identity |
| Repository name | Agent identity |
| Issue number | Run and invocation identifiers |
| Other business parameters | Permissions, cancellation and budget |

Establish identity and permissions through trusted authentication, configuration and runtime state. Never allow model-generated fields such as admin=true to elevate privileges. Avoid exposing credentials to the model.

![DANGER: Key principle: Model-generated arguments are untrusted input; execution identity and permissions must originate from trusted components.](images/callouts/14-caution.svg)

#### Automatic versus manual function invocation

**Relay source example — `AgentRuntime.RunAsync`**

[Open exact source lines 43–52](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Runtime/AgentRuntime.cs#L43-L52)

```csharp
            var agent = client.AsAIAgent(new ChatClientAgentOptions
            {
                Name = request.Agent.Name,
                ChatOptions = new ChatOptions
                {
                    Instructions = request.Agent.Instructions,
                    Temperature = request.Agent.Temperature,
                    Tools = tools.Count == 0 ? null : tools.ToList()
                }
            });
```

MAF receives the resolved tools through ChatOptions; Relay does not implement its own model function-call loop. This is a source excerpt, not an independently executable sample.


**Automatic invocation:** A framework-managed mechanism that detects function calls, invokes registered functions, returns results to the model and manages continuation.

**Manual invocation:** An application-managed approach that explicitly processes requests, invokes tools and supplies results to subsequent model calls.

Automatic invocation reduces boilerplate and maintenance; manual invocation may be appropriate for specialized control requirements. Neither mode automatically guarantees authorization, bounded execution or safe side effects. Relay uses framework-managed invocation with application-specific authorization wrappers and run budgets in PR #31.

#### Framework integration and next practical step

Inspect the installed Microsoft Agent Framework and Microsoft.Extensions.AI APIs before choosing interception mechanisms. Distinguish model-call interception, agent-run interception and individual function-invocation interception: they have different scopes. A model-call interceptor alone is not a reliable per-tool authorization boundary. The console lab was merged in PR #15; PR #31 extends the runtime. Verify direct invocation, model-driven invocation, cancellation and denied operations independently using the Lab.


### Native function anatomy — framework deep dive

```mermaid
flowchart LR
 A[Scoped native provider] --> B[NativeToolDefinition]
 B --> C[NativeToolFactory]
 C --> D[AIFunctionFactory]
 D --> E[AIFunction]
 E --> F[ChatOptions.Tools]
 F --> G[MAF invocation]
```

Relay keeps framework types inside Relay.Agentic. The native delegate stays in its owning service scope. [NativeToolFactory](https://github.com/agent-crafts/Relay/blob/31b28b08e8a715527dfa35f629f4b3c4865d89ac/src/agentic/Relay.Agentic/Tools/Native/NativeToolFactory.cs) and [NativeToolSchemaProvider](https://github.com/agent-crafts/Relay/blob/31b28b08e8a715527dfa35f629f4b3c4865d89ac/src/agentic/Relay.Agentic/Tools/Native/NativeToolSchemaProvider.cs) implement the framework boundary.


**Native function:** A function implemented in the host language and exposed as an executable AI capability.

Microsoft Agent Framework manages agent execution; Microsoft.Extensions.AI supplies common AI and function abstractions; provider adapters translate those abstractions into provider-specific requests. Relay owns application policies and capabilities. This is a conceptual responsibility separation, not a literal dependency graph.

- **AITool:** Base abstraction for a capability exposed to an AI system.
- **AIFunction:** Invocable function abstraction combining descriptive metadata and executable behavior.
- **AIFunctionFactory:** Creates function instances from .NET methods or delegates, deriving metadata and providing an invocation mechanism.
- **Reflection:** Runtime inspection of types, members, signatures and attributes.
- **AIFunctionArguments:** Named argument values supplied to an AI function invocation.

A method's name, parameter names and types, descriptions and default values inform generated metadata. The exact generated schema depends on framework and serializer configuration. Inspect the actual schema rather than assuming that a hand-written example matches it.

```csharp
using System.ComponentModel;
using Microsoft.Extensions.AI;

[Description("Adds two integer numbers.")]
static int Add(
    [Description("The first integer.")] int first,
    [Description("The second integer.")] int second)
{
    return checked(first + second);
}

var function = AIFunctionFactory.Create(Add, name: "add");

Console.WriteLine(function.Name);
Console.WriteLine(function.Description);
Console.WriteLine(function.JsonSchema.GetRawText());
```

Creating a function does not invoke its implementation, call a model or automatically register it with an agent. A delegate bound to an instance can access that instance's state.

Direct invocation separates function behavior from probabilistic model selection:

```csharp
var arguments = new AIFunctionArguments
{
    ["first"] = System.Text.Json.JsonSerializer.SerializeToElement(17),
    ["second"] = System.Text.Json.JsonSerializer.SerializeToElement(25)
};

var result = await function.InvokeAsync(arguments);
```

The framework binds named values to typed parameters and invokes the implementation. The expected result is 42; checked arithmetic throws on integer overflow. Direct invocation requires no language model or API credentials. Successful direct invocation would not establish that a model can select the function or generate correct arguments.

![DANGER: Key principle: Function creation, direct invocation and model-driven invocation are distinct operations. Test them independently. Generated metadata is not a substitute for runtime validation or authorization.](images/callouts/15-caution.svg)

The experimental implementation was merged in [PR #15](https://github.com/agent-crafts/Relay/pull/15); the Lab records earlier CI success and pending direct execution evidence. These excerpts are educational and have not been executed.


### Part 5 — Model Context Protocol (MCP)

#### Business motivation and definition

**Model Context Protocol (MCP):** An open protocol standardizing how AI applications connect to external capability providers and discover and access tools, resources and reusable prompts. Introduced by Anthropic in November 2024, it separates the AI-facing integration contract from provider-specific implementations.

Atlas needs issue and repository information, Forge needs approved implementation capabilities, and Sentinel needs changes and test evidence. Without MCP, each external integration requires an adapter for its API, authentication, discovery and data formats. Shared interfaces and dependency injection can reduce duplication even without MCP. MCP adds a standardized protocol boundary; it does not eliminate provider-specific integration or authorization.

| Concern | GitHub | Jira | PostgreSQL |
| --- | --- | --- | --- |
| Communication | HTTP | HTTP | Database protocol |
| Authentication | Token | OAuth/token | Database credentials |
| Discovery | API documentation | API documentation | Database metadata |
| Data | JSON | JSON | Result sets |

![MCP architecture](images/day4-mcp-architecture.svg)

![DANGER: Key principle: MCP is not a language model, agent runtime, orchestration engine or authorization policy engine. MAF and MEAI remain complementary technologies. MCP is optional, not a prerequisite for agentic systems.](images/callouts/16-caution.svg)

#### Host, client and server

```mermaid
flowchart LR
 subgraph Host[Relay host]
 A[MAF agent] --> R[ToolResolver]
 R --> C[McpClientScope]
 C --> F[McpClientFactory]
 end
 F -->|Streamable HTTP| S[Public MCP server]
 S --> E[External capability]
```

Relay owns one SDK client per endpoint per agent run. The scope disposes clients at the end of execution. The model is not the MCP client. See [McpClientScope](https://github.com/agent-crafts/Relay/blob/31b28b08e8a715527dfa35f629f4b3c4865d89ac/src/agentic/Relay.Agentic/Tools/Mcp/McpClientScope.cs).


**MCP host:** The AI application that manages clients, coordinates model interactions and controls capability exposure. Relay is the host in the PR #31 baseline.

**MCP client:** A protocol component that communicates with an MCP server, exchanging requests, responses and notifications. The host manages client connections or communication relationships; an agent or language model is not itself the client.

**MCP server:** A program exposing capabilities through MCP, potentially delegating operations to external APIs.

| Responsibility | Host | Client | Server |
| --- | --- | --- | --- |
| Agent and model management | Owns | — | — |
| Tool exposure policy | Owns | Supports | Advertises capabilities |
| Protocol messaging | Coordinates | Sends/receives | Sends/receives |
| Discovery | Consumes | Requests | Provides |
| External operation | Authorizes and coordinates | Invokes | Executes or delegates |
| Authorization | Enforces application policy | Carries appropriate credentials | Enforces server-side access |

#### Data layer and transport layer

**Data layer:** Defines message structure, semantics, operations, parameters, results and errors.

**Transport layer:** Delivers messages between endpoints. Separating message semantics from delivery allows compatible operations across different transports.

**JSON-RPC 2.0:** A lightweight remote procedure call protocol representing requests, responses, notifications and errors using JSON.

An illustrative GitHub REST operation is `GET /repos/agent-crafts/Relay/issues/11`. An equivalent conceptual MCP tool invocation is:

```json
{
  "jsonrpc": "2.0",
  "id": 101,
  "method": "tools/call",
  "params": {
    "name": "get_issue",
    "arguments": {
      "owner": "agent-crafts",
      "repo": "Relay",
      "issue_number": 11
    }
  }
}
```

The example omits revision-specific metadata. Discover the actual server tool name and schema instead of assuming these illustrative identifiers.

| Field | Meaning |
| --- | --- |
| jsonrpc | JSON-RPC version |
| id | Request-response correlation |
| method | Protocol operation |
| params | Operation parameters |
| name | Business capability identifier |
| arguments | Tool-specific inputs |

A request has an identifier; a response correlates to that identifier and contains a result or error. A notification has no identifier and does not receive a JSON-RPC response.

![WARNING: Key principle: A request ID is not an idempotency key. Retrying a timed-out pull request creation can duplicate effects; reconcile uncertain outcomes before retrying writes.](images/callouts/17-warning.svg)

#### MCP primitives

Relay currently integrates tools only. Resources and prompts are important protocol concepts but are not integrated into the current catalog or runtime.


**Protocol primitive:** A fundamental capability or interaction type defined by a protocol.

| Primitive | Definition | Typical control | Discovery | Usage |
| --- | --- | --- | --- | --- |
| Tools | Executable capabilities accepting structured inputs | Model-driven | tools/list | tools/call |
| Resources | Addressable data for retrieval and context | Application-driven | resources/list | resources/read |
| Prompts | Reusable interaction templates producing messages | User-driven | prompts/list | prompts/get |

These control categories describe typical usage, not mandatory restrictions. A host can invoke a tool without a model.

An illustrative tool definition:

```json
{
  "name": "get_issue",
  "description": "Reads a GitHub issue.",
  "inputSchema": {
    "type": "object",
    "properties": {
      "owner": { "type": "string" },
      "repo": { "type": "string" },
      "issue_number": { "type": "integer" }
    },
    "required": ["owner", "repo", "issue_number"]
  }
}
```

Unlike native reflection-generated metadata, this contract is supplied by the server. Resource examples include hypothetical URIs such as `relay://architecture/guidelines`, `relay://engineering/coding-standards` and `relay://repository/structure`. The host retrieves relevant content and decides what enters model context. A hypothetical `architecture_review` prompt accepts repository, issue number and architecture style and returns prepared messages. A prompt is not an agent and does not automatically perform inference.

#### Lifecycle and capability negotiation

**Capability negotiation:** Exchange of supported protocol versions and features to establish compatible interactions.

For the 2025-11-25 protocol revision, initialization uses an `initialize` request, version and capability exchange, and `notifications/initialized` before normal operations. The client can then discover and invoke supported tools. Other revisions may change discovery, session semantics and request metadata. Consult the versioned specification and actual SDK/server compatibility before implementing; do not mix lifecycle messages from different revisions.

The earlier lesson discussed a newer revision using stateless requests and server discovery. Its exact revision and wire contract have not been independently verified for this handbook, so they are not treated as established implementation requirements.

| Concept | Question |
| --- | --- |
| Capability | Can the system perform the operation? |
| Permission | Is this identity allowed to perform it? |
| Availability | Is it currently accessible? |
| Approval | Has this particular action been authorized where required? |

Advertising a branch deletion tool does not authorize Atlas to delete branches.

#### Discovery and exposure policy

**Relay source example — `McpToolDiscovery.DiscoverAsync`**

[Open exact source lines 12–21](https://github.com/agent-crafts/Relay/blob/2005178d1e67681f3170afae8c6c7a3be1d78121/src/agentic/Relay.Agentic/Tools/Mcp/McpToolDiscovery.cs#L12-L21)

```csharp
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));

        await using var client = await clientFactory.CreateAsync(endpoint, timeout.Token);
        var tools = await client.ListToolsAsync(cancellationToken: timeout.Token);

        return tools.Select(tool => new McpToolDescriptor(
            tool.Name,
            tool.Description,
            tool.JsonSchema.GetRawText())).ToArray();
```

Discovery has a cooperative 60-second deadline, disposes its client and returns metadata rather than executing tools. This is a source excerpt, not an independently executable sample.


```mermaid
flowchart TD
 A[Remote tools/list] --> B[Owner selects tools]
 B --> C[Import disabled tools]
 C --> D[Enable server and tool]
 D --> E[Assign agent and user roles]
 E --> F[Resolve authorized definitions]
 F --> G[Live discovery and invocation recheck]
```

Discovery is not permission. Relay uses catalog IDs and server-scoped remote names; the runtime resolves name collisions with model-facing aliases. Additional imports and soft deletion are supported. Automatic schema updates and notification-driven refresh are not implemented.


Use `tools/list` to obtain available definitions, following pagination when provided. Filter the catalog against trusted identity, repository scope and allowed operations before exposing definitions to the model. Reevaluate authorization at invocation time. Where supported, tool-list change notifications can trigger catalog refresh; behavior depends on the protocol revision and server capabilities.

![Tool discovery and execution](images/day4-mcp-execution.svg)

For Atlas, the proposed allowlist contains issue and repository reads, not pull request creation or branch deletion. Treat server metadata and returned content as untrusted data; discovery is not permission.

#### End-to-end tool execution

1. The host discovers server tools and filters them by policy.
2. The runtime sends the user's request and authorized tool definitions to the model.
3. The model proposes a tool call with structured arguments.
4. The runtime validates inputs and authorizes the operation using trusted context.
5. The MCP client sends a `tools/call` request.
6. The server enforces access and retrieves actual issue data from GitHub.
7. The client returns the result to the runtime, which supplies appropriate context to the model.
8. The model produces an evidence-based analysis, subject to verification.

Model tool calling and MCP invocation are separate operations. The model proposes; the trusted runtime controls execution. A protocol error and a tool-level execution error are distinct failure categories.

#### MCP transports

Relay implements anonymous Streamable HTTP over public HTTPS port 443. The factory rejects private and loopback destinations, validates DNS results and connects to validated addresses; redirects, proxies and cookies are disabled. This is a defense-in-depth policy, not proof of complete SSRF protection. STDIO, authenticated MCP and private networks remain outside the current scope.

Source: [McpClientFactory](https://github.com/agent-crafts/Relay/blob/31b28b08e8a715527dfa35f629f4b3c4865d89ac/src/agentic/Relay.Agentic/Tools/Mcp/McpClientFactory.cs).


**stdio:** Exchanges protocol messages through a process's standard input and output streams. A host commonly launches a local server process. Keep protocol messages on stdout and diagnostics on stderr. Manage process lifetime, OS permissions, environment variables and resource consumption.

**Streamable HTTP:** HTTP-based transport supporting MCP communication, with optional server-sent event streaming where supported by the revision. Suitable for remote services as well as local HTTP endpoints. The legacy HTTP+SSE transport is distinct from Streamable HTTP.

| Aspect | stdio | Streamable HTTP |
| --- | --- | --- |
| Deployment | Local process | Local or remote service |
| Communication | Process streams | HTTP |
| Scaling | Process-oriented | Service-oriented |
| Security | OS permissions and process isolation | Network and application security |
| Failure modes | Process crash, broken stream | Network and service failures |
| Relay example | Local development tool | Remote GitHub integration |

#### Native functions, MCP tools and REST APIs

| Aspect | Native function | MCP tool | REST API |
| --- | --- | --- | --- |
| Contract | .NET method | MCP schema | HTTP API contract |
| Execution | Host implementation | MCP server | API server |
| Discovery | Registration/reflection | Protocol discovery | Documentation/OpenAPI when available |
| Integration | Framework-specific | Standard AI-facing protocol | General-purpose integration |
| Network | Not necessarily | Transport-dependent | Typically |
| Complexity | Lower for local logic | Additional protocol boundary | Provider-specific adapter |

A native function can wrap a GitHub API client:

```csharp
var tool = AIFunctionFactory.Create(githubTools.GetIssueAsync);
```

A direct API call might look like:

```csharp
var issue = await githubClient.GetIssueAsync(
    owner,
    repository,
    issueNumber,
    cancellationToken);
```

These are illustrative signatures, not implemented Relay APIs. Native functions suit internal business operations and narrowly controlled adapters. MCP suits reusable discoverable external capabilities. Direct REST suits precise provider-specific integration or deterministic operations outside agent execution. An MCP server may itself call REST APIs.

#### Relay architecture and business-driven learning

```mermaid
flowchart TD
 W[Relay.Web] --> A[Relay.Application]
 A --> D[Relay.Domain contracts]
 A --> B[Relay.Agentic.Abstractions]
 I[Relay.Infrastructure] --> D
 I --> P[(PostgreSQL)]
 R[Relay.Agentic] --> B
 R --> M[MAF / MEAI]
 R --> S[MCP C# SDK]
 S --> E[Public MCP server]
```

Arrows represent logical dependencies, not every project reference.

```mermaid
erDiagram
 TOOL ||--o| MCP_TOOL : maps
 MCP_SERVER ||--o{ MCP_TOOL : exposes
 TOOL ||--o{ AGENT_TOOL : grants
 TOOL ||--o{ TOOL_USER_PERMISSION : permits
 TOOL {
  uuid Id PK
  string Name
  string DisplayName
  string Type
  json InputSchema
  string Status
 }
 MCP_SERVER {
  uuid Id PK
  string Endpoint
  boolean IsEnabled
 }
 MCP_TOOL {
  uuid ToolId FK
  uuid McpServerId FK
  string RemoteName
 }
```

Common catalog identity is independent of the remote tool name. New imports start disabled; permissions are explicit. EF mappings and migrations are authored in PR #31, but migration verification remains pending.


The target business capability is Atlas reading a real GitHub issue and relevant repository context, then producing a project-specific architecture proposal. Forge implementation, Sentinel review and team orchestration are subsequent capabilities, not completed work.

| Concept | Business value |
| --- | --- |
| Native function | Expose a controlled business operation |
| Metadata and schema | Describe repository and issue inputs |
| Discovery and selection | Find appropriate permitted read tools |
| Binding | Convert model arguments to typed inputs |
| Authorization | Restrict repositories and operations |
| Middleware | Observe and control execution |
| Error handling | Handle missing issues and unavailable services |
| MCP | Standardize external capability integration |
| Evaluation | Verify analysis against real evidence |

![Proposed Relay integration boundary](images/day4-mcp-relay.svg)

Relay.Web delegates use cases to Relay.Application, which consumes Relay.Agentic.Abstractions. Relay.Agentic implements the runtime with MAF/MEAI and native/MCP adapters. Keep external SDK types out of consumer contracts. Relay owns business policies, not a custom implementation of JSON-RPC, transports or protocol discovery. The diagram describes the reviewed baseline, not a proposal for new projects.

The console calculator remains an isolated introductory experiment. PR #15 includes the offline native function lab and OpenAI architect sample; earlier CI passed, direct execution remains unverified. Further practical work should prioritize the real Atlas business case rather than expanding disconnected examples.

#### Key takeaways and references

MCP is a communication protocol; the host manages the application, the client communicates and the server provides capabilities. Tools execute, resources supply addressable context and prompts prepare interactions. JSON-RPC defines message semantics; transport delivers messages. Capability discovery never grants authorization. Keep model-generated requests separate from trusted execution and choose native functions or MCP according to business requirements.

- [MCP architecture](https://modelcontextprotocol.io/docs/learn/architecture)
- [MCP specification](https://modelcontextprotocol.io/specification/)
- [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)

Parts covering external integration, security, reliability and the verified integrated practical lab will follow as they are studied and completed.

## Scenario-based architecture review

The following original teaching scenarios use realistic engineering constraints and worked decisions. They are not actual certification exam items.

### Filtering discovered MCP capabilities

**Scenario:** Atlas is asked to analyze issue #11. The GitHub MCP server advertises issue reads, file reads and branch deletion. Atlas is read-only.

**Recommended decision:** Expose only permitted read capabilities, validate repository and issue arguments, and independently authorize every invocation.

**Reasoning and verification:** Discovery and JSON Schema do not grant access. Hiding write tools reduces exposure but is not sufficient enforcement. Verify denied operations never reach the external service.

### Choosing native functions or MCP

**Scenario:** Relay needs an internal execution-budget calculation and reusable GitHub access across several agents.

**Recommended decision:** Use a native function for local deterministic logic; evaluate MCP for discoverable external GitHub capabilities against direct REST integration.

**Reasoning and verification:** A remote MCP server for simple local logic adds unnecessary failure modes. Direct REST may be preferable for a narrow integration; MCP is not mandatory.

### Authorization service unavailable

**Scenario:** A tool invocation has valid arguments but the policy service times out before a repository write.

**Recommended decision:** Fail closed: deny or suspend the operation until authorization can be established.

**Reasoning and verification:** Fail-open behavior confuses absence of denial with permission. Verify that the tool was never invoked and record the policy failure.
