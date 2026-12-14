using Mediator;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed record ConfigureMcpAnonymousCommand(Guid ServerId) : ICommand<McpAuthenticationResult>;

public sealed class ConfigureMcpAnonymousHandler(IMcpServerRepository servers, IUnitOfWork unitOfWork)
    : ICommandHandler<ConfigureMcpAnonymousCommand, McpAuthenticationResult>
{
    public async ValueTask<McpAuthenticationResult> Handle(ConfigureMcpAnonymousCommand command, CancellationToken token) =>
        await unitOfWork.ExecuteAsync(async ct =>
        {
            var server = await servers.GetByIdAsync(command.ServerId, ct);
            if (server is null)
                return McpAuthenticationResult.ServerNotFound;

            server.ConfigureAnonymousAuthentication();

            return McpAuthenticationResult.Success;
        }, McpAuthenticationResult.Success, _ => McpAuthenticationResult.PersistenceConflict, token);
}
