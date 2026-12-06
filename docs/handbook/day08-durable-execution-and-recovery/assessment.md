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

Submit your selections before reviewing the reasoning with your instructor.
