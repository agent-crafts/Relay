# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 12. These are not official exam items. Provisional: review after the lesson is completed.

## Question 1 — Single choice

A run is slow and its bottleneck is unknown. What should the engineering team do?

- **A.** Correlate model and tool spans with durations.
- **B.** Log every secret and prompt verbatim.
- **C.** Increase all timeouts without investigation.
- **D.** Measure only total request count.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Infer tool success from latency
- **B.** Correlate spans with run identity
- **C.** Redact sensitive telemetry
- **D.** Store API keys in traces

## Question 3 — Single choice

A trace spans multiple services. What should the engineering team do?

- **A.** Propagate correlation identifiers.
- **B.** Proceed based on the agent's confidence alone.
- **C.** Defer the relevant check until after consequential execution.
- **D.** Repeat the previous step without investigating the condition.

## Question 4 — Single choice

A tool span contains credentials. What should the engineering team do?

- **A.** Proceed based on the agent's confidence alone.
- **B.** Defer the relevant check until after consequential execution.
- **C.** Repeat the previous step without investigating the condition.
- **D.** Redact sensitive fields.

## Question 5 — Single choice

Latency varies by provider. What should the engineering team do?

- **A.** Defer the relevant check until after consequential execution.
- **B.** Repeat the previous step without investigating the condition.
- **C.** Measure provider-specific durations.
- **D.** Proceed based on the agent's confidence alone.

## Question 6 — Single choice

A run fails before tool execution. What should the engineering team do?

- **A.** Repeat the previous step without investigating the condition.
- **B.** Record the failure stage.
- **C.** Proceed based on the agent's confidence alone.
- **D.** Defer the relevant check until after consequential execution.

## Question 7 — Single choice

Trace volume is excessive. What should the engineering team do?

- **A.** Apply deliberate sampling.
- **B.** Proceed based on the agent's confidence alone.
- **C.** Defer the relevant check until after consequential execution.
- **D.** Repeat the previous step without investigating the condition.

## Question 8 — Single choice

A user reports a specific failure. What should the engineering team do?

- **A.** Proceed based on the agent's confidence alone.
- **B.** Defer the relevant check until after consequential execution.
- **C.** Repeat the previous step without investigating the condition.
- **D.** Locate the correlated run.

## Question 9 — Single choice

A tool returns an error. What should the engineering team do?

- **A.** Defer the relevant check until after consequential execution.
- **B.** Repeat the previous step without investigating the condition.
- **C.** Record outcome separately from duration.
- **D.** Proceed based on the agent's confidence alone.

## Question 10 — Single choice

A metric shows rising cost. What should the engineering team do?

- **A.** Repeat the previous step without investigating the condition.
- **B.** Measure token and tool usage.
- **C.** Proceed based on the agent's confidence alone.
- **D.** Defer the relevant check until after consequential execution.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Recommended decision / rationale |
| --- | --- | --- |
| 1 | **A** | Correlate model and tool spans with durations. |
| 2 | **B, C** | Correlate spans with run identity; Redact sensitive telemetry. |
| 3 | **A** | Propagate correlation identifiers. |
| 4 | **D** | Redact sensitive fields. |
| 5 | **C** | Measure provider-specific durations. |
| 6 | **B** | Record the failure stage. |
| 7 | **A** | Apply deliberate sampling. |
| 8 | **D** | Locate the correlated run. |
| 9 | **C** | Record outcome separately from duration. |
| 10 | **B** | Measure token and tool usage. |

</details>
