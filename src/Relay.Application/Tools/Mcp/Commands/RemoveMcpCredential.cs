using Relay.Domain.Repositories;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class RemoveMcpCredentialHandler(IMcpServerRepository servers, IUnitOfWork unitOfWork)
{
    public async Task<McpAuthenticationResult> HandleAsync(Guid id, CancellationToken token)
    {
        var server = await servers.GetByIdAsync(id, token);
        if (server is null) return McpAuthenticationResult.ServerNotFound;
        if (server.AuthenticationType != McpAuthenticationType.BearerToken)
            return McpAuthenticationResult.InvalidSettings;
        server.RemoveCredential();
        await unitOfWork.SaveChangesAsync(token);
        return McpAuthenticationResult.Success;
    }
}
