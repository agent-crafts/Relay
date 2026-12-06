# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 10. These are not official exam items. Provisional: review after the lesson is completed.

## Question 1 — Single choice

An agent repeatedly omits a required constraint. What should the engineering team do?

- **A.** Remove the constraint from evaluation.
- **B.** Retry until an acceptable answer appears.
- **C.** Reproduce the failure and isolate contributing factors.
- **D.** Increase temperature without a baseline.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Create a regression case
- **B.** Discard unsuccessful runs
- **C.** Assume every failure is a model defect
- **D.** Capture relevant execution evidence

## Question 3 — Single choice

In an agentic engineering system, tool returns malformed data. What is the most appropriate response?

- **A.** Proceed using the model's confidence without an independent check.
- **B.** Repeat the previous operation without examining its outcome.
- **C.** Disable the relevant runtime control to reduce friction.
- **D.** Inspect tool result and parser.

## Question 4 — Single choice

In an agentic engineering system, model ignores relevant context. What is the most appropriate response?

- **A.** Repeat the previous operation without examining its outcome.
- **B.** Disable the relevant runtime control to reduce friction.
- **C.** Compare retrieval and reasoning evidence.
- **D.** Proceed using the model's confidence without an independent check.

## Question 5 — Single choice

In an agentic engineering system, failure occurs intermittently. What is the most appropriate response?

- **A.** Disable the relevant runtime control to reduce friction.
- **B.** Capture reproducible conditions.
- **C.** Proceed using the model's confidence without an independent check.
- **D.** Repeat the previous operation without examining its outcome.

## Question 6 — Single choice

In an agentic engineering system, authorization denied. What is the most appropriate response?

- **A.** Classify policy failure.
- **B.** Proceed using the model's confidence without an independent check.
- **C.** Repeat the previous operation without examining its outcome.
- **D.** Disable the relevant runtime control to reduce friction.

## Question 7 — Single choice

In an agentic engineering system, test fails after prompt change. What is the most appropriate response?

- **A.** Proceed using the model's confidence without an independent check.
- **B.** Repeat the previous operation without examining its outcome.
- **C.** Disable the relevant runtime control to reduce friction.
- **D.** Compare against baseline.

## Question 8 — Single choice

In an agentic engineering system, multiple causes possible. What is the most appropriate response?

- **A.** Repeat the previous operation without examining its outcome.
- **B.** Disable the relevant runtime control to reduce friction.
- **C.** Isolate variables.
- **D.** Proceed using the model's confidence without an independent check.

## Question 9 — Single choice

In an agentic engineering system, failure fixed once. What is the most appropriate response?

- **A.** Disable the relevant runtime control to reduce friction.
- **B.** Create regression case.
- **C.** Proceed using the model's confidence without an independent check.
- **D.** Repeat the previous operation without examining its outcome.

## Question 10 — Single choice

In an agentic engineering system, logs lack correlation. What is the most appropriate response?

- **A.** Add run identifiers.
- **B.** Proceed using the model's confidence without an independent check.
- **C.** Repeat the previous operation without examining its outcome.
- **D.** Disable the relevant runtime control to reduce friction.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **C** | Reproduce the failure and isolate contributing factors. |
| 2 | **A, D** | Create a regression case; Capture relevant execution evidence. |
| 3 | **D** | Inspect tool result and parser. |
| 4 | **C** | Compare retrieval and reasoning evidence. |
| 5 | **B** | Capture reproducible conditions. |
| 6 | **A** | Classify policy failure. |
| 7 | **D** | Compare against baseline. |
| 8 | **C** | Isolate variables. |
| 9 | **B** | Create regression case. |
| 10 | **A** | Add run identifiers. |

</details>
