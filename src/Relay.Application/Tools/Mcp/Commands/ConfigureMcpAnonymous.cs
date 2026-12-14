using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class ConfigureMcpAnonymousHandler(IMcpServerRepository servers, IUnitOfWork unitOfWork)
{
    public async Task<McpAuthenticationResult> HandleAsync(Guid id, CancellationToken token)
    {
        var server = await servers.GetByIdAsync(id, token);
        if (server is null) return McpAuthenticationResult.ServerNotFound;
        server.ConfigureAnonymousAuthentication();
        await unitOfWork.SaveChangesAsync(token);
        return McpAuthenticationResult.Success;
    }
}
