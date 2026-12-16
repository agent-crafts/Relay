# Getting started with YuMes.Agentic

## Prerequisites

- .NET 10 SDK
- An OpenAI API key and model identifier

## Create a consumer application

From a directory outside the YuMes repository:

```sh
dotnet new console -n Agentic.Playground --framework net10.0
cd Agentic.Playground
```

## Installation

Install YuMes.Agentic and the DI container for the console application after preview.3 is published:

```sh
dotnet add package YuMes.Agentic --version 0.1.0-preview.3
dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.15
```

For local development, from a repository checkout:

```sh
dotnet pack sdk/YuMes.Agentic -c Release -p:PackageVersion=0.1.0-local -o ./artifacts/nuget
```

From the consumer directory, install the local package using the absolute path to the output directory (replace the placeholder):

```sh
dotnet nuget add source /absolute/path/to/artifacts/nuget --name YuMesLocal
dotnet add package YuMes.Agentic --version 0.1.0-local
dotnet add package Microsoft.Extensions.DependencyInjection --version 10.0.15
```

Ensure nuget.org is enabled for external dependencies. A single NuGet package delivers the complete agent execution SDK, including the runtime and public APIs. Use a fresh local version when repacking to avoid cached package contents.

Verify the installed SDK and its dependencies with `dotnet list package --include-transitive`. No additional YuMes packages are required.

Set OPENAI_API_KEY and OPENAI_MODEL environment variables using your local secret configuration. Never commit credentials.

## Run your first agent

Replace Program.cs with the following complete example:

```csharp
using Microsoft.Extensions.DependencyInjection;
using YuMes.Agentic;
using YuMes.Agentic.Abstractions.Core;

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

Run `dotnet run`. A successful live response requires valid credentials, model access and network connectivity. Provider charges may apply.

The runtime is scoped. Keep the scope alive until execution completes. The host can supply prior user/assistant turns through the request's History property.

See the [console sample](../samples/YuMes.Agentic.Console/) for additional examples and the [technical tutorial](yumes-agentic.md) for architecture. The examples below extend the quick start; registration alternatives replace the original registration, and DTO declarations belong after top-level statements.

## Conversation history

Use chronological completed turns supplied by the host:

```csharp
var followUp = await runner.RunAsync(request with
{
    History = new[] { new AgentConversationTurn(request.Input, response.Output) },
    Input = "When should I avoid this pattern?"
});
Console.WriteLine(followUp.Output);
```

The host must isolate conversation state by user and session and decide what history to retain.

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
    .UseOpenAI(apiKey, model)
    .UseLogging()
    .UseExecutionBudget();
```

### Per-run tool invocation budget

Set `MaxToolInvocations` on the request to override the configured budget for that execution. A positive override also enables the budget when no global budget is registered. Omit it to retain the default behavior.

## Function tools

Add these imports to the quick-start example:

```csharp
using YuMes.Agentic.Abstractions.Tools;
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
using YuMes.Agentic.Abstractions.Mcp;
```

Resolve IMcpToolDiscovery from the consumer scope. The following is an illustrative method for a trusted, configured public HTTPS MCP endpoint, not a live server example.

```csharp
var discovery = scope.ServiceProvider.GetRequiredService<IMcpToolDiscovery>();
var connection = new McpConnectionOptions(trustedEndpoint); // Uri supplied by the host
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

## Cancellation and error handling

Pass the host cancellation token to the runner. For example:

```csharp
using var cancellation = new CancellationTokenSource(TimeSpan.FromSeconds(30));
try
{
    var result = await runner.RunAsync(request, cancellation.Token);
    Console.WriteLine(result.Output);
}
catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
{
    Console.WriteLine("The caller cancelled the run.");
}
```

Handle other runtime and provider failures at the host boundary. Do not expose raw exception details or credentials to end users. Cancellation is cooperative and does not undo tool side effects. Avoid automatic retries of non-idempotent operations.

## ASP.NET Core integration

In an existing ASP.NET Core host, register the SDK before building the application:

```csharp
builder.Services.AddAgenticAI(options => options.UseOpenAI(apiKey, model));
```

Resolve IAgentRunner through request-scoped dependency injection and pass the request cancellation token to RunAsync. The host must authenticate callers, authorize agent and tool access, validate inputs and manage conversation state. Do not create a second root service provider.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| Package not found | Confirm preview.3 is published, the source is enabled and the version is exact. |
| Missing DI container APIs | Install Microsoft.Extensions.DependencyInjection in a standalone console host. |
| Provider authentication failure | Check secret configuration and model access without logging credentials. |
| No tool invocation | Check tool descriptions, authorization and model capabilities; invocation is model-directed. |
| MCP connection failure | Check trusted HTTPS endpoint, credentials, network access and outbound restrictions. |
| Structured output failure | Check model support and DTO compatibility. |

## Conversation state and limitations

Supply completed user/assistant turns through History. The runtime creates a fresh MAF agent for each run; persistent sessions, retrieval, context compaction and durable execution are not provided by this API. OpenAI is the configured provider supported by the public registration API. Keep configuration fixed after building the service provider.
