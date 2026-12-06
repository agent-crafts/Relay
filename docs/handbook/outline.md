# GH-600 — 21-day learning outline and progress tracker

[Handbook index](README.md) · [Glossary](glossary.md) · [References](references.md)

## Progress snapshot

- Theory completed: 3 of 21 days (14.3%); Day 4 in progress.
- Completed daily assessments: 3 of 21; cumulative 41/42 (97.6%).
- Day 4 checkpoint: 5/6 (83.3%); excluded from cumulative daily scores.
- Current focus: Day 4, Part 6 — External systems integration.
- Practical mastery is tracked independently from theory and quiz completion. A day is not fully mastered merely because its theory is complete.
- Study cadence: 90–120 minutes per study day; mastery takes priority over calendar deadlines.

## 21-day tracker

| Day | Topic | Theory | Practical / verification | Assessment |
| --- | --- | --- | --- | --- |
| 01 | [Agentic AI Fundamentals](day01-agentic-ai-fundamentals/README.md) · [Practice](day01-agentic-ai-fundamentals/Practice.md) | Complete | Introductory example; execution unverified | 12/12 |
| 02 | [Agentic AI Architecture](day02-agentic-ai-architecture/README.md) · [Practice](day02-agentic-ai-architecture/Practice.md) | Complete | M1/M2 merged; live sample owner-confirmed | 14/15 |
| 03 | [Agentic SDLC](day03-agentic-sdlc/README.md) · [Practice](day03-agentic-sdlc/Practice.md) | Complete | CI lab merged; 59 tests passed | 15/15 |
| 04 | [Tool Calling And Environment](day04-tool-calling-and-environment/README.md) · [Practice](day04-tool-calling-and-environment/Practice.md) | In progress | Offline lab in PR #15; execution pending | Part 3: 5/6; final pending |
| 05 | [Structured Output And Validation](day05-structured-output-and-validation/README.md) · [Practice](day05-structured-output-and-validation/Practice.md) | Not started | Not started | Pending |
| 06 | [Sessions And Execution State](day06-sessions-and-execution-state/README.md) · [Practice](day06-sessions-and-execution-state/Practice.md) | Not started | Not started | Pending |
| 07 | [Memory And Context](day07-memory-and-context/README.md) · [Practice](day07-memory-and-context/Practice.md) | Not started | Not started | Pending |
| 08 | [Durable Execution And Recovery](day08-durable-execution-and-recovery/README.md) · [Practice](day08-durable-execution-and-recovery/Practice.md) | Not started | Not started | Pending |
| 09 | [Evaluation Fundamentals](day09-evaluation-fundamentals/README.md) · [Practice](day09-evaluation-fundamentals/Practice.md) | Not started | Not started | Pending |
| 10 | [Error Analysis](day10-error-analysis/README.md) · [Practice](day10-error-analysis/Practice.md) | Not started | Not started | Pending |
| 11 | [Agent Tuning](day11-agent-tuning/README.md) · [Practice](day11-agent-tuning/Practice.md) | Not started | Not started | Pending |
| 12 | [Observability And Tracing](day12-observability-and-tracing/README.md) · [Practice](day12-observability-and-tracing/Practice.md) | Not started | Not started | Pending |
| 13 | [Multi Agent Fundamentals](day13-multi-agent-fundamentals/README.md) · [Practice](day13-multi-agent-fundamentals/Practice.md) | Not started | Not started | Pending |
| 14 | [Orchestration Patterns](day14-orchestration-patterns/README.md) · [Practice](day14-orchestration-patterns/Practice.md) | Not started | Not started | Pending |
| 15 | [Handoffs And Shared State](day15-handoffs-and-shared-state/README.md) · [Practice](day15-handoffs-and-shared-state/Practice.md) | Not started | Not started | Pending |
| 16 | [Team Workflow Integration](day16-team-workflow-integration/README.md) · [Practice](day16-team-workflow-integration/Practice.md) | Not started | Not started | Pending |
| 17 | [Guardrails And Security](day17-guardrails-and-security/README.md) · [Practice](day17-guardrails-and-security/Practice.md) | Not started | Not started | Pending |
| 18 | [Human Oversight And Accountability](day18-human-oversight-and-accountability/README.md) · [Practice](day18-human-oversight-and-accountability/Practice.md) | Not started | Not started | Pending |
| 19 | [Integrated Relay Capstone](day19-integrated-relay-capstone/README.md) · [Practice](day19-integrated-relay-capstone/Practice.md) | Not started | Not started | Pending |
| 20 | [Exam Review And Practice](day20-exam-review-and-practice/README.md) · [Practice](day20-exam-review-and-practice/Practice.md) | Not started | Not started | Pending |
| 21 | [Final Assessment And Retrospective](day21-final-assessment-and-retrospective/README.md) · [Practice](day21-final-assessment-and-retrospective/Practice.md) | Not started | Not started | Pending |

Days 5–21 are a proposed learning sequence, not an official exam schedule or a commitment to new Relay architecture. Refine it against the official GH-600 study guide and verified business needs.

## Detailed topic tracking

### Day 1
- [x] Agentic AI, assistants, workflows and agents
- [x] Runtime, context, memory, state and execution loop
- [x] ReAct, planning, evaluation and autonomy
- [x] Human oversight and GitHub Copilot fundamentals
- [x] Daily assessment — 12/12
- [ ] Independently verify introductory code examples

### Day 2
- [x] Runtime controller, control/data planes and lifecycle
- [x] FSM, orchestration, structured plans and tool contracts
- [x] Dependency injection, recovery, retries and idempotency
- [x] Relay runtime foundation and OpenAI sample (PRs #7–8)
- [x] Owner-confirmed live inference
- [x] Daily assessment — 14/15
- [ ] Revisit structured plan validation error

### Day 3
- [x] Agentic SDLC, decomposition, acceptance criteria and quality gates
- [x] Atlas, Forge and Sentinel configured
- [x] CI implementation (PR #13, issue #11 closed)
- [x] CI evidence — 59 passed, zero skipped, seven PostgreSQL repository tests
- [x] Practical lab documented (PR #14)
- [x] Daily assessment — 15/15
- [ ] Independently verify branch protection enforcement and final merged revision

### Day 4
- [x] Part 1 — Environment, tools, discovery and selection
- [x] Part 2 — Contracts, JSON Schema, binding and validation
- [x] Part 3 — Invocation, middleware and execution context
- [x] Part 4 — Native function anatomy theory
- [x] Part 5 — MCP architecture, primitives, lifecycle and transports
- [x] Part 3 checkpoint — 5/6
- [ ] Part 5 assessment
- [ ] Verify native function lab build and execution
- [ ] Part 6 — External systems integration
- [ ] Part 7 — Tool security and authorization
- [ ] Part 8 — Reliability and error recovery
- [ ] Part 9 — Atlas reads real GitHub issue and repository context
- [ ] Part 10 — Integrated verification and mastery assessment
- [ ] Synchronize PR #15 with main and verify CI before authorized merge

## Relay milestone tracking

| Milestone | Status |
|---|---|
| M1 — Architectural foundation | Merged in PR #7 |
| M2 — Agent execution | Foundation in PR #7; Playground and rich responses merged in PR #9; console live execution owner-confirmed; 59 automated tests passed in CI run #3; browser regression verification pending |
| M3 — Tool calling | In progress; theory and offline experiment in PR #15; production integration pending |
| M4 — Structured output | Planned |
| M5 — Sessions | Planned |
| M6 — Memory | Planned |
| M7 — Observability | Planned |
| M8 — Multi-agent orchestration | Planned |
| M9 — Governance | Planned |
| M10 — Relay integration | Planned |


## Exam objective alignment

The following study-day mapping is provisional; official exam objectives take precedence.

| Domain | Exam weight | Study days |
| --- | --- | --- |
| Agent architecture and SDLC | 15–20% | 1–3 |
| Tool use and environment interaction | 20–25% | 4–5 |
| Memory, state and execution | 10–15% | 6–8 |
| Evaluation, error analysis and tuning | 15–20% | 9–12 |
| Multi-agent orchestration | 15–20% | 13–16 |
| Guardrails and accountability | 10–15% | 17–19 |
| Cross-domain review | — | 20–21 |

## Tracking rules

Update the tracker after each lesson, lab, assessment or verified milestone. Mark theory, implementation and verification separately. Record actual assessment scores, PRs and evidence; never infer successful execution from code creation. Keep future days explicitly planned until work begins. Keep quiz questions outside the handbook; scores belong here. Do not merge changes before successful CI and owner authorization.
