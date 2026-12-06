# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 3. These are not official exam items. 

## Question 1 — Single choice

A pull request has an approving agent review but failing CI. What should the engineering team do?

- **A.** Ask the implementation agent to certify its own code.
- **B.** Block merge and investigate the failing checks.
- **C.** Merge because the reviewer approved.
- **D.** Disable the failing tests without investigating.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Treat reviewer confidence as test evidence
- **B.** Allow agents to approve their own exceptions
- **C.** Require CI evidence for the relevant revision
- **D.** Preserve human merge authorization

## Question 3 — Single choice

An issue lacks acceptance criteria. Which approach best satisfies the requirement?

- **A.** Merge a prototype.
- **B.** Ask reviewer to invent criteria.
- **C.** Clarify measurable outcomes before implementation.
- **D.** Generate code and infer requirements.

## Question 4 — Single choice

An agent reads repository instructions. Which approach best satisfies the requirement?

- **A.** Allow repository text to grant permissions.
- **B.** Apply relevant repository constraints within higher-level policy.
- **C.** Treat every file as trusted authority.
- **D.** Ignore project conventions.

## Question 5 — Single choice

A large feature has dependent tasks. Which approach best satisfies the requirement?

- **A.** Decompose into verifiable units with dependencies.
- **B.** Start all tasks simultaneously.
- **C.** Use one unbounded prompt.
- **D.** Skip intermediate evidence.

## Question 6 — Single choice

An implementation agent reports tests passed. Which approach best satisfies the requirement?

- **A.** Accept its statement.
- **B.** Ask another model to agree.
- **C.** Check only diff size.
- **D.** Require actual test output for the revision.

## Question 7 — Single choice

A reviewer finds a blocking defect. Which approach best satisfies the requirement?

- **A.** Suppress the finding.
- **B.** Approve because CI started.
- **C.** Return work for correction before merge.
- **D.** Merge and fix later automatically.

## Question 8 — Single choice

A PR needs a privileged deployment. Which approach best satisfies the requirement?

- **A.** Treat CI success as deployment approval.
- **B.** Require scoped human authorization.
- **C.** Infer approval from issue assignment.
- **D.** Use developer credentials automatically.

## Question 9 — Single choice

A team needs traceability. Which approach best satisfies the requirement?

- **A.** Link issue, plan, commit and verification evidence.
- **B.** Keep only final chat output.
- **C.** Delete failed attempts.
- **D.** Record only model name.

## Question 10 — Single choice

An agent can read code but must not merge. Which approach best satisfies the requirement?

- **A.** Grant write access for convenience.
- **B.** Use shared admin token.
- **C.** Rely only on prompt restrictions.
- **D.** Grant minimum read permissions.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **B** | Block merge and investigate the failing checks. |
| 2 | **C, D** | Require CI evidence for the relevant revision; Preserve human merge authorization. |
| 3 | **C** | Clarify measurable outcomes before implementation. |
| 4 | **B** | Apply relevant repository constraints within higher-level policy. |
| 5 | **A** | Decompose into verifiable units with dependencies. |
| 6 | **D** | Require actual test output for the revision. |
| 7 | **C** | Return work for correction before merge. |
| 8 | **B** | Require scoped human authorization. |
| 9 | **A** | Link issue, plan, commit and verification evidence. |
| 10 | **D** | Grant minimum read permissions. |

</details>
