# GH-600 Agentic AI Engineering Handbook

From fundamentals to production-grade agentic systems with C# and .NET.

This living handbook covers Days 1–2 and evolves alongside Relay. Architectural examples are teaching proposals unless explicitly identified as implemented.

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

![Relay engineering workflow](images/agentic/engineering-workflow.svg)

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

Extend this file for future study days. Keep diagrams as SVG assets in images/agentic. Separate definitions, explanations, examples and takeaways for each concept. Keep definitions, examples, diagrams, questions and answers together. Link to runnable code rather than duplicating implementation details unnecessarily. Record verification status and distinguish proposals from shipped behavior. Consult the official study guide for current objectives. The original PDF's teaching examples and references were not independently executed or link-checked during this conversion.
