using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
using Relay.Application.Tools.Mcp.Queries;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class SetMcpServerStatusHandler(IMcpServerRepository servers, IUnitOfWork work)
{
    public Task<bool> HandleAsync(Guid id, bool enabled, CancellationToken token) =>
        work.ExecuteAsync(async ct =>
        {
            var server = await servers.GetByIdAsync(id, ct);
            if (server is null) return false;
            if (enabled) server.Enable(); else server.Disable();
            return true;
        }, true, _ => false, token);
}
