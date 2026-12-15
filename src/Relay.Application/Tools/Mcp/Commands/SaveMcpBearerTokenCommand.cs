using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;
using Mediator;
using Relay.Application.Tools.Mcp.Queries;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Application.Tools.Mcp.Commands;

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
