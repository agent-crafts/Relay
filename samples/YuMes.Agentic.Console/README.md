# YuMes.Agentic.Console

A single-turn, real-model smoke test using the OpenAI API. The composition root configures the provider and DI; ArchitectSample uses only YuMes-owned contracts.

## Run

Requires .NET 10, an OpenAI API key and API billing or credits. Choose a model ID available to your API project. Set OPENAI_API_KEY and OPENAI_MODEL in your local environment using your preferred secret-management mechanism. Never commit API keys. ChatGPT subscriptions do not include API usage.

From the repository root:

```sh
dotnet restore YuMes.slnx
dotnet build YuMes.slnx --no-restore
dotnet test YuMes.slnx --no-build
dotnet run --project samples/YuMes.Agentic.Console -- "Design a distributed notification system."
```

Expected: a real text response from the selected model. Ctrl+C requests cancellation. Requests may consume provider quota or incur charges. No model response is simulated.

The sample does not change Relay.Web or introduce provider dependencies into the contracts project. Package compatibility, build and live inference must be verified before merging.
