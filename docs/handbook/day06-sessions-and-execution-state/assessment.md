# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 6. These are not official exam items. Provisional: review after the lesson is completed.

## Question 1 — Single choice

A user resumes a session after an agent version changes. What should the engineering team do?

- **A.** Use the newest instructions without checking compatibility.
- **B.** Use a global session identifier shared by users.
- **C.** Bind history to the authorized user and compatible agent version.
- **D.** Replay all available histories.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Track relevant version metadata
- **B.** Mix histories across users
- **C.** Treat session IDs as authorization
- **D.** Isolate session ownership

## Question 3 — Single choice

In an agentic engineering system, two users share a session identifier. What is the most appropriate response?

- **A.** Proceed using the model's confidence without an independent check.
- **B.** Repeat the previous operation without examining its outcome.
- **C.** Disable the relevant runtime control to reduce friction.
- **D.** Enforce ownership checks.

## Question 4 — Single choice

In an agentic engineering system, agent version changes. What is the most appropriate response?

- **A.** Repeat the previous operation without examining its outcome.
- **B.** Disable the relevant runtime control to reduce friction.
- **C.** Check compatibility before replay.
- **D.** Proceed using the model's confidence without an independent check.

## Question 5 — Single choice

In an agentic engineering system, conversation grows. What is the most appropriate response?

- **A.** Disable the relevant runtime control to reduce friction.
- **B.** Bound retained history.
- **C.** Proceed using the model's confidence without an independent check.
- **D.** Repeat the previous operation without examining its outcome.

## Question 6 — Single choice

In an agentic engineering system, concurrent messages arrive. What is the most appropriate response?

- **A.** Control state updates.
- **B.** Proceed using the model's confidence without an independent check.
- **C.** Repeat the previous operation without examining its outcome.
- **D.** Disable the relevant runtime control to reduce friction.

## Question 7 — Single choice

In an agentic engineering system, user starts new chat. What is the most appropriate response?

- **A.** Proceed using the model's confidence without an independent check.
- **B.** Repeat the previous operation without examining its outcome.
- **C.** Disable the relevant runtime control to reduce friction.
- **D.** Create isolated session.

## Question 8 — Single choice

In an agentic engineering system, run interrupted. What is the most appropriate response?

- **A.** Repeat the previous operation without examining its outcome.
- **B.** Disable the relevant runtime control to reduce friction.
- **C.** Preserve execution state separately.
- **D.** Proceed using the model's confidence without an independent check.

## Question 9 — Single choice

In an agentic engineering system, session expires. What is the most appropriate response?

- **A.** Disable the relevant runtime control to reduce friction.
- **B.** Apply retention policy.
- **C.** Proceed using the model's confidence without an independent check.
- **D.** Repeat the previous operation without examining its outcome.

## Question 10 — Single choice

In an agentic engineering system, history contains tool output. What is the most appropriate response?

- **A.** Preserve provenance.
- **B.** Proceed using the model's confidence without an independent check.
- **C.** Repeat the previous operation without examining its outcome.
- **D.** Disable the relevant runtime control to reduce friction.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **C** | Bind history to the authorized user and compatible agent version. |
| 2 | **A, D** | Track relevant version metadata; Isolate session ownership. |
| 3 | **D** | Enforce ownership checks. |
| 4 | **C** | Check compatibility before replay. |
| 5 | **B** | Bound retained history. |
| 6 | **A** | Control state updates. |
| 7 | **D** | Create isolated session. |
| 8 | **C** | Preserve execution state separately. |
| 9 | **B** | Apply retention policy. |
| 10 | **A** | Preserve provenance. |

</details>
