# Day 04 — Practice: Atlas repository intelligence

[Theory](README.md) · [Progress tracker](../outline.md)

**Status:** In progress; offline lab merged, live tool integration pending

## Summary

Understand how tools connect an agent to external systems and how the runtime controls access.

## Business story

Illustrative business scenario: Atlas is asked to design a solution for GitHub issue #11. Today, an engineer must copy the issue and relevant code into the conversation. The target is for Atlas to retrieve that evidence itself, without permission to change the repository.

## Purpose of the day

Understand how tools connect an agent to external systems and how the runtime controls access. The business value is a more reliable, evidence-driven engineering workflow.

## Business problem

Analyze a real GitHub issue and repository context without manual copying.

## Implementation and investigation steps

1. Run native function lab.
2. Discover actual GitHub read tool contracts.
3. Decide REST/native or MCP integration.
4. Authorize repository reads.
5. Invoke from playground.
6. Verify evidence.

## Acceptance criteria

- Atlas reads issue #11 and relevant files.
- Denies writes and unauthorized repositories.
- Reports failures accurately.

## Verification and evidence



## Existing code and execution

[NativeFunctionLab.cs](../../../samples/Relay.Agentic.Console/NativeFunctionLab.cs) and [Program.cs](../../../samples/Relay.Agentic.Console/Program.cs) were merged in [PR #15](https://github.com/agent-crafts/Relay/pull/15). [CI run #7](https://github.com/agent-crafts/Relay/actions/runs/47656706983) passed build and automated tests before merge; direct lab execution remains unverified.

```bash
dotnet run --project samples/Relay.Agentic.Console -- --lab-01
```

Expected: function metadata and JSON schema, zero calls after creation, result 42, one call after invocation. Capture actual output before marking verified.

## Target business case

[Issue #11](https://github.com/agent-crafts/Relay/issues/11) is a closed historical CI issue suitable for read-only analysis. The target Atlas prompt is: Read issue #11, inspect relevant repository files and propose an implementation architecture grounded in evidence. No GitHub connection or tool permissions have been approved for this implementation yet. Test denied writes, missing issues, unavailable service and untrusted issue content. Do not invent tool execution results.


## Lab 02 — Agent Team Planning

**Status:** Approved business direction; implementation pending.

An engineering manager asks Atlas to recommend a work plan using the actual agents configured in Relay. Native functions expose existing application capabilities; GitHub MCP integration will follow separately.

### Incremental delivery

- [ ] Register native capabilities without exposing AI framework types to the Application layer.
- [ ] Resolve and bind only authorized tools for a run.
- [ ] Expose a minimal engineering team projection through the existing ListAgentsHandler.
- [ ] Expose an authorized agent profile projection.
- [ ] Produce an advisory team plan; do not persist assignments or infer duty availability from configuration status.
- [ ] Verify tool execution, authorization, cancellation and live model behavior.

Tool registration and authorization contracts must be agreed before runtime changes. No write tools, new persistence or GitHub integration are included in this increment.

### Step 01 — Native tool registration contract

The common ToolDefinition carries a stable name and semantic description. NativeToolDefinition derives from it and adds a trusted .NET delegate. AgentRunRequest.Tools accepts common definitions; MCP-specific definitions are deferred until the integration is designed. Unsupported tool types must be rejected during future resolution. The application supplies definitions per run, without referencing MEAI. Existing callers may omit tools. Registration does not invoke the handler or grant authorization. The runtime does not yet consume these definitions; resolution, validation, binding and execution are subsequent steps. Delegates must remain within their owning service scope and must never be deserialized from user input.

Implementation: [ToolDefinition](../../../src/agentic/Relay.Agentic.Abstractions/Tools/ToolDefinition.cs), [NativeToolDefinition](../../../src/agentic/Relay.Agentic.Abstractions/Tools/INativeToolDefinition.cs) and [AgentRunRequest](../../../src/agentic/Relay.Agentic.Abstractions/Runtime/AgentRunRequest.cs). Contract tests cover optional tools and non-invocation; execution verification is pending CI.

### Step 02 — Tool resolution and validation

The internal ToolResolver converts per-run definitions to MEAI AITool instances using AIFunctionFactory. It rejects null definitions, blank metadata, invalid names, duplicate names (case-insensitive), null native handlers and unsupported types. The 64-character ASCII identifier policy is a conservative Relay compatibility choice, not a universal tool standard. Resolution does not invoke business methods or establish authorization. Direct internal resolver tests are deferred in favor of public runtime behavior tests when binding is implemented. Production assemblies must not grant friend access to test assemblies. Runtime binding and CI verification remain pending.

Implementation: [ToolResolver](../../../src/agentic/Relay.Agentic/Tools/ToolResolver.cs).

### Step 03 — Runtime binding

AgentRuntime resolves supplied definitions before creating the model client and binds the resulting tools through ChatOptions.Tools. No tools preserves the previous null option. Only trusted application code may supply delegates; binding does not authorize business operations. Public-contract tests exercise rejection before provider initialization, without friend assemblies or API credentials. Successful model-driven invocation, cancellation and business authorization still require verification. No business tools are exposed by the application in this increment.

### Step 04 — Engineering team projection

The existing agent summary and repository projection now include the nullable agent description. The native tool projects ID, name, role, description and configuration status, omitting instructions and model configuration. Description helps distinguish agents with the same role; it is descriptive data, not executable instructions or proof of availability. Repository regression assertions cover populated, updated and null descriptions. The projection is implemented; Playground exposure remains pending agreement on the permission policy. CI verification is pending.

### Step 05 — Native tool registration and discovery

AddApplication registers ListEngineeringAgentsTool as a scoped INativeToolDefinition. Consumers can discover registered providers through IEnumerable<INativeToolDefinition> and obtain definitions using GetDefinition(). No additional registry is required. The scoped lifetime preserves the lifetime of the application query handler and repository. Registration and discovery do not grant permission or invoke handlers. No Playground consumer is wired yet; authorization policy and live execution remain pending. CI verification is pending.

### Step 06 — Owner Playground role-based authorization

The existing OwnerPolicy protects the HTTP entry point. After existing agent eligibility and version checks, RunAgentPlaygroundHandler discovers native definitions and grants only the exact list_engineering_agents name to AgentRole.Architect. Other roles receive no tools. Future registered tools are denied by default, including for architects. The role comes from persisted agent details, not the prompt or browser. This policy is scoped to the Owner Playground use case; it is not a general permission system or continuous revocation mechanism. Public handler tests cover all eight roles, exclusion of an unrelated write tool and disabled architects. CI and live invocation verification remain pending.

The Playground role policy is expressed as a private role-to-tool-name allowlist. Roles absent from the map receive no tools; names are matched ordinally. This refactoring preserves the approved policy and existing regression tests.

NativeToolPermissions centralizes the current Owner Playground role allowlist in Agents/NativeTools. The handler queries the policy rather than owning the map. Other execution contexts must explicitly establish their own authorization before exposing tools.
