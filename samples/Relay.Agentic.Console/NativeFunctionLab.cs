using System.ComponentModel;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Relay.Agentic.ConsoleSample;

internal static class NativeFunctionLab
{
    public static async Task<int> RunAsync()
    {
        var calculator = new CalculatorTools();

        var function = AIFunctionFactory.Create(
            calculator.Add,
            name: "add");

        Console.WriteLine($"Name: {function.Name}");
        Console.WriteLine($"Description: {function.Description}");
        Console.WriteLine("Schema:");
        Console.WriteLine(function.JsonSchema.GetRawText());
        Console.WriteLine($"Calls after creation: {calculator.InvocationCount}");

        var arguments = new AIFunctionArguments
        {
            ["first"] = JsonSerializer.SerializeToElement(17),
            ["second"] = JsonSerializer.SerializeToElement(25)
        };

        var result = await function.InvokeAsync(arguments);

        Console.WriteLine($"Result: {JsonSerializer.Serialize(result)}");
        Console.WriteLine($"Calls after invocation: {calculator.InvocationCount}");

        return calculator.InvocationCount == 1 &&
            JsonSerializer.Serialize(result) == "42" ? 0 : 1;
    }

    private sealed class CalculatorTools
    {
        public int InvocationCount { get; private set; }

        [Description("Adds two integer numbers.")]
        public int Add(
            [Description("The first integer.")] int first,
            [Description("The second integer.")] int second)
        {
            InvocationCount++;

            return checked(first + second);
        }
    }
}
