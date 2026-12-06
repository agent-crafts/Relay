# GH-600 Agentic AI Engineering Handbook

From fundamentals to production-grade agentic systems with C# and .NET.

This living handbook covers Days 1–3 and evolves alongside Relay. Architectural examples are teaching proposals unless explicitly identified as implemented.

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

Application code uses only AgentDefinition, AgentRunRequest, AgentRunResult and IAgentRuntime. The sample composition root configures OpenAI and calls AddAgenticAI. The runtime currently creates a fresh agent per run and returns text; sessions, tools, persistence and orchestration are deferred.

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

### Lab 3 — Manual agent handoff in Relay

The objective is to practice human-supervised engineering collaboration before automated orchestration. Use the existing Playground. No new runtime dependencies or tools are needed. The owner manually transfers context between agents; the agents cannot modify repository files or execute tests through the Playground.

| Agent | Responsibility | Suggested model | Temperature |
|---|---|---|---|
| Atlas | Software architect | gpt-4.1-mini | 0.3 |
| Forge | .NET developer | gpt-4.1-mini | 0.2 |
| Sentinel | Code reviewer | gpt-4.1-mini | 0.1 |

Model availability and exact configured roles should be checked in the application.

**Forge instructions**

```text
You are Forge, a senior .NET software engineer.
Implement approved requirements using clean, maintainable and testable C#.
Preserve architectural boundaries and avoid unnecessary abstractions.
Identify missing requirements. Include tests for behavioral changes.
Consider cancellation, error handling, security and performance.
Never claim file modifications, command execution or passing tests without evidence.
Distinguish proposed implementation from verified implementation.
Provide implementation, test cases and known limitations.
```

**Sentinel instructions**

```text
You are Sentinel, an independent senior .NET engineering reviewer.
Review against requirements and acceptance criteria.
Evaluate correctness, architecture, security, reliability and test coverage.
Classify findings as Critical, High, Medium or Low.
Explain evidence, impact and remediation. Distinguish defects from risks.
Never invent execution results.
Recommend Approve, Request Changes or Insufficient Evidence.
Do not modify code unless explicitly requested.
```

**Exercise:** Ask Atlas to design a reusable, thread-safe in-memory execution metrics component for .NET, recording completed, failed and cancelled executions and providing a snapshot. Require no external dependencies or AI/UI coupling. Ask for responsibilities, public contracts, trade-offs, acceptance criteria and testing strategy, not implementation.

Review the design as owner, then pass the approved design to Forge and request C#/.NET 10 implementation and xUnit tests, including concurrent updates and all outcomes. Pass the original requirements, approved design, implementation and tests to Sentinel for independent review. Examine race conditions, snapshot consistency, unnecessary complexity and coverage. Evaluate the recommendation as owner.

**Completion checklist:** Configure and activate Forge and Sentinel; obtain Atlas's design; approve or revise it; obtain Forge's implementation and tests; obtain Sentinel's review; evaluate the final recommendation. Actual compilation and test execution require an authorized environment. The manual lab is not yet confirmed complete.

### Day 3 takeaways

Prefer goals with explicit constraints, read repository context before acting, define verifiable acceptance criteria, enforce least privilege and quality gates outside the model, and keep evidence separate from claims. Humans retain accountability. Manual handoff is not automated orchestration.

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

### Day 3

23. What distinguishes agentic development from AI-assisted development? A. Agents always use larger models; B. Goal-oriented planning and execution within constraints; C. No human review; D. No tools.
24. An agent claims tests pass without running them. What should the team do? A. Accept confidence; B. Increase temperature; C. Require execution evidence; D. Repeat the claim.
25. What best prevents unauthorized deployment? A. Enforced permissions and approval policies; B. Larger context; C. Instructions alone; D. Higher temperature.
26. What is the purpose of repository instructions? A. Replace tests; B. Grant production access; C. Store credentials; D. Provide project-specific guidance.
27. Mandatory human approval before merge is which pattern? A. HOTL; B. HITL; C. Unsupervised execution; D. Decomposition.
28. What is the benefit of task decomposition? A. Eliminate errors; B. Remove accountability; C. Manageable verifiable tasks; D. Deterministic model output.
29. Which demonstrates least privilege? A. Read-only reviewer access; B. Administrator access for all; C. Shared production credentials; D. Prompt-only controls.
30. What is a quality gate for? A. Generate plans; B. Increase autonomy; C. Replace requirements; D. Block progression until validation succeeds.
31. Which provides stronger code verification? A. Agent self-assessment; B. Execute builds and tests; C. More explanations; D. Detailed persona.
32. Human monitors autonomous routine work and can intervene. Which pattern? A. HOTL; B. HITL for every action; C. Unsupervised; D. Static automation only.
33. Why use explicit acceptance criteria? A. Remove requirements; B. Guarantee model correctness; C. Define verifiable completion; D. Grant permissions.
34. What is a benefit of Planner–Executor–Reviewer? A. No tests needed; B. Perfect review; C. Shared admin credentials; D. Separate responsibilities and independent evaluation.
35. Who remains accountable for agent-generated changes? A. Model alone; B. Responsible humans and organization; C. Hosting provider alone; D. Nobody.
36. A build fails. What next? A. Merge; B. Ignore; C. Analyze, apply authorized fix and revalidate; D. Disable gate.
37. What does traceability provide? A. Links between requirements, decisions, changes and evidence; B. Deterministic output; C. Unlimited permissions; D. No security risks.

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

| 23 | B | Bounded goal-oriented execution is the distinction. |
| 24 | C | External verification is required. |
| 25 | A | Permissions enforce boundaries. |
| 26 | D | Instructions communicate conventions and constraints. |
| 27 | B | HITL requires human involvement. |
| 28 | C | Decomposition supports verification. |
| 29 | A | Grant only necessary permissions. |
| 30 | D | Gates enforce validation. |
| 31 | B | Execution provides evidence. |
| 32 | A | HOTL supports supervised autonomy. |
| 33 | C | Criteria define completion. |
| 34 | D | Separation supports independent assessment. |
| 35 | B | Accountability remains human. |
| 36 | C | Adapt to evidence without bypassing gates. |
| 37 | A | Traceability supports auditability. |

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
| M2 — Agent execution | Foundation in PR #7; Playground and rich responses merged in PR #9; console live execution owner-confirmed; full regression verification pending |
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
