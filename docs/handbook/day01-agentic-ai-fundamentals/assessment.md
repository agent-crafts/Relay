# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 1. These are not official exam items. 

## Question 1 — Single choice

An incident agent must investigate authentication failures without modifying production. What should the engineering team do?

- **A.** Give the agent production write access and rely on its instructions.
- **B.** Use a fixed workflow even when diagnostic steps depend on unexpected evidence.
- **C.** Treat the model's explanation as proof of remediation.
- **D.** Use bounded read-only tools and require approval for remediation.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Record actual tool results
- **B.** Enforce an execution budget
- **C.** Allow the model to grant itself permissions
- **D.** Treat confidence as verification

## Question 3 — Single choice

A support agent must choose diagnostic steps based on new log evidence. Which approach best satisfies the requirement?

- **A.** Bounded agent loop.
- **B.** Fixed sequence with no branching.
- **C.** Single response without tools.
- **D.** Unrestricted autonomous remediation.

## Question 4 — Single choice

A nightly export follows identical known steps. Which approach best satisfies the requirement?

- **A.** Open-ended agent planning.
- **B.** Human approval for every read.
- **C.** Multi-agent debate.
- **D.** Deterministic workflow.

## Question 5 — Single choice

An agent proposes a database change requiring approval. Which approach best satisfies the requirement?

- **A.** Model self-review.
- **B.** Automatic retry.
- **C.** HITL before execution.
- **D.** HOTL monitoring after execution.

## Question 6 — Single choice

A run must resume after interruption. Which approach best satisfies the requirement?

- **A.** Regenerate all prior actions.
- **B.** Persist execution checkpoint.
- **C.** Store only user preferences.
- **D.** Increase context length.

## Question 7 — Single choice

An agent alternates observations and actions. Which approach best satisfies the requirement?

- **A.** ReAct.
- **B.** Static batch pipeline.
- **C.** Evaluator-only scoring.
- **D.** Single completion.

## Question 8 — Single choice

A complex task needs decomposition before execution. Which approach best satisfies the requirement?

- **A.** Execute every suggested action immediately.
- **B.** Use memory as authorization.
- **C.** Disable planning limits.
- **D.** Plan and execute with runtime validation.

## Question 9 — Single choice

A draft needs iterative improvement against a rubric. Which approach best satisfies the requirement?

- **A.** Fixed tool discovery.
- **B.** Replay previous answers.
- **C.** Evaluator-optimizer with iteration limit.
- **D.** Unlimited self-critique.

## Question 10 — Single choice

An agent reports a successful external change. Which approach best satisfies the requirement?

- **A.** Trust the plan alone.
- **B.** Verify actual external result.
- **C.** Accept confident prose.
- **D.** Check prompt length.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **D** | Use bounded read-only tools and require approval for remediation. |
| 2 | **A, B** | Record actual tool results; Enforce an execution budget. |
| 3 | **A** | Bounded agent loop. |
| 4 | **D** | Deterministic workflow. |
| 5 | **C** | HITL before execution. |
| 6 | **B** | Persist execution checkpoint. |
| 7 | **A** | ReAct. |
| 8 | **D** | Plan and execute with runtime validation. |
| 9 | **C** | Evaluator-optimizer with iteration limit. |
| 10 | **B** | Verify actual external result. |

</details>
