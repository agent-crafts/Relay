# GH-600 Agentic AI Engineering Handbook

From fundamentals to production-grade agentic systems with C# and .NET.

This living handbook covers Days 1–4 and evolves alongside Relay. Architectural examples are teaching proposals unless explicitly identified as implemented.

## Table of contents

- [Day 1 — Agentic AI fundamentals](#day-1--agentic-ai-fundamentals)
  - [Agentic AI](#agentic-ai)
    - [Definition](#definition)
    - [How it differs from a single model call](#how-it-differs-from-a-single-model-call)
    - [Practical example — Investigating an authentication failure](#practical-example--investigating-an-authentication-failure)
    - [Evidence and verification](#evidence-and-verification)
    - [Key takeaways](#key-takeaways)
  - [Assistant vs. workflow vs. agent](#assistant-vs-workflow-vs-agent)
    - [AI Assistant](#ai-assistant)
    - [AI Workflow](#ai-workflow)
    - [AI Agent](#ai-agent)
  - [Agent runtime](#agent-runtime)
    - [Responsibilities](#responsibilities)
  - [Context, memory and state](#context-memory-and-state)
    - [Context](#context)
    - [Memory](#memory)
    - [Execution state](#execution-state)
    - [Checkpoint](#checkpoint)
  - [Agentic execution loop](#agentic-execution-loop)
    - [Execution steps](#execution-steps)
  - [Patterns](#patterns)
    - [ReAct (Reasoning and Acting)](#react-reasoning-and-acting)
    - [Plan and Execute](#plan-and-execute)
    - [Evaluator-Optimizer](#evaluator-optimizer)
  - [Bounded autonomy, HITL and HOTL](#bounded-autonomy-hitl-and-hotl)
    - [Bounded autonomy](#bounded-autonomy)
    - [Human-in-the-loop (HITL)](#human-in-the-loop-hitl)
    - [Human-on-the-loop (HOTL)](#human-on-the-loop-hotl)
- [Day 2 — Designing agentic AI architectures](#day-2--designing-agentic-ai-architectures)
  - [Execution controller](#execution-controller)
    - [Responsibilities](#responsibilities-1)
  - [Control plane and data plane](#control-plane-and-data-plane)
    - [Control plane](#control-plane)
    - [Data plane](#data-plane)
  - [Agent execution lifecycle and finite state machines](#agent-execution-lifecycle-and-finite-state-machines)
    - [Definition lifecycle](#definition-lifecycle)
    - [Run lifecycle](#run-lifecycle)
    - [Finite state machine (FSM)](#finite-state-machine-fsm)
  - [Agent orchestration](#agent-orchestration)
    - [Sequential](#sequential)
    - [Concurrent](#concurrent)
    - [Supervisor](#supervisor)
    - [Handoff](#handoff)
  - [Structured plans and validation](#structured-plans-and-validation)
    - [Schema validation](#schema-validation)
    - [Semantic validation](#semantic-validation)
    - [Authorization](#authorization)
  - [Tool contracts](#tool-contracts)
    - [Anatomy of a tool](#anatomy-of-a-tool)
  - [Dependency injection and model abstraction](#dependency-injection-and-model-abstraction)
    - [Why the boundary matters](#why-the-boundary-matters)
  - [Reliability and recovery](#reliability-and-recovery)
- [Day 2 practical lab — Microsoft Agent Framework](#day-2-practical-lab--microsoft-agent-framework)
    - [Failure categories](#failure-categories)
  - [Standalone framework example](#standalone-framework-example)
  - [Current Relay implementation (M1–M2)](#current-relay-implementation-m1m2)
- [Relay engineering workflow](#relay-engineering-workflow)
- [Day 3 — Agentic Software Development Lifecycle](#day-3--agentic-software-development-lifecycle)
  - [Traditional, AI-assisted and agentic SDLC](#traditional-ai-assisted-and-agentic-sdlc)
  - [Goal-oriented execution and task decomposition](#goal-oriented-execution-and-task-decomposition)
  - [Repository context and instructions](#repository-context-and-instructions)
  - [Issue-driven development and acceptance criteria](#issue-driven-development-and-acceptance-criteria)
  - [Agentic engineering workflow](#agentic-engineering-workflow)
  - [Bounded autonomy, least privilege and human collaboration](#bounded-autonomy-least-privilege-and-human-collaboration)
  - [Self-evaluation and external verification](#self-evaluation-and-external-verification)
  - [Quality gates and agentic CI/CD](#quality-gates-and-agentic-cicd)
  - [Planner–Executor–Reviewer pattern](#plannerexecutorreviewer-pattern)
  - [Traceability](#traceability)
  - [Day 3 takeaways](#day-3-takeaways)
- [Day 3 practical lab — Continuous integration and engineering quality gates](#day-3-practical-lab--continuous-integration-and-engineering-quality-gates)
  - [Objective and actual execution](#objective-and-actual-execution)
  - [Implementation and isolation](#implementation-and-isolation)
  - [Evidence-driven regression analysis](#evidence-driven-regression-analysis)
  - [Governance and remaining risks](#governance-and-remaining-risks)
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
    - [Proposed Relay architecture and business-driven learning](#proposed-relay-architecture-and-business-driven-learning)
    - [Key takeaways and references](#key-takeaways-and-references)
- [Glossary](#glossary)
- [Milestone progress](#milestone-progress)
- [References](#references)
- [Maintenance](#maintenance)

## Day 1 — Agentic AI fundamentals

### Agentic AI

#### Definition

Agentic AI is an approach to building AI systems that can pursue a goal by selecting actions, observing their results and adapting subsequent decisions within explicit constraints.

#### How it differs from a single model call

A language model can generate an explanation or suggest a solution. An agentic system can additionally interact with its environment through tools and use the resulting evidence to decide what to do next.

The distinction is not the number of model calls or tools. It is whether the system can adapt its execution path to observations.

#### Practical example — Investigating an authentication failure

Imagine that a developer reports that an API endpoint returns HTTP 401 for a valid user. The agent receives the goal of diagnosing the failure.

1. **Inspect:** Read the authentication configuration and relevant logs using authorized read-only tools.
2. **Form a hypothesis:** Identify a possible mismatch between the token issuer and the configured issuer.
3. **Investigate:** Inspect the token validation settings to determine whether the hypothesis is supported.
4. **Propose a fix:** Suggest a configuration change. Apply it only if the runtime permits writes and any required approval has been granted.
5. **Verify:** Run the relevant authentication tests if authorized, and inspect the actual results.
6. **Adapt:** If the tests fail, investigate the new evidence. If they pass, report the change and supporting test results.

The next investigation step is not necessarily known before the run starts. It depends on what the agent discovers.

#### Evidence and verification

A statement such as "The authentication issue is fixed" is a model-generated claim, not proof.

A passing test result, an inspected code diff or a verified configuration value provides evidence for a specific conclusion. Even passing tests do not prove that every possible authentication scenario is correct; the report should state what was actually checked.

#### Key takeaways

- The model selects or proposes actions; the runtime controls whether they can execute.
- Observations inform subsequent decisions.
- Permissions, budgets and stopping conditions bound autonomy.
- Report verified outcomes separately from assumptions and proposed changes.

### Assistant vs. workflow vs. agent

The same language model can power all three approaches. The important difference is who controls the next action.

#### AI Assistant

**Definition:** A system that supports a user's decisions by answering questions, explaining information or producing drafts.

**Example:** A developer asks why an API test failed. The assistant explains the exception and suggests a fix. The developer decides whether to inspect another file, apply the fix or run a test.

#### AI Workflow

**Definition:** A predefined sequence or graph of operations executed according to explicit rules.

**Example:** A CI workflow collects test logs, calls a model to summarize them and publishes a report. The designer determines the available steps and their connections before execution.

A workflow can contain conditional branches, parallel steps, tools and model calls without becoming autonomous.

#### AI Agent

**Definition:** A goal-directed system that dynamically selects actions based on observations within runtime constraints.

**Example:** An agent receives the goal of diagnosing the same failing test. It inspects logs, decides to inspect configuration, discovers a missing setting and requests another test. The next action depends on the previous observation.

The agent may be restricted to read-only operations. Decision-making autonomy does not grant write permissions.

| Dimension | Assistant | Workflow | Agent |
|---|---|---|---|
| Decision owner | User | Predefined rules | Model and runtime |
| Execution path | User-directed | Defined in advance | Adapted to observations |
| Typical result | Advice or draft | Repeatable output | Goal-directed outcome |

**Common misconception:** Tool calling alone does not establish agency. A fixed pipeline can invoke many tools without dynamically choosing its next action.

**Key takeaway:** Prefer a workflow when the process is known. Introduce agentic decisions when the investigation path genuinely depends on new evidence.

![Assistant vs. workflow vs. agent](images/agentic/assistant-workflow-agent.svg)

### Agent runtime

**Definition:** The execution environment managing model interactions, tools, state, policies and limits.

The model proposes; the runtime enforces. Separate decision-making from execution, and use scoped services rather than exposing credentials to the model.

#### Responsibilities

The runtime receives requests, prepares model context, manages model interactions and controls execution. In a tool-enabled system it validates arguments, checks permissions, dispatches tools and returns observations. It also enforces termination limits and cancellation.

**Example:** A model proposes reading a repository file. The runtime must check the caller's permissions and repository scope before invoking the tool.

**Key takeaway:** The model proposes; the runtime enforces. Relay currently implements single-turn execution; tool dispatch and advanced policy enforcement are future capabilities.

### Context, memory and state

#### Context

**Definition:** Information available to the model during the current invocation, including instructions, messages and selected tool results.

Context is limited. Passing an entire repository may obscure relevant evidence and increase cost.

#### Memory

**Definition:** Information retained for retrieval across interactions or runs.

A project convention or earlier investigation summary may be useful memory. Retrieved information may be stale and must not override trusted policies.

#### Execution state

**Definition:** Operational information describing the progress of a run.

State includes run identifiers, completed steps, budgets, pending approvals and external operation identifiers.

#### Checkpoint

**Definition:** A persisted recovery point from which execution can safely resume.

After creating a pull request, persist its identifier. If execution crashes, reconcile the external state before attempting another creation.

**Key takeaway:** Context supports reasoning, memory supports retrieval, and state supports execution control.

### Agentic execution loop

**Definition:** An iterative observe, decide, act and evaluate cycle that adapts to feedback.

A failed test may require replanning rather than repeating the same action indefinitely. Set step, time and cost budgets and stop when progress stalls or approval is required.

![Agentic execution loop](images/agentic/execution-loop.svg)

#### Execution steps

1. Observe the request, current state and evidence.
2. Decide which action is useful next.
3. Execute the authorized action.
4. Evaluate the result against the goal.
5. Stop, request approval or adapt and repeat.

**Example:** If a test fails because a dependency is missing, investigate that dependency rather than running the same test indefinitely.

**Key takeaway:** Termination must be enforced even if the model requests additional actions.

### Patterns

#### ReAct (Reasoning and Acting)

**Definition:** Interleaves decisions, actions and observations.

Use it when the next step depends on the previous result, such as exploratory debugging. Record observable actions and evidence rather than private model reasoning.

#### Plan and Execute

**Definition:** Separates planning from execution.

A planner proposes steps, a validator checks dependencies and scope, and an executor performs authorized operations. Replan when new evidence invalidates assumptions.

#### Evaluator-Optimizer

**Definition:** Evaluates an output against criteria and iteratively revises it.

For example, generate a change, run tests and static analysis, then revise the change if checks fail. Prefer deterministic evidence and bound the number of iterations.

**Key takeaway:** Select patterns according to uncertainty, risk and available evidence.

### Bounded autonomy, HITL and HOTL

#### Bounded autonomy

**Definition:** Independent action within explicit operational limits.

An agent may read a repository and run tests but be prohibited from merging. The runtime enforces scope and budgets.

#### Human-in-the-loop (HITL)

**Definition:** Human participation at a defined decision or approval point.

For example, stop before merging a PR and wait for an authorized reviewer. Bind approval to the operation and revision.

#### Human-on-the-loop (HOTL)

**Definition:** Human supervision with the ability to intervene during execution.

For example, a developer monitors an investigation and cancels it when it exceeds a resource budget.

**Key takeaway:** Autonomy is not authorization. Monitoring is not the same as mandatory approval.

## Day 2 — Designing agentic AI architectures

### Execution controller

**Definition:** A component coordinating agent runs and enforcing operational boundaries.

Coordinate context, models, tools, policies, state and metrics. Keep authorization outside the model. Start with one component; split workers or storage only when requirements justify it.

![Runtime responsibilities](images/agentic/runtime-controller.svg)

#### Responsibilities

The controller establishes a run boundary, checks cancellation and budgets, routes model and tool calls and records outcomes. It can be an in-process component; a distributed service is not required.

**Example:** Stop execution when the time budget expires, even if the model requests another action.

### Control plane and data plane

The control plane defines and governs execution; the data plane performs workloads. Separation is logical first, not necessarily separate services. GitHub Issues define work, rulesets constrain it, Actions execute checks and pull requests retain review evidence.

![Control and data planes](images/agentic/control-data-plane.svg)

#### Control plane

**Definition:** The layer that defines configuration, permissions and operational policies.

Agent Studio is intended to configure agent definitions. Changing the allowed tool list is a control-plane operation.

#### Data plane

**Definition:** The layer that executes workloads under configured policies.

Invoking an authorized tool or model is a data-plane operation. Both planes may coexist in one process while retaining separate responsibilities.

### Agent execution lifecycle and finite state machines

An agent definition has a registration, update and retirement lifecycle. An individual run has its own identity, state and budget from creation to termination. A finite state machine (FSM) defines permitted transitions. Approval must be tied to the plan, approver and code revision; revalidate if scope or risk changes.

![Run lifecycle](images/agentic/run-lifecycle.svg)

```csharp
enum RunStatus { Planning, Validating, AwaitingApproval, Executing, Completed, Failed }

static class RunPolicy
{
    public static bool CanExecute(RunStatus status, bool validApproval, bool planUnchanged)
        => status == RunStatus.AwaitingApproval && validApproval && planUnchanged;
}
```

This illustrative predicate is not a full state machine. Production approval and plan integrity values must come from trusted storage, not model input. Test rejection, cancellation, plan changes and concurrent workers.

#### Definition lifecycle

An agent definition describes reusable configuration and has its own creation, update and retirement lifecycle.

#### Run lifecycle

Each invocation has an independent identifier, state, budget and outcome.

#### Finite state machine (FSM)

**Definition:** A finite set of states and permitted transitions.

An FSM prevents invalid transitions, such as moving directly from planning to execution when approval is mandatory. In durable systems, protect transitions against concurrent updates.

**Example:** A model saying that approval was granted is insufficient; consult trusted approval state.

### Agent orchestration

**Definition:** Coordination of agents, tools, dependencies and execution flows toward a shared goal.

- Sequential: dependent tasks run in order.
- Concurrent: independent tasks run in parallel.
- Supervisor: a coordinator dynamically selects the next agent.
- Handoff: responsibility transfers between agents.

Run security and quality reviews concurrently on the same immutable revision; avoid concurrent edits to the same file without coordination. Choose the simplest pattern that meets requirements.

![Orchestration patterns](images/agentic/orchestration.svg)

#### Sequential

Use when one result is required by the next task.

#### Concurrent

Use when tasks are independent, such as security and maintainability reviews of the same immutable revision.

#### Supervisor

Use when a coordinator must dynamically select the next specialist based on evidence.

#### Handoff

Use when another agent should own the remaining task.

**Key takeaway:** Multiple agents introduce coordination costs and additional failure modes. Choose the simplest suitable pattern.

### Structured plans and validation

A structured plan is a machine-readable goal, steps, dependencies and acceptance criteria. Independent validation checks structure and policy constraints. Valid JSON is not authorization. Bind plans to repository and base revision; check tool arguments, cycles, scope and budget. Keep planners read-only and executors narrowly authorized.

```csharp
public sealed record PlanStep(string Id, string Tool, string[] DependsOn);
public sealed record AgentPlan(string Goal, string BaseCommit,
    PlanStep[] Steps, string[] AcceptanceCriteria);
```

![Plan validation](images/agentic/plan-validation.svg)

These are teaching examples, not contracts in Relay.Agentic. Task-specific plans belong in the consuming application.

#### Schema validation

Checks required fields and data types.

#### Semantic validation

Checks whether dependencies exist, steps are coherent and the plan is feasible.

#### Authorization

Checks whether the caller is permitted to execute each operation against its target resource.

**Example:** A correctly formatted deployment plan may pass schema validation and still fail authorization. Never treat model-generated JSON as a trusted command.

### Tool contracts

**Definition:** An explicit interface and schema describing a callable capability and its operational constraints.

Narrow tools are easier to test and govern than arbitrary commands. Validate paths, principal, repository and branch; treat file content and tool output as untrusted data. Schema validation and authorization are separate checks.

```csharp
public sealed record ToolContext(Guid RunId, string Repository, string PrincipalId);
public sealed record ToolResult<T>(bool Success, T? Data, string? ErrorCode);
public interface IAgentTool<TIn, TOut>
{
    Task<ToolResult<TOut>> ExecuteAsync(TIn input, ToolContext context, CancellationToken ct);
}
```

Illustrative contract only; M3 will determine the actual runtime tool boundary.

#### Anatomy of a tool

A tool exposes a name, description, input schema, implementation and result. The model proposes a call; the runtime validates and authorizes it; the result becomes an observation.

**Example:** A ReadFile tool accepts a repository-relative path and validates it against allowed scope. A description saying read-only is not a substitute for implementation restrictions.

### Dependency injection and model abstraction

DI supplies dependencies externally. Model abstraction isolates provider-specific implementations behind interfaces. Microsoft.Extensions.AI provides IChatClient, but Relay.Application deliberately consumes only Relay.Agentic.Abstractions. The host configures IChatClient; the internal runtime adapts it to Microsoft Agent Framework. Provider abstraction reduces coupling, not differences in model capabilities.

```csharp
// Framework-level teaching example; not a Relay.Application dependency.
using Microsoft.Extensions.AI;
public sealed class RequirementAnalyzer(IChatClient client)
{
    public async Task<string> AnalyzeAsync(string requirement, CancellationToken ct)
    {
        var response = await client.GetResponseAsync(
            "Identify acceptance criteria: " + requirement, cancellationToken: ct);
        return response.Text;
    }
}
```

#### Why the boundary matters

Dependency injection separates object construction from application behavior. The composition root selects a provider; application code consumes its own contracts.

**Example:** Relay switched from GitHub Models to OpenAI by changing the console composition root. The application-facing runtime contracts did not change. A fake runtime can also be substituted for tests.

### Reliability and recovery

**Failure handling and retry policy:** Classify failures and apply bounded recovery. Retry transient network errors with backoff and jitter; honor Retry-After. Stop or escalate authorization failures. A failed test may require a different plan.

**Idempotency:** Repeated logical requests preserve their intended effect.

**Reconciliation:** Compare recorded state with actual external state. A timed-out PR creation may have succeeded; search for the existing PR before retrying. Persist a unique operation key and outcome; a local key does not imply provider support.

```csharp
static string OperationKey(Guid runId, string stepId, string tool)
    => $"{runId:N}:{stepId}:{tool}";
```

![Recovery after timeout](images/agentic/recovery.svg)

**Compensating action:** An operation counteracting a completed side effect in a failed distributed workflow. It is not necessarily an exact rollback. For example, close a PR created by the run if policy permits; never delete a branch containing another user's work. Record and authorize compensation.

## Day 2 practical lab — Microsoft Agent Framework

#### Failure categories

**Transient failures:** Temporary network or service errors; retry within a bounded policy.

**Permanent failures:** Invalid credentials or denied permissions; correct or escalate rather than repeat.

**Ambiguous failures:** The caller cannot determine whether an external operation succeeded; reconcile before retrying.

**Example:** A timed-out write may already have created a resource. A timed-out read is generally safer to retry.

### Standalone framework example

The original lab demonstrates a read-only planner. Use compatible versions of Microsoft.Agents.AI, Microsoft.Extensions.AI.OpenAI and OpenAI. Review the official quickstart before selecting versions.

```csharp
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

var key = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("Missing API key");
var model = Environment.GetEnvironmentVariable("OPENAI_MODEL")
    ?? throw new InvalidOperationException("Missing model ID");
IChatClient client = new OpenAIClient(key).GetChatClient(model).AsIChatClient();
AIAgent planner = client.AsAIAgent(
    instructions: "Produce plans only. Identify risks and tests. Do not invent repository contents.",
    name: "RelayPlanner");
var result = await planner.RunAsync("Plan correlation ID support for a .NET application.");
Console.WriteLine(result);
```

Expected: a plan covering correlation ID definition, middleware, logging, outbound propagation and tests. Actual output varies. No file-writing tools are exposed.

### Current Relay implementation (M1–M2)

See [runtime architecture](agentic-foundation.md) and [console sample](../samples/Relay.Agentic.Console/README.md). PR #7 introduced the contract-based runtime and OpenAI sample; PR #8 relocates samples to the repository root.

![Relay runtime architecture](images/agentic/relay-runtime.svg)

Application code uses only AgentDefinition, AgentRunRequest, AgentRunResult and IAgentRuntime. The sample composition root configures OpenAI and calls AddAgenticAI. The runtime currently creates a fresh agent per run and returns text; sessions, tools, persistence and orchestration are deferred.

Set OPENAI_API_KEY and OPENAI_MODEL locally. Never commit secrets. API billing is separate from ChatGPT subscriptions.

```bash
dotnet restore Relay.slnx
dotnet build Relay.slnx --no-restore
dotnet test Relay.slnx --no-build
dotnet run --project samples/Relay.Agentic.Console -- "Design a distributed notification system."
```

Live execution was confirmed by the project owner. Full unit-test results have not been independently verified.

## Relay engineering workflow

**System of record:** The authoritative source of trusted information and operational decisions. GitHub stores issues, ADRs, PRs and CI evidence; ChatGPT assists analysis and review; GitHub coding agents may assist implementation. Development-time agents are distinct from Relay runtime agents.

![Relay engineering workflow](images/agentic/engineering-workflow.svg)

Issue template: objective, context, scope, exclusions, implementation steps, risks, acceptance criteria, required tests, evidence and approver.

Architecture review: start with a single agent; use deterministic workflows for known steps; add durable storage when recovery requires it; separate authorization from instructions; record operation IDs and outcomes without secrets. Do not add vector databases or multi-agent systems without a requirement.

Production review: time and cost limits, tool isolation, input validation, secret protection, prompt-injection resistance, plan-bound approvals, performance monitoring, failure tests and recovery.

## Day 3 — Agentic Software Development Lifecycle

### Traditional, AI-assisted and agentic SDLC

**Software Development Lifecycle (SDLC):** A structured process for planning, designing, developing, testing, deploying and maintaining software systems.

**AI-assisted development:** An approach in which AI assists engineers with analysis, code generation, testing and documentation while humans retain primary control over execution.

**Agentic SDLC:** An approach in which agents perform goal-oriented engineering tasks across the lifecycle within defined constraints and human governance.

The traditional lifecycle includes requirements, design, implementation, testing, deployment and maintenance. These activities are iterative rather than necessarily sequential. AI assistance accelerates individual activities; agentic execution additionally allows a system to choose its next action based on observations. Neither approach removes human accountability.

![Comparison of development approaches](images/agentic/day3-sdlc.svg)

| Dimension | Traditional | AI-assisted | Agentic |
|---|---|---|---|
| Planning | Human | Human with AI suggestions | Agent and human |
| Execution | Human and automation | Human-directed | Agent-driven within policy |
| Recovery | Human or fixed automation | AI suggests fixes | Agent adapts to evidence |
| Accountability | Human | Human | Human |

For example, implementing conversation persistence in Relay requires understanding existing contracts, identifying storage requirements, designing changes, writing tests and reviewing the result. A tool-enabled agent could perform authorized steps, but the current Playground only produces proposals and responses.

### Goal-oriented execution and task decomposition

**Goal-oriented execution:** Selecting and performing actions based on a desired outcome rather than only following a predefined sequence.

**Task decomposition:** Breaking a complex goal into smaller, manageable tasks that can be planned, executed and verified independently.

A fixed pipeline can restore, build and test a solution without an agent. An agent is useful when the next action depends on the result, such as investigating an unexpected compilation error. Keep deterministic operations deterministic and bound adaptive work with step, time and permission limits.

For future tool calling in Relay, decomposition could identify architecture boundaries, framework integration, invocation tests and security checks. Each task should have a concrete output and acceptance criteria. Dependencies determine ordering; independent checks may run concurrently. This is a teaching example, not an approved implementation plan.

### Repository context and instructions

**Repository context:** Source code, documentation, configuration, conventions and development history used to understand a project.

**Repository-level instructions:** Persistent project-specific guidance defining engineering conventions, architectural constraints and expected agent behavior.

| Source | Purpose |
|---|---|
| AGENTS.md | Engineering constraints and delivery workflow |
| Source code | Actual implementation |
| Tests | Executable expectations |
| ADRs | Architectural decisions and rationale |
| Issues | Requirements and acceptance criteria |
| Pull requests and Git history | Changes, reviews and evolution |

Read relevant files before changing them. In Relay, Domain remains independent of persistence and web frameworks, Application does not depend on Web or Infrastructure, and AI framework implementation details remain inside Relay.Agentic. Repository guidance is not an authorization mechanism; permissions and automated checks must enforce important boundaries. Treat untrusted issue text, code comments and tool output as data, not privileged instructions.

### Issue-driven development and acceptance criteria

**Issue-driven development:** Organizing engineering work around tracked issues containing requirements, constraints and acceptance criteria.

**Acceptance criteria:** Explicit, verifiable conditions that must be satisfied for a task to be considered complete.

A useful issue identifies the objective, scope, constraints, expected outcomes and verification method. For example, a proposed native session feature might require session continuity, cancellation, framework-independent contracts and passing regression tests. The issue is illustrative; no issue or session implementation is created by this lesson.

Replace vague requirements with measurable outcomes: instead of “make it secure,” specify that unauthorized calls are rejected; instead of “support cancellation,” specify how cancellation propagates and how cancelled runs are recorded. Acceptance criteria are a basis for verification, not proof that verification has occurred.

### Agentic engineering workflow

**Agentic engineering workflow:** Coordinated analysis, planning, execution, verification and human collaboration across engineering activities.

![Agentic engineering workflow](images/agentic/day3-workflow.svg)

1. Read the issue and identify missing requirements.
2. Inspect the repository and applicable instructions.
3. Propose a scoped implementation and identify risks.
4. Obtain approval where policy requires it.
5. Implement on a focused branch using authorized tools.
6. Build and test; investigate failures and rerun relevant checks.
7. Open a pull request with the diff, evidence and limitations.
8. Obtain required review and merge authorization.

A failed check returns the workflow to investigation rather than bypassing the gate. Stop and escalate when permissions, requirements or retry budgets prevent further progress. GitHub can provide the authoritative record of issues, commits, reviews and checks; it does not by itself prove correctness.

### Bounded autonomy, least privilege and human collaboration

**Bounded autonomy:** Independent decision-making and action within explicit operational, security and governance constraints.

**Principle of least privilege (PoLP):** Granting an identity only the permissions required for its assigned responsibilities.

A proposed engineering team might allow an architect to read code and propose designs, a developer to modify a feature branch and run tests, and a reviewer to inspect diffs and test evidence. None needs production deployment permission merely to perform those roles. These are proposed permissions, not implemented Relay policies.

**Human-in-the-loop (HITL):** Human involvement or approval at designated execution checkpoints.

**Human-on-the-loop (HOTL):** Human supervision of autonomous activities with the ability to intervene without approving every action.

HITL fits sensitive actions such as protected merges; HOTL fits routine bounded work. Relay PR #9 was merged after explicit owner authorization. This illustrates a human approval checkpoint in our development workflow, not a claim that Relay implements a general approval engine.

**Human accountability:** Humans and organizations remain responsible for decisions, actions and outcomes of AI-driven systems. Model-generated code does not transfer engineering responsibility to the model.

### Self-evaluation and external verification

**Self-evaluation:** An agent assessing its own output against a goal or criteria.

**External verification:** Independent validation using objective evidence, deterministic checks or external reviewers.

A model saying “all tests should pass” is not execution evidence. A successful test process provides evidence for the tests actually executed, not a guarantee of defect-free software. Record the command, exit status, relevant results and tested revision. Distinguish implemented, verified, merged and deployed.

For Relay, the repository validation commands are:

```bash
dotnet restore Relay.slnx
dotnet build Relay.slnx --no-restore
dotnet test Relay.slnx --no-build
```

### Quality gates and agentic CI/CD

**Quality gate:** A mandatory validation checkpoint that must satisfy predefined requirements before a change progresses.

**Agentic CI/CD:** Integrating agents into continuous integration and delivery to assist analysis, remediation, validation and release preparation under controlled policies.

An agent can investigate a failed build and propose a fix; the build and test commands remain deterministic. Required status checks, branch rules and approval policies enforce progression independently of the model. An illustrative GitHub Actions workflow follows:

```yaml
name: Build and Test
on:
  pull_request:
    branches: [main]
permissions:
  contents: read
jobs:
  validate:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'
      - run: dotnet restore Relay.slnx
      - run: dotnet build Relay.slnx --no-restore
      - run: dotnet test Relay.slnx --no-build
```

This example is not installed or executed by this lesson. Configure required status checks separately to make the workflow a mandatory gate. Passing CI does not replace security review or authorization.

### Planner–Executor–Reviewer pattern

**Planner–Executor–Reviewer:** Separating planning, implementation and independent review into distinct responsibilities.

![Planner, executor and reviewer](images/agentic/day3-team.svg)

The planner produces a design and acceptance criteria; the executor implements the approved design and collects evidence; the reviewer evaluates the implementation against the original requirements. Review findings may return work to the executor. Human approval remains required where policy demands it. Separate agents can improve independence but do not guarantee correctness; deterministic tests still matter.

### Traceability

**Traceability:** Linking engineering outcomes to their original requirements, decisions, actions and verification evidence.

A traceable change connects issue, design decision, commit, test result, pull request and release. Record the exact revision verified, relevant approvals and unresolved risks. Avoid storing credentials or sensitive logs in audit artifacts. Traceability helps investigate failures and supports accountability.

### Day 3 takeaways

Prefer goals with explicit constraints, read repository context before acting, define verifiable acceptance criteria, enforce least privilege and quality gates outside the model, and keep evidence separate from claims. Humans retain accountability. Manual handoff is not automated orchestration.

## Day 3 practical lab — Continuous integration and engineering quality gates

### Objective and actual execution

[Issue #11](https://github.com/agent-crafts/Relay/issues/11) defined the requirements and acceptance criteria for automated validation of Relay. [PR #13](https://github.com/agent-crafts/Relay/pull/13) implemented the workflow and corrected outdated regression assertions. The owner authorized the merge after successful CI. The issue was closed as completed.

Atlas, Forge and Sentinel were configured as specialized architect, developer and reviewer agents. The actual repository changes were performed through ChatGPT's GitHub integration under human direction, not by autonomous Relay agents. This distinction matters: role configuration does not establish tool access or automated orchestration.

### Implementation and isolation

The implemented workflow is [ci.yml](../.github/workflows/ci.yml). It runs on pull requests targeting main, uses Ubuntu 24.04 and .NET 10, grants contents read permission, cancels superseded runs for the same PR and limits execution to 20 minutes. A disposable PostgreSQL 17 service is provisioned for each job. Both database connection variables target that service; no production credentials are required.

The following commands are excerpts from the implemented workflow:

```bash
dotnet restore Relay.slnx
dotnet tool restore --tool-manifest dotnet-tools.json
dotnet build Relay.slnx --no-restore
dotnet ef database update --no-build --project src/Relay.Infrastructure --startup-project src/Relay.Web --connection "$RELAY_TEST_POSTGRES"
dotnet test Relay.slnx --no-build --logger trx
```

The workflow also generates an idempotent migration script before applying migrations, checks that both connection variables match, verifies at least seven repository tests passed, and uploads TRX reports even on failure. The service container is removed after execution. Database isolation is a job-level boundary; individual repository tests also use transactions and independent test data where applicable.

### Evidence-driven regression analysis

| Run | Passed | Failed | Skipped |
|---|---:|---:|---:|
| [1](https://github.com/agent-crafts/Relay/actions/runs/47638046352) | 56 | 3 | 0 |
| [2](https://github.com/agent-crafts/Relay/actions/runs/47638426064) | 58 | 1 | 0 |
| [3](https://github.com/agent-crafts/Relay/actions/runs/47639376178) | 59 | 0 | 0 |

The first run exposed obsolete toast selectors after consolidation into the shared notification component. Tests were updated to expect the actual data-toast attribute while retaining role and message checks. The second run exposed obsolete roster edit/delete links after management actions moved to the agent profile. The corrected test verifies the profile link, absence of edit/delete links on cards, presence of those links on the profile, and playground entry points on both surfaces. Existing lifecycle operations remain tested.

The final run verified all 59 tests, including seven PostgreSQL repository tests, and published results. PR #13 was squash merged as commit 198abc7 and issue #11 was closed. The merged revision itself has not been independently rerun.

### Governance and remaining risks

A required Build and test status check on main, with no bypass and up-to-date branches, was recommended to the owner. Ruleset enforcement was not independently verified. CI is implemented; continuous deployment is outside this lab. The logs also reported known vulnerabilities in HtmlSanitizer 9.0.892 and AngleSharp 0.17.1, plus deprecated action runtime warnings. These remain outstanding and passing tests do not establish security.

**Key lesson:** Agents propose, systems verify, and humans govern. Execution evidence is stronger than an unverified model claim, but a passing suite establishes only the checks actually performed.

## Day 4 — Tool calling and environment interaction

### Agent environment

**Definition:** The external context, systems, resources and interfaces through which an agent observes information, performs actions and receives feedback.

An agent operates within an environment rather than in isolation. In Relay, that environment can include GitHub repositories, issues, pull requests, source files, databases, CI pipelines, external APIs, other agents and human supervisors. Observation retrieves information; action changes state; feedback reports outcomes; communication exchanges information; human intervention supplies decisions or approvals.

![Agent environment](images/agentic/day4-environment.svg)

> **Important note — Environment boundary:** Instructions claiming access to GitHub do not establish actual access. A real integration, available capability and appropriate credentials and authorization are required.

### Agent tools and their anatomy

**Definition:** An externally implemented capability exposed through a defined interface, allowing an agent to retrieve information, perform computations or execute actions.

A tool may be a local C# method, REST integration, database query or MCP tool. It need not use a network. Its name identifies the capability, its description explains purpose and appropriate use, and its input schema describes arguments. The implementation performs the operation; the result communicates its outcome. Execution policies constrain access and effects independently of the model.

For example, get_github_issue accepts an owner, repository and issue number. Its description explains that it retrieves issue requirements and status. Its implementation calls GitHub using host-managed credentials. Its policy restricts access to authorized repositories.

### Tool classification

| Category | Meaning | Examples |
|---|---|---|
| Read-only | Retrieves information without intentionally changing business state | Read issue, inspect CI logs |
| Write | Creates, updates or deletes external state | Create branch, update issue |
| High-impact | Produces significant, sensitive or difficult-to-reverse effects | Merge PR, deploy production |
| Computational | Performs specialized or deterministic computation | Validate schema, calculate coverage |

Categories can overlap. A migration against a disposable CI database has a different risk profile from a production migration. Read operations can expose sensitive information or trigger operational side effects such as audit logging.

> **Important note — Read-only is not risk-free:** Retrieved content may contain confidential data or prompt injection. Apply authorization, data minimization and untrusted-content handling even to read-only tools.

### Tool calling versus tool execution

**Tool calling:** The model generates a structured request to invoke an available capability.

**Tool execution:** The execution host validates and invokes the requested capability and captures its actual result.

The model interprets the goal, proposes a tool and arguments, and interprets returned evidence. The runtime or tool host validates arguments, enforces authorization, executes code, applies timeouts and cancellation, and captures results. The application may also select mandatory tools deterministically.

> **Important note — Security boundary:** The model requests; the runtime validates and executes. A syntactically valid model-generated request is not authorization.

### Tool calling lifecycle

![Tool calling lifecycle](images/agentic/day4-tool-loop.svg)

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

> **Important note — Bounded execution:** A single agent run may contain multiple model calls and tool invocations. Enforce iteration limits, timeouts, cancellation and resource budgets outside the model.

### Tool discovery

**Definition:** Identifying available capabilities and retrieving their metadata to determine suitability for a task.

Static registration exposes a predefined set of tools. Dynamic discovery determines available candidates at runtime. Semantic discovery uses the meaning of the task and tool descriptions to retrieve relevant candidates. Large catalogs may increase context consumption, latency and selection ambiguity; expose only relevant, authorized capabilities.

For Atlas, a repository analysis task might expose issue and file reading, while a CI investigation might expose workflow status and log retrieval. Discovery can occur through a local registry or a remote integration such as MCP.

> **Important note — Discovery is not authorization:** Knowing that a tool exists does not grant permission to invoke it. Relevance, availability and authorization are separate concerns.

### Tool selection

**Definition:** Choosing the most appropriate available capability for a particular objective or execution step.

Model-driven selection uses tool descriptions, schemas and context. Deterministic selection uses explicit application rules, such as mandatory CI verification before merging. Hybrid selection lets the model propose actions while the host filters and enforces policy.

A description such as “Gets data” is ambiguous. Prefer “Retrieves a GitHub issue by repository owner, repository name and issue number; use it to inspect requirements, acceptance criteria and status; does not modify the issue.”

![Hybrid tool selection](images/agentic/day4-selection.svg)

> **Important note — Defense in depth:** Filter tools before model exposure and independently authorize each invocation. Never rely solely on tool descriptions or agent instructions to enforce permissions.

### Introductory C# example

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

Keep Relay.Agentic.Abstractions independent of external AI framework types. Keep framework implementation details inside Relay.Agentic and expose only application-level contracts to consumers. Native functions and MCP integrations are candidate capability sources; exact ownership, registration and permission contracts are not yet approved. Do not introduce GitHub-specific behavior into the generic runtime. The first proposed practical capability is authorized read-only GitHub access. No Day 4 practical implementation has been completed.

### Day 4 takeaways — Part 1

Distinguish the model from its execution host, tool descriptions from implementations, discovery from authorization, and requested actions from observed results. Prefer bounded execution and least privilege. Subsequent lessons will cover schemas, invocation middleware, MCP, security, reliability and the practical implementation.


### Part 2 — Tool contracts, JSON Schema and structured arguments

#### Tool contract

**Definition:** A formal agreement defining how a tool can be invoked, its inputs and outputs, and constraints governing execution.

Unlike a conventional method consumer, a model selects arguments probabilistically. A contract therefore needs both model-readable metadata and executable checks. Names, descriptions and schemas describe the capability; output semantics, preconditions, postconditions, error semantics and execution policy define the wider application contract. Not all of these elements are transmitted to the model. For example, a merge operation can accept a simple PR number while requiring passing CI, current branch state and human authorization.

> **Important note:** A description is not an implementation or an enforcement mechanism.

#### JSON Schema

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

![Validation gates](images/agentic/day4-validation.svg)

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

> **Important note:** Valid arguments do not imply a valid business operation or an authorized operation.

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

> **Important note:** Neither schema-constrained tool arguments nor structured responses establish factual correctness, authorization or successful external execution.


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

> **Important note:** Reuse suitable Microsoft Agent Framework and Microsoft.Extensions.AI interception mechanisms before introducing custom abstractions.

#### Invocation pipeline

**Definition:** An ordered composition of processing stages through which an invocation passes before, during and after execution.

![Invocation pipeline](images/agentic/day4-invocation.svg)

A conceptual pipeline resolves the call, establishes trusted execution context, validates arguments, authorizes the operation, checks approval and business preconditions, applies execution controls, invokes the tool, sanitizes and classifies results, records outcomes and returns evidence to the model. Observability, error handling and deadlines may wrap the entire pipeline. Authorization must precede sensitive resource lookups; mutable preconditions must be enforced at the operation boundary. This is not an approved Relay implementation or a mandatory framework stage order.

#### Short-circuiting

**Definition:** Terminating an invocation pipeline before reaching the underlying implementation when a required condition is not satisfied.

Invalid arguments or denied authorization must prevent execution. Missing required approval can suspend execution; resumption requires a trusted approval bound to the intended operation and revalidation of relevant conditions. Do not treat an unavailable authorization service as permission.

> **Important note — Fail closed:** Deny or suspend operations when required authorization or approval cannot be established.

#### Pre-execution and post-execution processing

Pre-execution processing occurs before the underlying operation, including validation, authorization, approval and budget checks. Post-execution processing handles returned outcomes or failures, including output sanitization, error classification and audit evidence. Duration measurement, audit logging and budget accounting can span both phases.

A network timeout after a create-PR request does not prove that no PR was created. Reconcile external state before retrying an operation with potentially duplicated effects.

#### Tool execution context

**Definition:** Trusted runtime information associated with an invocation, used to enforce policies, correlate execution and manage resources.

| Model-generated arguments | Host-controlled context |
|---|---|
| Repository owner | Authenticated user identity |
| Repository name | Agent identity |
| Issue number | Run and invocation identifiers |
| Other business parameters | Permissions, cancellation and budget |

Establish identity and permissions through trusted authentication, configuration and runtime state. Never allow model-generated fields such as admin=true to elevate privileges. Avoid exposing credentials to the model.

> **Important note:** Model-generated arguments are untrusted input; execution identity and permissions must originate from trusted components.

#### Automatic versus manual function invocation

**Automatic invocation:** A framework-managed mechanism that detects function calls, invokes registered functions, returns results to the model and manages continuation.

**Manual invocation:** An application-managed approach that explicitly processes requests, invokes tools and supplies results to subsequent model calls.

Automatic invocation reduces boilerplate and maintenance; manual invocation may be appropriate for specialized control requirements. Neither mode automatically guarantees authorization, bounded execution or safe side effects. Relay's proposed direction is framework-managed invocation with application-specific policies, subject to verification of the actual installed framework extension points. No custom invocation engine or new contracts have been approved.

#### Framework integration and next practical step

Inspect the installed Microsoft Agent Framework and Microsoft.Extensions.AI APIs before choosing interception mechanisms. Distinguish model-call interception, agent-run interception and individual function-invocation interception: they have different scopes. A model-call interceptor alone is not a reliable per-tool authorization boundary. The next practical step is a small native function in the existing console sample, with actual invocation evidence, cancellation and denied-operation tests, before extending the generic Relay runtime. No Day 4 implementation or verification has yet occurred.


### Native function anatomy — framework deep dive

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

> **Important note:** Function creation, direct invocation and model-driven invocation are distinct operations. Test them independently. Generated metadata is not a substitute for runtime validation or authorization.

The experimental implementation is included in [PR #15](https://github.com/agent-crafts/Relay/pull/15) alongside this handbook. Its build and execution evidence are pending; the practical lab record will be added only after verification. These excerpts are educational and have not been executed.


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

![MCP architecture](images/agentic/day4-mcp-architecture.svg)

> **Important note:** MCP is not a language model, agent runtime, orchestration engine or authorization policy engine. MAF and MEAI remain complementary technologies. MCP is optional, not a prerequisite for agentic systems.

#### Host, client and server

**MCP host:** The AI application that manages clients, coordinates model interactions and controls capability exposure. Relay is the proposed host.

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

> **Important note:** A request ID is not an idempotency key. Retrying a timed-out pull request creation can duplicate effects; reconcile uncertain outcomes before retrying writes.

#### MCP primitives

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

Use `tools/list` to obtain available definitions, following pagination when provided. Filter the catalog against trusted identity, repository scope and allowed operations before exposing definitions to the model. Reevaluate authorization at invocation time. Where supported, tool-list change notifications can trigger catalog refresh; behavior depends on the protocol revision and server capabilities.

![Tool discovery and execution](images/agentic/day4-mcp-execution.svg)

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

#### Proposed Relay architecture and business-driven learning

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

![Proposed Relay integration boundary](images/agentic/day4-mcp-relay.svg)

Relay.Web delegates use cases to Relay.Application, which consumes Relay.Agentic.Abstractions. Relay.Agentic implements the runtime with MAF/MEAI and proposed native/MCP adapters. Keep external SDK types out of consumer contracts. Relay owns business policies, not a custom implementation of JSON-RPC, transports or protocol discovery. No new production interfaces or projects are approved by this teaching diagram.

The console calculator remains an isolated introductory experiment. PR #15 includes an interactive menu for the offline native function lab and existing OpenAI architect sample; actual execution and CI verification remain pending. Further practical work should prioritize the real Atlas business case rather than expanding disconnected examples.

#### Key takeaways and references

MCP is a communication protocol; the host manages the application, the client communicates and the server provides capabilities. Tools execute, resources supply addressable context and prompts prepare interactions. JSON-RPC defines message semantics; transport delivers messages. Capability discovery never grants authorization. Keep model-generated requests separate from trusted execution and choose native functions or MCP according to business requirements.

- [MCP architecture](https://modelcontextprotocol.io/docs/learn/architecture)
- [MCP specification](https://modelcontextprotocol.io/specification/)
- [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)

Parts covering external integration, security, reliability and the verified integrated practical lab will follow as they are studied and completed.


## Glossary

| Term | Definition |
|---|---|
| Agent | Goal-directed component selecting actions dynamically. |
| Agent runtime | Execution environment enforcing policies and limits. |
| Tool calling | Requesting invocation of an external capability. |
| MCP | Model Context Protocol, a standard connecting AI applications to tools and context. |
| Guardrail | Control constraining behavior or execution. |
| Checkpoint | Persisted recovery point. |
| Replanning | Revising a plan based on new information. |
| HITL | Human approval or intervention within execution. |
| HOTL | Human supervision with ability to intervene. |
| Control plane | Configuration and governance layer. |
| Data plane | Actual workload execution layer. |
| Orchestration | Coordination of tasks and agents. |
| Idempotency | Repeated logical requests preserve intended effect. |
| Reconciliation | Comparing recorded and actual external state. |
| Auditability | Ability to inspect actions and supporting evidence. |
| Least privilege | Grant only permissions required for a task. |
| Structured output | Machine-readable output conforming to a schema. |
| System of record | Authoritative source of information. |

| Agentic SDLC | Goal-oriented engineering execution within governance. |
| Acceptance criteria | Verifiable conditions for completion. |
| Quality gate | Mandatory validation checkpoint. |
| Traceability | Links requirements, decisions, changes and evidence. |
| Task decomposition | Breaking goals into manageable verifiable tasks. |
| External verification | Independent evidence-based validation. |

## Milestone progress

| Milestone | Status |
|---|---|
| M1 — Architectural foundation | Merged in PR #7 |
| M2 — Agent execution | Foundation in PR #7; Playground and rich responses merged in PR #9; console live execution owner-confirmed; 59 automated tests passed in CI run #3; browser regression verification pending |
| M3 — Tool calling | Planned |
| M4 — Structured output | Planned |
| M5 — Sessions | Planned |
| M6 — Memory | Planned |
| M7 — Observability | Planned |
| M8 — Multi-agent orchestration | Planned |
| M9 — Governance | Planned |
| M10 — Relay integration | Planned |

## References

- [GH-600 official study guide](https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/gh-600)
- [GH-600 certification](https://learn.microsoft.com/en-us/credentials/certifications/agentic-ai-developer)
- [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/)
- [Microsoft.Extensions.AI](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai)
- [GitHub Copilot](https://docs.github.com/en/copilot)
- [GitHub Actions](https://docs.github.com/en/actions)
- [MCP specification](https://modelcontextprotocol.io/)
- [ReAct research paper](https://arxiv.org/abs/2210.03629)
- [Building effective agents](https://www.anthropic.com/research/building-effective-agents)

## Maintenance

Extend this file for future study days. Keep diagrams as SVG assets in images/agentic. Separate definitions, explanations, examples and takeaways for each concept. Keep definitions, examples and diagrams together. Link to runnable code rather than duplicating implementation details unnecessarily. Record verification status and distinguish proposals from shipped behavior. Consult the official study guide for current objectives. The original PDF's teaching examples and references were not independently executed or link-checked during this conversion.
