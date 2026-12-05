# ADR 0001 — Generic agent runtime boundary

- Status: Proposed
- Context: Application use cases must not depend on AI framework types or runtime implementations.
- Decision: Separate framework-free contracts into Relay.Agentic.Abstractions. Relay.Application references only the contracts for agent execution. Relay.Agentic implements them internally using Microsoft Agent Framework. Only DI registration is public in the implementation assembly. Host composition owns the model client.
- Consequences: Application code can substitute the runtime without AI framework dependencies. The initial result is text-only. No existing use case or Web composition root is wired yet. Build and real model execution must be verified before merge.
