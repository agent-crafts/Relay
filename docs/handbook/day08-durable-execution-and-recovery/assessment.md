# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 8. These are not official exam items. Provisional: review after the lesson is completed.

## Question 1 — Single choice

An external operation may have succeeded before a crash. What should the engineering team do?

- **A.** Reconcile external state using a stable operation identity.
- **B.** Repeat the operation with a new identity.
- **C.** Discard all checkpoints.
- **D.** Assume a crash rolled back the remote system.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Equate timeout with rollback
- **B.** Persist recovery checkpoints
- **C.** Use idempotency where supported
- **D.** Retry every write blindly

## Question 3 — Single choice

In an agentic engineering system, write succeeds before crash. What is the most appropriate response?

- **A.** Disable the relevant runtime control to reduce friction.
- **B.** Reconcile external state.
- **C.** Proceed using the model's confidence without an independent check.
- **D.** Repeat the previous operation without examining its outcome.

## Question 4 — Single choice

In an agentic engineering system, transient read failure. What is the most appropriate response?

- **A.** Retry with bounded backoff.
- **B.** Proceed using the model's confidence without an independent check.
- **C.** Repeat the previous operation without examining its outcome.
- **D.** Disable the relevant runtime control to reduce friction.

## Question 5 — Single choice

In an agentic engineering system, permanent validation failure. What is the most appropriate response?

- **A.** Proceed using the model's confidence without an independent check.
- **B.** Repeat the previous operation without examining its outcome.
- **C.** Disable the relevant runtime control to reduce friction.
- **D.** Stop and report.

## Question 6 — Single choice

In an agentic engineering system, checkpoint is stale. What is the most appropriate response?

- **A.** Repeat the previous operation without examining its outcome.
- **B.** Disable the relevant runtime control to reduce friction.
- **C.** Validate state before resume.
- **D.** Proceed using the model's confidence without an independent check.

## Question 7 — Single choice

In an agentic engineering system, duplicate event arrives. What is the most appropriate response?

- **A.** Disable the relevant runtime control to reduce friction.
- **B.** Deduplicate using stable identity.
- **C.** Proceed using the model's confidence without an independent check.
- **D.** Repeat the previous operation without examining its outcome.

## Question 8 — Single choice

In an agentic engineering system, partial transaction spans services. What is the most appropriate response?

- **A.** Use defined compensation.
- **B.** Proceed using the model's confidence without an independent check.
- **C.** Repeat the previous operation without examining its outcome.
- **D.** Disable the relevant runtime control to reduce friction.

## Question 9 — Single choice

In an agentic engineering system, retry budget exhausted. What is the most appropriate response?

- **A.** Proceed using the model's confidence without an independent check.
- **B.** Repeat the previous operation without examining its outcome.
- **C.** Disable the relevant runtime control to reduce friction.
- **D.** Escalate failure.

## Question 10 — Single choice

In an agentic engineering system, cancellation arrives during write. What is the most appropriate response?

- **A.** Repeat the previous operation without examining its outcome.
- **B.** Disable the relevant runtime control to reduce friction.
- **C.** Determine external outcome.
- **D.** Proceed using the model's confidence without an independent check.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **A** | Reconcile external state using a stable operation identity. |
| 2 | **B, C** | Persist recovery checkpoints; Use idempotency where supported. |
| 3 | **B** | Reconcile external state. |
| 4 | **A** | Retry with bounded backoff. |
| 5 | **D** | Stop and report. |
| 6 | **C** | Validate state before resume. |
| 7 | **B** | Deduplicate using stable identity. |
| 8 | **A** | Use defined compensation. |
| 9 | **D** | Escalate failure. |
| 10 | **C** | Determine external outcome. |

</details>
