# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 14. These are not official exam items. Provisional: review after the lesson is completed.

## Question 1 — Single choice

Implementation depends on an approved design. What should the engineering team do?

- **A.** Allow implementation before approval.
- **B.** Use handoffs without tracking prerequisites.
- **C.** Sequence dependent tasks and parallelize independent checks.
- **D.** Start every task concurrently.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Define failure propagation
- **B.** Ignore prerequisite failures
- **C.** Retry indefinitely
- **D.** Represent dependencies

## Question 3 — Single choice

Two tasks share a mutable resource. What should the engineering team do?

- **A.** Defer the relevant check until after consequential execution.
- **B.** Repeat the previous step without investigating the condition.
- **C.** Coordinate conflicting writes.
- **D.** Proceed based on the agent's confidence alone.

## Question 4 — Single choice

A task needs an approved plan. What should the engineering team do?

- **A.** Repeat the previous step without investigating the condition.
- **B.** Enforce prerequisite completion.
- **C.** Proceed based on the agent's confidence alone.
- **D.** Defer the relevant check until after consequential execution.

## Question 5 — Single choice

Independent checks run slowly. What should the engineering team do?

- **A.** Use bounded concurrency.
- **B.** Proceed based on the agent's confidence alone.
- **C.** Defer the relevant check until after consequential execution.
- **D.** Repeat the previous step without investigating the condition.

## Question 6 — Single choice

A supervisor loses a worker result. What should the engineering team do?

- **A.** Proceed based on the agent's confidence alone.
- **B.** Defer the relevant check until after consequential execution.
- **C.** Repeat the previous step without investigating the condition.
- **D.** Track delegated execution state.

## Question 7 — Single choice

A workflow loops indefinitely. What should the engineering team do?

- **A.** Defer the relevant check until after consequential execution.
- **B.** Repeat the previous step without investigating the condition.
- **C.** Enforce iteration limits.
- **D.** Proceed based on the agent's confidence alone.

## Question 8 — Single choice

A worker cannot finish. What should the engineering team do?

- **A.** Repeat the previous step without investigating the condition.
- **B.** Apply failure propagation policy.
- **C.** Proceed based on the agent's confidence alone.
- **D.** Defer the relevant check until after consequential execution.

## Question 9 — Single choice

A handoff changes responsibility. What should the engineering team do?

- **A.** Record ownership transfer.
- **B.** Proceed based on the agent's confidence alone.
- **C.** Defer the relevant check until after consequential execution.
- **D.** Repeat the previous step without investigating the condition.

## Question 10 — Single choice

A workflow needs predictable ordering. What should the engineering team do?

- **A.** Proceed based on the agent's confidence alone.
- **B.** Defer the relevant check until after consequential execution.
- **C.** Repeat the previous step without investigating the condition.
- **D.** Use explicit sequential orchestration.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **C** | Sequence dependent tasks and parallelize independent checks. |
| 2 | **A, D** | Define failure propagation; Represent dependencies. |
| 3 | **C** | Coordinate conflicting writes. |
| 4 | **B** | Enforce prerequisite completion. |
| 5 | **A** | Use bounded concurrency. |
| 6 | **D** | Track delegated execution state. |
| 7 | **C** | Enforce iteration limits. |
| 8 | **B** | Apply failure propagation policy. |
| 9 | **A** | Record ownership transfer. |
| 10 | **D** | Use explicit sequential orchestration. |

</details>
