using YuMes.Agentic.Abstractions.Mcp.Authentication;
using Mediator;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tools.Mcp.Commands;

public sealed record SaveMcpBearerTokenCommand(Guid ServerId, string? BearerToken, DateTimeOffset? ExpiresAtUtc) : ICommand<McpAuthenticationResult>
{
    public override string ToString() => nameof(SaveMcpBearerTokenCommand);
}

public sealed class SaveMcpBearerTokenHandler(
    IMcpServerRepository servers,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    DiscoverMcpToolsHandler discovery) : ICommandHandler<SaveMcpBearerTokenCommand, McpAuthenticationResult>
{
    public ValueTask<McpAuthenticationResult> Handle(SaveMcpBearerTokenCommand command, CancellationToken token) =>
        new SaveMcpCredentialHandler(servers, protector, unitOfWork, discovery).Handle(
            new SaveMcpCredentialCommand(command.ServerId, McpAuthenticationType.BearerToken,
                new BearerCredential(command.BearerToken ?? string.Empty), command.ExpiresAtUtc), token);
}
