using Microsoft.Extensions.Configuration;
using YuMes.Domain.Services;

namespace YuMes.Application.Services;

internal sealed class ConfigService(IConfiguration configuration) : IConfigService
{
    public string? DefaultModel => configuration["AgenticAI:OpenAI:DefaultModel"];
}
