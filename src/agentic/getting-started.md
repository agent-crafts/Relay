# Getting started with Relay.Agentic

## Prerequisites

- .NET 10 SDK
- An OpenAI API key and model identifier
- A checkout of this repository

## Installation

NuGet distribution is planned; package publication is not established by this guide. For now, add project references to both SDK projects from your own .NET console application. Adjust paths to your checkout.

```sh
dotnet add reference /path/to/Relay/src/agentic/Relay.Agentic.Abstractions/Relay.Agentic.Abstractions.csproj
dotnet add reference /path/to/Relay/src/agentic/Relay.Agentic/Relay.Agentic.csproj
dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.15
```

For local NuGet consumption, pack both projects with the same explicit version and add the output directory as a package source. From the repository root:

```sh
dotnet pack src/agentic/Relay.Agentic.Abstractions -c Release -p:PackageVersion=0.1.0-local -o ./artifacts/nuget
dotnet pack src/agentic/Relay.Agentic -c Release -p:PackageVersion=0.1.0-local -o ./artifacts/nuget
```

From the consumer project, add that directory as a NuGet source and install `Relay.Agentic` version `0.1.0-local`. The abstractions package is a transitive dependency. These are proposed local packaging commands, not a published release or a verified packaging test.

Set OPENAI_API_KEY and OPENAI_MODEL environment variables using your local secret configuration. Never commit credentials.

## Run an agent

```csharp
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic;
using Relay.Agentic.Abstractions.Core;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException("OPENAI_API_KEY is required.");
var model = Environment.GetEnvironmentVariable("OPENAI_MODEL")
    ?? throw new InvalidOperationException("OPENAI_MODEL is required.");

var services = new ServiceCollection();
services.AddAgenticAI(options => options.UseOpenAI(apiKey, model));

await using var provider = services.BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();
var runner = scope.ServiceProvider.GetRequiredService<IAgentRunner>();

var request = new AgentRunRequest { Agent = new AgentDefinition("Assistant", "Explain software architecture concisely."), Input = "What is CQRS?" };

AgentRunResponse response = await runner.RunAsync(request);
Console.WriteLine(response.Output);
```

The runtime is scoped. Keep the scope alive until execution completes. The host can supply prior user/assistant turns through the request's History property.

See the [console sample](../../samples/Relay.Agentic.Console/) for additional examples and the [technical tutorial](relay-agentic.md) for architecture. The examples below cover function tools, MCP and middleware.

## Structured output

Define a DTO and request it at execution time using a model that supports structured output:

```csharp
var decision = await runner.RunAsync<ArchitectureDecision>(request);
Console.WriteLine(decision.Output.Recommendation);

public sealed record ArchitectureDecision(string Recommendation);
```

No consumer JSON parsing is required. Unsupported model capabilities and invalid structured responses can fail the run. Validate business constraints separately.

## Agent runner logging

Lifecycle logging is disabled by default. Call `.UseLogging()` or set `options.EnableLogging = true` in the registration callback to enable it. Configure a logging provider in the host; host log-level filters still apply. This option does not control logging emitted independently by model providers or other host components.

## Fluent configuration

```csharp
services.AddAgenticAI()
    .UseOpenAI(apiKey, defaultModel)
    .UseLogging()
    .UseExecutionBudget();
```

### Per-run tool invocation budget

Set `MaxToolInvocations` on the request to override the configured budget for that execution. A positive override also enables the budget when no global budget is registered. Omit it to retain the default behavior.

## Function tools

Add these imports to the quick-start example:

```csharp
using Relay.Agentic.Abstractions.Tools;
```

```csharp
var tool = new FunctionDefinition(
    "add", "Add two integers", (int left, int right) => left + right);
var result = await runner.RunAsync(request with
{
    Input = "Use the add tool to calculate 12 plus 30.",
    Tools = new ToolDefinition[] { tool },
    MaxToolInvocations = 5
});
Console.WriteLine(result.Output);
```

The delegate signature supplies the input schema. Tool invocation is model-directed; the model may choose not to invoke a tool. Set the optional Authorize callback for protected functions. Do not expose unrestricted privileged operations.

## MCP discovery and execution

```csharp
using Relay.Agentic.Abstractions.Mcp;
```

Resolve IMcpToolDiscovery from the consumer scope. The following is an illustrative method for a trusted, configured public HTTPS MCP endpoint, not a live server example.

```csharp
var discovery = scope.ServiceProvider.GetRequiredService<IMcpToolDiscovery>();
var connection = new McpConnectionOptions(trustedEndpoint);
var metadata = await discovery.DiscoverAsync(connection);
```

Choose a permitted remote tool from the returned metadata. Construct a McpToolDefinition with a model-facing name, exact remote name, description and connection. Set its required Authorize callback to the host's real access policy; optionally set AuthorizeArguments to enforce argument-level rules. Include that definition in AgentRunRequest.Tools. Discovery does not grant permission to execute tools.

For authenticated servers, provide a credential reference in McpConnectionOptions and register a host implementation of IMcpCredentialProvider before building the service provider. It returns BearerCredential, BasicCredential or ApiKeyCredential. Resolve credentials from secure storage at execution time; never place them in instructions or tool descriptions. Discovery can accept an explicit temporary credential provider. Execution uses the registered provider.

## Custom middleware and execution policy

Register a class implementing IToolMiddleware with options.UseMiddleware<TMiddleware>(). Middleware is scoped per run and receives ToolInvocationContext, a next delegate and cancellation token. Invoke next at most once, propagate cancellation and avoid logging sensitive arguments. AbortRun requests cancellation of the entire execution.

```csharp
services.AddAgenticAI(options => options
    .UseOpenAI(apiKey, model)
    .UseRunTimeout(TimeSpan.FromMinutes(2))
    .UseExecutionBudget(budget => budget.MaxToolInvocations = 10));
```

Use this registration instead of the earlier quick-start registration. The default run timeout is two minutes. The tool budget counts invocation attempts, not tokens, and a request override replaces rather than caps the configured limit. Cancellation is cooperative.

## Conversation state and limitations

Supply completed user/assistant turns through History. The runtime creates a fresh MAF agent for each run; persistent sessions, retrieval, context compaction and durable execution are not provided by this API. OpenAI is the configured provider supported by the public registration API. Keep configuration fixed after building the service provider.
