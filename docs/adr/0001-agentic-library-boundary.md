# ADR 0001 — Introduce Relay.Agentic as an internal library

- Status: Proposed
- Context: GH-600 learning requires practical agent runtime, planning and tool safety concepts while Relay already has Agent Studio domain models and lifecycle invariants.
- Decision: Place a self-contained `src/Relay.Agentic` class library in the existing solution. Add dedicated tests. Keep agent execution lifecycle distinct from agent configuration/version lifecycle. Do not couple the library to Relay.Domain, persistence, web UI or a specific model provider in this initial change.
- Consequences: The library can be tested independently and integrated incrementally. Actual Microsoft Agent Framework and Microsoft.Extensions.AI adapter wiring, execution, policy enforcement and persistence are deferred to focused follow-on work.
- Alternatives considered: A separate repository (rejected by owner), direct changes to Agent Studio (rejected to avoid modifying its existing lifecycle), a speculative multi-package platform (deferred).
