using Microsoft.Extensions.Configuration;
using Relay.Application.Services;

namespace Relay.Infrastructure.Services;

internal sealed class ConfigService(IConfiguration configuration) : IConfigService
{
    public string? DefaultModel => configuration["AgenticAI:OpenAI:DefaultModel"];
}
