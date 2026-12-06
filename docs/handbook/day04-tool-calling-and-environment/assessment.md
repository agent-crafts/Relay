# Daily Assessment

[Theory](README.md) · [Lab](Lab.md) · [Progress outline](../outline.md)

Original GH-600-style practice questions for Day 4. These are not official exam items. 

## Question 1 — Single choice

Atlas discovers a repository write tool while assigned a read-only investigation. What should the engineering team do?

- **A.** Expose only authorized capabilities and enforce authorization at invocation.
- **B.** Expose every tool and rely on the prompt.
- **C.** Allow the call if the JSON schema is valid.
- **D.** Treat MCP discovery as permission to execute.

## Question 2 — Multiple select

In the same business scenario, which two controls should the team apply? **Select two.**

- **A.** Retry denied operations with elevated credentials
- **B.** Validate arguments against the contract
- **C.** Enforce authorization independently
- **D.** Trust tool descriptions as security policy

## Question 3 — Single choice

A C# function is registered but never called. Which approach best satisfies the requirement?

- **A.** Registration grants authorization.
- **B.** Registration exposes metadata without executing the function.
- **C.** Registration executes the function once.
- **D.** Schema generation proves remote success.

## Question 4 — Single choice

A tool receives an argument of the wrong type. Which approach best satisfies the requirement?

- **A.** Reject at schema or binding validation.
- **B.** Coerce arbitrary values silently.
- **C.** Execute and inspect side effects.
- **D.** Ask model to bypass binding.

## Question 5 — Single choice

A valid request violates a business rule. Which approach best satisfies the requirement?

- **A.** Accept because JSON is valid.
- **B.** Treat tool discovery as approval.
- **C.** Retry with broader access.
- **D.** Reject at semantic validation.

## Question 6 — Single choice

Authorization middleware cannot reach its policy service. Which approach best satisfies the requirement?

- **A.** Ask model to decide permission.
- **B.** Skip middleware for read tools.
- **C.** Fail closed before execution.
- **D.** Execute and audit later.

## Question 7 — Single choice

A team needs reusable remote capabilities across hosts. Which approach best satisfies the requirement?

- **A.** Use prompts as network transport.
- **B.** Consider MCP with explicit access policy.
- **C.** Embed every remote implementation in each host.
- **D.** Assume MCP replaces authorization.

## Question 8 — Single choice

A client receives a JSON-RPC response ID. Which approach best satisfies the requirement?

- **A.** Use it to correlate request and response.
- **B.** Treat it as guaranteed idempotency key.
- **C.** Use it as user identity.
- **D.** Treat it as permission token.

## Question 9 — Single choice

A tool call needs trusted tenant identity. Which approach best satisfies the requirement?

- **A.** Accept tenant identity from model arguments.
- **B.** Infer tenant from tool name.
- **C.** Use a global tenant.
- **D.** Inject identity from authenticated execution context.

## Question 10 — Single choice

A tool returns a successful transport response containing a business error. Which approach best satisfies the requirement?

- **A.** Ignore error payload.
- **B.** Repeat every request immediately.
- **C.** Inspect result contract before declaring success.
- **D.** Treat transport success as business success.

Submit your selections before reviewing the reasoning with your instructor.

## Correct Answers and Explanations

<details>
<summary>Reveal answer key after completing the assessment</summary>

| Question | Correct answer | Explanation |
| --- | --- | --- |
| 1 | **A** | Filter the exposed capabilities and enforce authorization at invocation. Discovery is not permission. |
| 2 | **B, C** | Contract validation and authorization are independent controls; valid arguments do not establish permission. |
| 3 | **B** | Function registration exposes metadata. The function executes only when invoked. |
| 4 | **A** | Reject incompatible arguments at schema or binding validation before execution. |
| 5 | **D** | Semantic validation checks business rules beyond structural validity. |
| 6 | **C** | Fail closed when authorization cannot be established; do not execute the operation. |
| 7 | **B** | MCP supports reusable remote capabilities across compatible hosts, but explicit access controls remain necessary. |
| 8 | **A** | A JSON-RPC response ID correlates a response with its request; it does not guarantee idempotency or authorization. |
| 9 | **D** | Tenant identity must come from trusted authenticated execution context rather than model-generated arguments. |
| 10 | **C** | Transport success does not establish business success. Inspect the tool result contract and its error information. |

</details>
