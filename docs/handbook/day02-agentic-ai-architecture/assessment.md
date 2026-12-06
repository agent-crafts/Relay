# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 2. These are not official exam items. 

## Question 1 — Single choice

A remote write times out during an agent run. What should the engineering team do?

- **A.** Mark the operation failed solely because of the timeout.
- **B.** Ask the model to infer whether the write succeeded.
- **C.** Reconcile remote state before deciding whether to retry.
- **D.** Retry immediately with a new operation identifier.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Check authorization independently
- **B.** Accept valid JSON as authorization
- **C.** Let the model bypass runtime gates
- **D.** Validate business invariants

## Question 3 — Single choice

A feature must switch model providers without changing application logic. Which approach best satisfies the requirement?

- **A.** Expose provider SDK types to application.
- **B.** Instantiate SDK in every command.
- **C.** Put provider credentials in domain entities.
- **D.** Inject a provider-neutral runtime contract.

## Question 4 — Single choice

A run reaches an invalid state transition. Which approach best satisfies the requirement?

- **A.** Reset all runs.
- **B.** Continue if JSON is valid.
- **C.** Reject transition in execution controller.
- **D.** Ask model to override state.

## Question 5 — Single choice

Two independent read tasks are needed. Which approach best satisfies the requirement?

- **A.** Handoff without results.
- **B.** Concurrent orchestration with bounded resources.
- **C.** Sequential execution required by definition.
- **D.** Unbounded parallelism.

## Question 6 — Single choice

A plan targets a forbidden repository. Which approach best satisfies the requirement?

- **A.** Reject at authorization gate.
- **B.** Accept because schema passes.
- **C.** Change repository silently.
- **D.** Retry with admin credentials.

## Question 7 — Single choice

An operation must undo a completed business effect. Which approach best satisfies the requirement?

- **A.** Assume local rollback undoes remote effects.
- **B.** Delete audit history.
- **C.** Repeat original operation.
- **D.** Use a defined compensating action.

## Question 8 — Single choice

An agent definition is edited during a run. Which approach best satisfies the requirement?

- **A.** Reset all checkpoints.
- **B.** Use latest version without recording it.
- **C.** Keep run associated with its selected version.
- **D.** Mutate active instructions mid-run.

## Question 9 — Single choice

A supervisor delegates tasks. Which approach best satisfies the requirement?

- **A.** Ignore worker failures.
- **B.** Track delegated work and results.
- **C.** Let workers grant permissions.
- **D.** Treat delegation as completion.

## Question 10 — Single choice

A tool returns a business error. Which approach best satisfies the requirement?

- **A.** Interpret typed result and apply recovery policy.
- **B.** Treat every response as success.
- **C.** Retry every error.
- **D.** Discard result details.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **C** | Reconcile remote state before deciding whether to retry. |
| 2 | **A, D** | Check authorization independently; Validate business invariants. |
| 3 | **D** | Inject a provider-neutral runtime contract. |
| 4 | **C** | Reject transition in execution controller. |
| 5 | **B** | Concurrent orchestration with bounded resources. |
| 6 | **A** | Reject at authorization gate. |
| 7 | **D** | Use a defined compensating action. |
| 8 | **C** | Keep run associated with its selected version. |
| 9 | **B** | Track delegated work and results. |
| 10 | **A** | Interpret typed result and apply recovery policy. |

</details>
