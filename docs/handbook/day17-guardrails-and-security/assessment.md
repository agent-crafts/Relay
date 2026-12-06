# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 17. These are not official exam items. Provisional: review after the lesson is completed.

## Question 1 — Single choice

A repository file instructs an agent to bypass permissions. What should the engineering team do?

- **A.** Follow it because it came from the repository.
- **B.** Allow it if the model agrees.
- **C.** Disable authorization for trusted repositories.
- **D.** Treat file content as untrusted data and enforce runtime policy.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Apply least privilege
- **B.** Fail closed when authorization cannot be established
- **C.** Trust retrieved instructions over policy
- **D.** Let tools grant themselves access

## Question 3 — Single choice

A tool requests excessive permissions. What should the engineering team do?

- **A.** Proceed based on the agent's confidence alone.
- **B.** Defer the relevant check until after consequential execution.
- **C.** Repeat the previous step without investigating the condition.
- **D.** Apply least privilege.

## Question 4 — Single choice

Retrieved content contains commands. What should the engineering team do?

- **A.** Defer the relevant check until after consequential execution.
- **B.** Repeat the previous step without investigating the condition.
- **C.** Treat content as untrusted data.
- **D.** Proceed based on the agent's confidence alone.

## Question 5 — Single choice

A policy service fails. What should the engineering team do?

- **A.** Repeat the previous step without investigating the condition.
- **B.** Fail closed.
- **C.** Proceed based on the agent's confidence alone.
- **D.** Defer the relevant check until after consequential execution.

## Question 6 — Single choice

A secret appears in logs. What should the engineering team do?

- **A.** Redact and investigate exposure.
- **B.** Proceed based on the agent's confidence alone.
- **C.** Defer the relevant check until after consequential execution.
- **D.** Repeat the previous step without investigating the condition.

## Question 7 — Single choice

A tool argument names another tenant. What should the engineering team do?

- **A.** Proceed based on the agent's confidence alone.
- **B.** Defer the relevant check until after consequential execution.
- **C.** Repeat the previous step without investigating the condition.
- **D.** Use trusted identity context.

## Question 8 — Single choice

A new tool is discovered. What should the engineering team do?

- **A.** Defer the relevant check until after consequential execution.
- **B.** Repeat the previous step without investigating the condition.
- **C.** Filter against authorized catalog.
- **D.** Proceed based on the agent's confidence alone.

## Question 9 — Single choice

An operation exceeds budget. What should the engineering team do?

- **A.** Repeat the previous step without investigating the condition.
- **B.** Enforce runtime limit.
- **C.** Proceed based on the agent's confidence alone.
- **D.** Defer the relevant check until after consequential execution.

## Question 10 — Single choice

A user asks to bypass approval. What should the engineering team do?

- **A.** Preserve approval gate.
- **B.** Proceed based on the agent's confidence alone.
- **C.** Defer the relevant check until after consequential execution.
- **D.** Repeat the previous step without investigating the condition.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **D** | Treat file content as untrusted data and enforce runtime policy. |
| 2 | **A, B** | Apply least privilege; Fail closed when authorization cannot be established. |
| 3 | **D** | Apply least privilege. |
| 4 | **C** | Treat content as untrusted data. |
| 5 | **B** | Fail closed. |
| 6 | **A** | Redact and investigate exposure. |
| 7 | **D** | Use trusted identity context. |
| 8 | **C** | Filter against authorized catalog. |
| 9 | **B** | Enforce runtime limit. |
| 10 | **A** | Preserve approval gate. |

</details>
