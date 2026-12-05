using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using Relay.Agentic;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.ConsoleSample;

var token = Environment.GetEnvironmentVariable("GITHUB_TOKEN");
var model = Environment.GetEnvironmentVariable("GITHUB_MODEL");

if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(model))
{
    Console.Error.WriteLine("Set GITHUB_TOKEN and GITHUB_MODEL before running the sample.");
    return 1;
}

var services = new ServiceCollection();
services.AddSingleton<IChatClient>(_ => new OpenAIClient(
    new ApiKeyCredential(token),
    new OpenAIClientOptions { Endpoint = new Uri("https://models.github.ai/inference") })
    .GetChatClient(model).AsIChatClient());
services.AddRelayAgentic();
services.AddScoped<ArchitectSample>();

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cancellation.Cancel();
};

using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true
});
using var scope = provider.CreateScope();
var sample = scope.ServiceProvider.GetRequiredService<ArchitectSample>();
var input = args.Length == 0 ? "Design a distributed notification system." : string.Join(" ", args);

try
{
    var result = await sample.RunAsync(input, cancellation.Token);
    Console.WriteLine(result.Output);
    return 0;
}
catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
{
    Console.Error.WriteLine("Execution cancelled.");
    return 130;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Agent execution failed ({ex.GetType().Name}). Check model access and configuration.");
    return 1;
}
