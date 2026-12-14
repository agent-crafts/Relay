using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class SetMcpServerStatusHandler(IMcpServerRepository servers, IUnitOfWork unitOfWork)
{
    public Task<bool> HandleAsync(Guid id, bool enabled, CancellationToken token) =>
        unitOfWork.ExecuteAsync(async ct =>
        {
            var server = await servers.GetByIdAsync(id, ct);
            if (server is null)
                return false;

            if (enabled)
                server.Enable();
            else
                server.Disable();

            return true;
        }, true, _ => false, token);
}
