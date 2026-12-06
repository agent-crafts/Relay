# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 5. These are not official exam items. Provisional: review after the lesson is completed.

## Question 1 — Single choice

A structured plan passes schema validation but violates a business invariant. What should the engineering team do?

- **A.** Execute because the schema passed.
- **B.** Silently rewrite the requirement.
- **C.** Treat serialization as approval.
- **D.** Reject the plan at semantic validation.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Validate required fields
- **B.** Check business constraints
- **C.** Infer permission from valid JSON
- **D.** Skip validation for confident outputs

## Question 3 — Single choice

In an agentic engineering system, required field missing. What is the most appropriate response?

- **A.** Reject against schema.
- **B.** Proceed using the model's confidence without an independent check.
- **C.** Repeat the previous operation without examining its outcome.
- **D.** Disable the relevant runtime control to reduce friction.

## Question 4 — Single choice

In an agentic engineering system, valid schema but impossible deadline. What is the most appropriate response?

- **A.** Proceed using the model's confidence without an independent check.
- **B.** Repeat the previous operation without examining its outcome.
- **C.** Disable the relevant runtime control to reduce friction.
- **D.** Check business invariants.

## Question 5 — Single choice

In an agentic engineering system, unknown enum value. What is the most appropriate response?

- **A.** Repeat the previous operation without examining its outcome.
- **B.** Disable the relevant runtime control to reduce friction.
- **C.** Reject invalid contract value.
- **D.** Proceed using the model's confidence without an independent check.

## Question 6 — Single choice

In an agentic engineering system, model emits prose instead of JSON. What is the most appropriate response?

- **A.** Disable the relevant runtime control to reduce friction.
- **B.** Request bounded regeneration.
- **C.** Proceed using the model's confidence without an independent check.
- **D.** Repeat the previous operation without examining its outcome.

## Question 7 — Single choice

In an agentic engineering system, valid plan targets forbidden resource. What is the most appropriate response?

- **A.** Check authorization.
- **B.** Proceed using the model's confidence without an independent check.
- **C.** Repeat the previous operation without examining its outcome.
- **D.** Disable the relevant runtime control to reduce friction.

## Question 8 — Single choice

In an agentic engineering system, contract evolves. What is the most appropriate response?

- **A.** Proceed using the model's confidence without an independent check.
- **B.** Repeat the previous operation without examining its outcome.
- **C.** Disable the relevant runtime control to reduce friction.
- **D.** Version the schema.

## Question 9 — Single choice

In an agentic engineering system, downstream parser fails. What is the most appropriate response?

- **A.** Repeat the previous operation without examining its outcome.
- **B.** Disable the relevant runtime control to reduce friction.
- **C.** Record validation failure.
- **D.** Proceed using the model's confidence without an independent check.

## Question 10 — Single choice

In an agentic engineering system, optional field absent. What is the most appropriate response?

- **A.** Disable the relevant runtime control to reduce friction.
- **B.** Apply documented default only.
- **C.** Proceed using the model's confidence without an independent check.
- **D.** Repeat the previous operation without examining its outcome.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **D** | Reject the plan at semantic validation. |
| 2 | **A, B** | Validate required fields; Check business constraints. |
| 3 | **A** | Reject against schema. |
| 4 | **D** | Check business invariants. |
| 5 | **C** | Reject invalid contract value. |
| 6 | **B** | Request bounded regeneration. |
| 7 | **A** | Check authorization. |
| 8 | **D** | Version the schema. |
| 9 | **C** | Record validation failure. |
| 10 | **B** | Apply documented default only. |

</details>
