using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic;
using Relay.Agentic.ConsoleSample;

if (args is ["--lab-01"])
{
    return await NativeFunctionLab.RunAsync();
}

if (args.Length > 0)
{
    return await RunArchitectAsync(string.Join(" ", args));
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Relay Agentic Console");
    Console.WriteLine("---------------------");
    Console.WriteLine("1. Lab 01 - Native Function Anatomy (offline)");
    Console.WriteLine("2. Architect Sample (OpenAI)");
    Console.WriteLine("0. Exit");
    Console.Write("Select an option: ");

    var selection = Console.ReadLine();

    switch (selection?.Trim())
    {
        case null:
        case "0":
            return 0;

        case "1":
            var labResult = await NativeFunctionLab.RunAsync();
            Console.WriteLine($"Lab exit code: {labResult}");
            break;

        case "2":
            Console.Write("Prompt (Enter for default): ");
            var prompt = Console.ReadLine();

            if (prompt is null)
            {
                return 0;
            }

            var result = await RunArchitectAsync(
                string.IsNullOrWhiteSpace(prompt)
                    ? "Design a distributed notification system."
                    : prompt);

            Console.WriteLine($"Sample exit code: {result}");

            if (result == 130)
            {
                return result;
            }

            break;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}

static async Task<int> RunArchitectAsync(string input)
{
    var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
    var model = Environment.GetEnvironmentVariable("OPENAI_MODEL");

    if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(model))
    {
        Console.Error.WriteLine("Set OPENAI_API_KEY and OPENAI_MODEL before running the sample.");
        return 1;
    }

    var services = new ServiceCollection();
    services.AddAgenticAI(options => options.UseOpenAI(apiKey, model));
    services.AddScoped<ArchitectSample>();

    using var cancellation = new CancellationTokenSource();
    ConsoleCancelEventHandler cancelHandler = (_, e) =>
    {
        e.Cancel = true;
        cancellation.Cancel();
    };

    Console.CancelKeyPress += cancelHandler;

    try
    {
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using var scope = provider.CreateScope();
        var sample = scope.ServiceProvider.GetRequiredService<ArchitectSample>();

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
    finally
    {
        Console.CancelKeyPress -= cancelHandler;
    }

}
