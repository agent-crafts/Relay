# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 15. These are not official exam items. Provisional: review after the lesson is completed.

## Question 1 — Single choice

A handoff omits approval evidence. What should the engineering team do?

- **A.** Replace missing constraints with defaults.
- **B.** Reject or request missing required handoff information.
- **C.** Infer approval from the sender's role.
- **D.** Proceed if the text sounds complete.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Trust arbitrary shared state
- **B.** Discard version metadata
- **C.** Validate handoff contracts
- **D.** Preserve provenance and approval scope

## Question 3 — Single choice

A handoff omits required fields. What should the engineering team do?

- **A.** Repeat the previous step without investigating the condition.
- **B.** Validate the contract.
- **C.** Proceed based on the agent's confidence alone.
- **D.** Defer the relevant check until after consequential execution.

## Question 4 — Single choice

A plan revision changes. What should the engineering team do?

- **A.** Check version compatibility.
- **B.** Proceed based on the agent's confidence alone.
- **C.** Defer the relevant check until after consequential execution.
- **D.** Repeat the previous step without investigating the condition.

## Question 5 — Single choice

A worker receives restricted context. What should the engineering team do?

- **A.** Proceed based on the agent's confidence alone.
- **B.** Defer the relevant check until after consequential execution.
- **C.** Repeat the previous step without investigating the condition.
- **D.** Enforce recipient access.

## Question 6 — Single choice

Two agents update shared state. What should the engineering team do?

- **A.** Defer the relevant check until after consequential execution.
- **B.** Repeat the previous step without investigating the condition.
- **C.** Control concurrent updates.
- **D.** Proceed based on the agent's confidence alone.

## Question 7 — Single choice

A handoff is duplicated. What should the engineering team do?

- **A.** Repeat the previous step without investigating the condition.
- **B.** Deduplicate by stable identity.
- **C.** Proceed based on the agent's confidence alone.
- **D.** Defer the relevant check until after consequential execution.

## Question 8 — Single choice

A worker rejects a task. What should the engineering team do?

- **A.** Return a typed failure.
- **B.** Proceed based on the agent's confidence alone.
- **C.** Defer the relevant check until after consequential execution.
- **D.** Repeat the previous step without investigating the condition.

## Question 9 — Single choice

A result lacks provenance. What should the engineering team do?

- **A.** Proceed based on the agent's confidence alone.
- **B.** Defer the relevant check until after consequential execution.
- **C.** Repeat the previous step without investigating the condition.
- **D.** Require evidence references.

## Question 10 — Single choice

An approval is stale. What should the engineering team do?

- **A.** Defer the relevant check until after consequential execution.
- **B.** Repeat the previous step without investigating the condition.
- **C.** Revalidate approval scope.
- **D.** Proceed based on the agent's confidence alone.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **B** | Reject or request missing required handoff information. |
| 2 | **C, D** | Validate handoff contracts; Preserve provenance and approval scope. |
| 3 | **B** | Validate the contract. |
| 4 | **A** | Check version compatibility. |
| 5 | **D** | Enforce recipient access. |
| 6 | **C** | Control concurrent updates. |
| 7 | **B** | Deduplicate by stable identity. |
| 8 | **A** | Return a typed failure. |
| 9 | **D** | Require evidence references. |
| 10 | **C** | Revalidate approval scope. |

</details>
