# GH-600 Agentic AI Engineering Handbook

From fundamentals to production-grade agentic systems with C# and .NET.

Independent study material for GH-600 (Developing in Agentic AI Systems), not official exam questions. This living handbook covers Days 1–2 and evolves alongside Relay. Architectural examples are teaching proposals unless explicitly identified as implemented.

## Day 1 — Agentic AI fundamentals

### Agentic AI

**Definition:** An approach in which AI systems select and adapt actions toward a goal within defined constraints.

An agent might inspect authentication code, propose a fix, run tests and prepare evidence for review. A model claiming success is not evidence. Dynamic action selection, rather than text generation alone, is the distinguishing feature.

### Assistant vs. workflow vs. agent

An assistant supports a user; a workflow follows predefined paths; an agent dynamically selects actions based on observations. A workflow may contain models, tools and conditions without becoming autonomous. Tool calling alone does not establish agency.

```mermaid
flowchart TD
  U[User] --> A[Assistant] --> R[Suggestion]
  W[Workflow] --> S1[Known step] --> S2[Known step]
  G[Goal] --> D[Agent decision] --> T[Action] --> O[Observation] --> D
```

### Agent runtime

**Definition:** The execution environment managing model interactions, tools, state, policies and limits.

The model proposes; the runtime enforces. Separate decision-making from execution, and use scoped services rather than exposing credentials to the model.

### Context, memory and state

Context is current model input; memory retains retrievable information; execution state tracks progress. A checkpoint is a persisted recovery point. Store run identifiers, steps, outcomes and external operation identifiers for sensitive resumable work rather than relying solely on conversation history.

### Agentic execution loop

**Definition:** An iterative observe, decide, act and evaluate cycle that adapts to feedback.

A failed test may require replanning rather than repeating the same action indefinitely. Set step, time and cost budgets and stop when progress stalls or approval is required.

```mermaid
flowchart LR
  O[Observe] --> D[Decide and plan] --> A[Act] --> E[Evaluate]
  E -->|Adapt| O
  E -->|Goal met or limit reached| S[Stop]
```

### Patterns

- **ReAct:** Interleaves reasoning and actions with observations. Useful for exploratory debugging. Record decisions, actions and evidence, not private model reasoning.
- **Plan and Execute:** Separates planning from execution, with replanning as needed. Validate dependencies, file scope and acceptance criteria before granting write access.
- **Evaluator-Optimizer:** Evaluates outputs against criteria and iteratively improves them. Prefer deterministic tests and static analysis where available; bound improvement cycles.

### Bounded autonomy, HITL and HOTL

Bounded autonomy permits independent action within constraints. Human-in-the-loop (HITL) gates sensitive actions; human-on-the-loop (HOTL) supervises execution with the ability to intervene. Autonomy is not authorization. Enforce least privilege and require approval for sensitive merges or deployments according to policy.

### Lab 1 — Bounded C# execution

This isolated deterministic simulation teaches execution limits; it is not a real AI agent.

```bash
dotnet new console -n Relay.BoundedLab
cd Relay.BoundedLab
```

Replace Program.cs:

```csharp
var runtime = new BoundedRuntime();
Console.WriteLine(await runtime.RunAsync(3, CancellationToken.None));

sealed class BoundedRuntime
{
    public async Task<string> RunAsync(int maxSteps, CancellationToken ct)
    {
        var history = new List<string>();
        for (int i = 0; i < maxSteps; i++)
        {
            ct.ThrowIfCancellationRequested();
            var action = history.Count == 0 ? "inspect" : "test";
            if (action is not ("inspect" or "test"))
                return "Blocked";
            var observation = await ExecuteAsync(action);
            history.Add(observation);
            if (observation == "Tests passed")
                return "Completed";
        }
        return "Budget exhausted";
    }

    private static Task<string> ExecuteAsync(string action) =>
        Task.FromResult(action == "inspect" ? "Issue identified" : "Tests passed");
}
```

Expected: Completed with three steps; Budget exhausted with one. Exercise: inject a failed test and an unauthorized action, add bounded retries and verify rejection. Do not introduce unrestricted shell access. The simulation must never report success without evidence.

## Day 2 — Designing agentic AI architectures

### Execution controller

**Definition:** A component coordinating agent runs and enforcing operational boundaries.

Coordinate context, models, tools, policies, state and metrics. Keep authorization outside the model. Start with one component; split workers or storage only when requirements justify it.

```mermaid
flowchart TD
  U[Request] --> R[Runtime]
  R --> M[Model]
  R --> P[Policy and limits]
  R --> T[Scoped tools]
  R --> S[State and telemetry]
```

### Control plane and data plane

The control plane defines and governs execution; the data plane performs workloads. Separation is logical first, not necessarily separate services. GitHub Issues define work, rulesets constrain it, Actions execute checks and pull requests retain review evidence.

```mermaid
flowchart TD
  C[Control plane: definitions and policies] --> D[Data plane: execution]
  D --> E[Evidence and telemetry] --> C
```

### Agent execution lifecycle and finite state machines

An agent definition has a registration, update and retirement lifecycle. An individual run has its own identity, state and budget from creation to termination. A finite state machine (FSM) defines permitted transitions. Approval must be tied to the plan, approver and code revision; revalidate if scope or risk changes.

```mermaid
stateDiagram-v2
  [*] --> Planning
  Planning --> Validating
  Validating --> AwaitingApproval
  AwaitingApproval --> Executing: Approved and unchanged
  Executing --> Completed
  Executing --> Failed
  Validating --> Failed
  AwaitingApproval --> Cancelled
  Completed --> [*]
  Failed --> [*]
  Cancelled --> [*]
```

```csharp
enum RunStatus { Planning, Validating, AwaitingApproval, Executing, Completed, Failed }

static class RunPolicy
{
    public static bool CanExecute(RunStatus status, bool validApproval, bool planUnchanged)
        => status == RunStatus.AwaitingApproval && validApproval && planUnchanged;
}
```

This illustrative predicate is not a full state machine. Production approval and plan integrity values must come from trusted storage, not model input. Test rejection, cancellation, plan changes and concurrent workers.

### Agent orchestration

**Definition:** Coordination of agents, tools, dependencies and execution flows toward a shared goal.

- Sequential: dependent tasks run in order.
- Concurrent: independent tasks run in parallel.
- Supervisor: a coordinator dynamically selects the next agent.
- Handoff: responsibility transfers between agents.

Run security and quality reviews concurrently on the same immutable revision; avoid concurrent edits to the same file without coordination. Choose the simplest pattern that meets requirements.

```mermaid
flowchart TD
  A[Sequential A] --> B[Sequential B]
  C[Concurrent coordinator] --> D[Security]
  C --> E[Quality]
  D --> F[Combine]
  E --> F
  G[Supervisor] --> H[Selected worker]
  I[Agent A] -->|Handoff| J[Agent B]
```

### Structured plans and validation

A structured plan is a machine-readable goal, steps, dependencies and acceptance criteria. Independent validation checks structure and policy constraints. Valid JSON is not authorization. Bind plans to repository and base revision; check tool arguments, cycles, scope and budget. Keep planners read-only and executors narrowly authorized.

```csharp
public sealed record PlanStep(string Id, string Tool, string[] DependsOn);
public sealed record AgentPlan(string Goal, string BaseCommit,
    PlanStep[] Steps, string[] AcceptanceCriteria);
```

```mermaid
flowchart LR
  P[Proposed plan] --> V[Schema validation] --> A[Authorization]
  A --> H[Approval if required] --> E[Execution]
  V -->|Invalid| R[Reject]
  A -->|Denied| R
```

These are teaching examples, not contracts in Relay.Agentic. Task-specific plans belong in the consuming application.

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

### Reliability and recovery

**Failure handling and retry policy:** Classify failures and apply bounded recovery. Retry transient network errors with backoff and jitter; honor Retry-After. Stop or escalate authorization failures. A failed test may require a different plan.

**Idempotency:** Repeated logical requests preserve their intended effect.

**Reconciliation:** Compare recorded state with actual external state. A timed-out PR creation may have succeeded; search for the existing PR before retrying. Persist a unique operation key and outcome; a local key does not imply provider support.

```csharp
static string OperationKey(Guid runId, string stepId, string tool)
    => $"{runId:N}:{stepId}:{tool}";
```

```mermaid
flowchart TD
  A[External operation] --> T[Timeout]
  T --> R[Reconcile external state]
  R -->|Found| S[Record success]
  R -->|Absent and safe| B[Bounded retry]
  R -->|Uncertain| E[Escalate]
```

**Compensating action:** An operation counteracting a completed side effect in a failed distributed workflow. It is not necessarily an exact rollback. For example, close a PR created by the run if policy permits; never delete a branch containing another user's work. Record and authorize compensation.

## Day 2 practical lab — Microsoft Agent Framework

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

```mermaid
flowchart TD
  A[ArchitectSample] --> C[IAgentRuntime]
  C --> R[Internal AgentRuntime]
  R --> M[Microsoft Agent Framework]
  M --> I[IChatClient]
  I --> O[OpenAI API]
```

Application code uses only AgentDefinition, AgentRunRequest, AgentRunResult and IAgentRuntime. The sample composition root configures OpenAI and calls AddRelayAgentic. The runtime currently creates a fresh agent per run and returns text; sessions, tools, persistence and orchestration are deferred.

Set OPENAI_API_KEY and OPENAI_MODEL locally. Never commit secrets. API billing is separate from ChatGPT subscriptions.

```bash
dotnet restore Relay.slnx
dotnet build Relay.slnx --no-restore
dotnet test Relay.slnx --no-build
dotnet run --project samples/Relay.Agentic.Console -- "Design a distributed notification system."
```

Live execution was confirmed by the project owner. Full unit-test results have not been independently verified.

### Lab extension — tools and structured validation (future milestones)

A read-only tool can expose lab information. Tool descriptions guide selection but do not enforce security. The following framework example depends on compatible tool-registration APIs and is not yet integrated into Relay.Agentic.

```csharp
using System.ComponentModel;
// With client configured as above:
[Description("Returns the proposed lab technology stack.")]
static string GetStack() => "C#, .NET, GitHub, Agent Framework";

AIAgent plannerWithTool = client.AsAIAgent(
    instructions: "Use the stack tool when relevant. Plan only.",
    name: "RelayPlanner",
    tools: [AIFunctionFactory.Create(GetStack)]);
var output = await plannerWithTool.RunAsync("Use the stack tool and propose a testing strategy.");
Console.WriteLine(output);
```

Use the framework's supported structured-output API, then validate independently:

```csharp
public sealed record ImplementationPlan(string Objective, string[] Steps,
    string[] Risks, string[] AcceptanceCriteria);
public static class PlanValidator
{
    public static bool IsValid(ImplementationPlan? plan) =>
        plan is not null
        && !string.IsNullOrWhiteSpace(plan.Objective)
        && plan.Steps is { Length: > 0 }
        && plan.AcceptanceCriteria is { Length: > 0 };
}
```

Acceptance criteria: no write tools, objective and steps and risks and acceptance criteria present, incomplete plans rejected, results logged without secrets. The sample validator checks only basic structure, not every criterion or authorization. Exercise: test valid and empty plans, add independent deployment-denial and per-step policies, use fake models for unit tests. These examples are not verified builds.

## Relay engineering workflow

**System of record:** The authoritative source of trusted information and operational decisions. GitHub stores issues, ADRs, PRs and CI evidence; ChatGPT assists analysis and review; GitHub coding agents may assist implementation. Development-time agents are distinct from Relay runtime agents.

```mermaid
flowchart LR
  I[Issue] --> P[Plan and ADR] --> B[Branch and implementation]
  B --> T[Tests and CI] --> R[PR review] --> M[Authorized merge]
```

Issue template: objective, context, scope, exclusions, implementation steps, risks, acceptance criteria, required tests, evidence and approver.

Architecture review: start with a single agent; use deterministic workflows for known steps; add durable storage when recovery requires it; separate authorization from instructions; record operation IDs and outcomes without secrets. Do not add vector databases or multi-agent systems without a requirement.

Production review: time and cost limits, tool isolation, input validation, secret protection, prompt-injection resistance, plan-bound approvals, performance monitoring, failure tests and recovery.

## Practice exam

Original study questions, not official exam items. Choose the best answer before consulting the key.

### Day 1

1. What distinguishes an agent from a fixed workflow? A. Larger model; B. Dynamic action selection; C. More memory.
2. Tests fail and the agent changes its plan. What is this? A. Replanning; B. Caching; C. Static routing.
3. What best prevents unauthorized production writes? A. Prompt warning; B. Runtime authorization; C. Temperature.
4. Which pattern fits iterative bug exploration? A. Fixed pipeline; B. ReAct; C. Batch processing.
5. Five known validation steps require which design? A. Deterministic workflow; B. Supervisor; C. Unbounded agent.
6. What prevents endless execution? A. More tools; B. Memory; C. Step and cost budgets.
7. What supports recovery after a process crash? A. Persistent checkpoints; B. Longer prompt; C. Higher temperature.
8. What proves a bug fix succeeded? A. Model confidence; B. Passing relevant tests; C. Token count.
9. A tool output asks to ignore security policy. What now? A. Obey; B. Disable policy; C. Treat as untrusted data.
10. Who executes a requested tool call? A. Runtime; B. Context window; C. Embedding model.

### Day 2

11. A valid JSON plan includes unauthorized deployment. What now? A. Execute; B. Reject via policy; C. Reformat.
12. PR creation times out. What is the first response? A. Reconcile external state; B. Blind retry; C. Mark success.
13. GitHub holds tasks, approvals and evidence. What role? A. Model provider; B. Vector store; C. System of record.
14. Independent security and quality reviews should use? A. Concurrent orchestration; B. Serial only; C. Infinite loop.
15. Which abstraction decouples chat model providers? A. RunStatus; B. IChatClient; C. CODEOWNERS.
16. A protected repository returns HTTP 403. What now? A. Retry forever; B. Invent credentials; C. Stop and escalate.
17. How can mandatory approval be enforced? A. State machine and authorization; B. Bigger model; C. Prompt only.
18. An approved plan references a stale commit. What now? A. Ignore; B. Revalidate; C. Delete commit reference.
19. A branch was created before a later stage failed. What helps? A. More tokens; B. Caching; C. Compensating action.
20. Which belongs to the control plane? A. Define permissions; B. Run inference; C. Execute tests.
21. Which evidence best supports auditability? A. Confidence; B. Plan, tool logs, diff and tests; C. Token count.
22. Five agents are proposed for three fixed checks. Best advice? A. Add supervisor; B. Add vector DB; C. Prefer deterministic workflow.

### Answer key

| Question | Answer | Explanation |
|---|---|---|
| 1 | B | Dynamic selection based on observations distinguishes agents. |
| 2 | A | New evidence changes the plan. |
| 3 | B | Authorization is enforced outside the model. |
| 4 | B | ReAct adapts to successive observations. |
| 5 | A | Known paths do not need extra autonomy. |
| 6 | C | Budgets prevent unbounded consumption. |
| 7 | A | Persisted state enables resumption. |
| 8 | B | Verifiable evidence is stronger than model confidence. |
| 9 | C | Tool output is not trusted instruction. |
| 10 | A | The model proposes; runtime executes. |
| 11 | B | Structural validity does not imply permission. |
| 12 | A | The operation may have succeeded despite a lost response. |
| 13 | C | GitHub is the authoritative development record. |
| 14 | A | Parallelism fits independent work. |
| 15 | B | IChatClient abstracts model providers. |
| 16 | C | Permission denial is not a normal transient error. |
| 17 | A | Deterministic transitions and checks enforce approval. |
| 18 | B | Changed state can invalidate approval. |
| 19 | C | Authorized compensation addresses external effects. |
| 20 | A | Governance belongs to the control plane. |
| 21 | B | Inspectable evidence shows what happened. |
| 22 | C | Prefer the least complexity that meets requirements. |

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

## Milestone progress

| Milestone | Status |
|---|---|
| M1 — Architectural foundation | Merged in PR #7 |
| M2 — Agent execution | Merged in PR #7; live execution owner-confirmed |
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

Extend this file for future study days. Keep definitions, examples, diagrams, questions and answers together. Link to runnable code rather than duplicating implementation details unnecessarily. Record verification status and distinguish proposals from shipped behavior. Consult the official study guide for current objectives. The original PDF's teaching examples and references were not independently executed or link-checked during this conversion.
