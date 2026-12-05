# Relay.Agentic — Foundation (GH-600 Days 1–2)

## Status

This change establishes a standalone `Relay.Agentic` .NET class library **inside** the existing Relay repository. It does **not** implement model inference, create agent instances, invoke actual tools, modify existing Agent Studio behavior, or introduce persistence.

## Responsibility boundaries

- **Planning**: `ImplementationPlan` and `PlanStep` represent proposed work.
- **Validation**: `PlanValidator` checks required fields, unique steps and an explicit action allow-list; schema correctness alone does not mean authorization.
- **Runtime**: `AgentRunStateMachine` constrains state transitions; a state transition does not perform the corresponding action.
- **Tools**: `IAgentTool` defines an asynchronous operation contract without granting permissions.

An application must validate actual resource-level authorization and enforce approval at execution time. The example allow-list is not a complete authorization framework.

## Dependency direction

```text
Relay.Agentic.Tests -> Relay.Agentic
Relay.Application (not yet integrated) -> Relay.Agentic (future, after review)
Relay.Agentic -> .NET BCL (foundation)
```

No changes to the domain model, persistence, existing features or database migrations are included.

## Intended follow-on work

1. Verify and integrate Microsoft Agent Framework and Microsoft.Extensions.AI packages against the repository's actual runtime, with a provider-neutral adapter.
2. Add an executable planning example using a configured model; do not store credentials in source control.
3. Introduce context-aware execution authorization, approval storage and audit evidence before enabling side-effecting tools.
4. Decide whether tool implementations belong in Infrastructure and whether execution state requires persistence.

## Validation

```sh
dotnet restore Relay.slnx
dotnet build Relay.slnx --no-restore
dotnet test Relay.slnx --no-build
```

Tests accompany the change; do not treat their presence as proof they were executed.
