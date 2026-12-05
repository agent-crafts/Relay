# ADR 0001 — Generic agent runtime boundary

- Status: Proposed
- Context: Relay needs executable agents without coupling the execution library to software engineering tasks or existing Agent Studio configuration entities.
- Decision: Keep Relay.Agentic inside the existing solution. Use Microsoft Agent Framework for agent creation and execution, accepting a host-configured IChatClient. Return native framework responses. Keep business-specific plans, policies and workflows outside the generic runtime unless a demonstrated reusable need arises.
- Consequences: The first increment supports single-turn agent creation and execution without persistence or provider-specific dependencies in Relay.Agentic. The host must configure a model and own credentials and authorization. Framework API compatibility and real model execution must be verified before merge.
