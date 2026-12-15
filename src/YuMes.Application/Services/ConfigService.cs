using Microsoft.Extensions.Configuration;
using Relay.Domain.Services;

namespace Relay.Application.Services;

internal sealed class ConfigService(IConfiguration configuration) : IConfigService
{
    public string? DefaultModel => configuration["AgenticAI:OpenAI:DefaultModel"];
}
