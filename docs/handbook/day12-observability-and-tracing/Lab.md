# Day 12 — Practice: Trace an engineering run

[Theory](README.md) · [Progress tracker](../outline.md)

**Status:** Planned — not implemented or verified

## Summary

Trace a run from request to outcome while protecting sensitive data.

## Business story

Illustrative business scenario: A user reports that an agent run took too long, but the team cannot see which model call or tool caused the delay.

## Purpose of the day

Trace a run from request to outcome while protecting sensitive data. The goal is to make engineering decisions easier to explain and verify.

## Business problem

Explain latency, failures and tool execution.

## Implementation and investigation steps

1. Define correlation identifiers.
2. Capture sanitized model/tool events.
3. Inspect failed run.

## Acceptance criteria

- Trace connects request to outcome without exposing secrets.

## Verification and evidence

Pending. Record approved issue, affected files, runnable commands, observed results, negative tests and limitations when this lab is performed. Do not treat this plan as an implementation record.
