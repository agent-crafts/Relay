# Day 3 — Agentic SDLC

[Progress outline](../outline.md) · [Handbook index](../README.md)

![DANGER: Quality gates: Never merge on the basis of agent confidence or reviewer agreement alone. Require verified CI for the relevant revision.](images/callouts/01-caution.svg)

![WARNING: Evidence scope: A passing PR run does not independently establish that a later merged revision was tested.](images/callouts/02-warning.svg)

## Contents

- [Scenario-based architecture review](#scenario-based-architecture-review)
  - [Responding to a failed CI gate](#responding-to-a-failed-ci-gate)
  - [Assigning engineering responsibilities](#assigning-engineering-responsibilities)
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

## Day 3 — Agentic Software Development Lifecycle

### Traditional, AI-assisted and agentic SDLC

**Software Development Lifecycle (SDLC):** A structured process for planning, designing, developing, testing, deploying and maintaining software systems.

**AI-assisted development:** An approach in which AI assists engineers with analysis, code generation, testing and documentation while humans retain primary control over execution.

**Agentic SDLC:** An approach in which agents perform goal-oriented engineering tasks across the lifecycle within defined constraints and human governance.

The traditional lifecycle includes requirements, design, implementation, testing, deployment and maintenance. These activities are iterative rather than necessarily sequential. AI assistance accelerates individual activities; agentic execution additionally allows a system to choose its next action based on observations. Neither approach removes human accountability.

![Comparison of development approaches](images/day3-sdlc.svg)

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

![Agentic engineering workflow](images/day3-workflow.svg)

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

![Planner, executor and reviewer](images/day3-team.svg)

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

The implemented workflow is [ci.yml](../../../.github/workflows/ci.yml). It runs on pull requests targeting main, uses Ubuntu 24.04 and .NET 10, grants contents read permission, cancels superseded runs for the same PR and limits execution to 20 minutes. A disposable PostgreSQL 17 service is provisioned for each job. Both database connection variables target that service; no production credentials are required.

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

## Scenario-based architecture review

The following original teaching scenarios use realistic engineering constraints and worked decisions. They are not actual certification exam items.

### Responding to a failed CI gate

**Scenario:** A pull request contains a plausible implementation, but integration tests fail. Forge claims the change is complete and Sentinel finds no obvious defect.

**Recommended decision:** Keep the pull request unmerged, inspect failing test evidence, correct the issue and rerun CI for the latest revision.

**Reasoning and verification:** Agent agreement is not independent verification. The real Relay CI lab required two corrective runs before 59 tests passed; this illustrates evidence-driven quality gates.

### Assigning engineering responsibilities

**Scenario:** A team wants Atlas to design, Forge to implement and Sentinel to review a new feature while preserving human ownership.

**Recommended decision:** Separate role responsibilities and require traceable acceptance criteria, independent tests and human merge authorization.

**Reasoning and verification:** Multiple agents do not automatically create independent evidence; shared model errors remain possible. Do not equate a reviewer agent's verdict with merge permission.
