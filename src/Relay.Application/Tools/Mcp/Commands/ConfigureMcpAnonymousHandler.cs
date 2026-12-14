using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class ConfigureMcpAnonymousHandler(IMcpServerRepository servers, IUnitOfWork unitOfWork)
{
    public Task<McpAuthenticationResult> HandleAsync(Guid id, CancellationToken token) =>
        unitOfWork.ExecuteAsync(async ct =>
        {
            var server = await servers.GetByIdAsync(id, ct);
            if (server is null)
                return McpAuthenticationResult.ServerNotFound;

            server.ConfigureAnonymousAuthentication();

            return McpAuthenticationResult.Success;
        }, McpAuthenticationResult.Success, _ => McpAuthenticationResult.PersistenceConflict, token);
}
