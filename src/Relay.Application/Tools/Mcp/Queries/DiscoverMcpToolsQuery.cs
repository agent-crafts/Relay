using Mediator;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed record DiscoverMcpToolsQuery(
    string Endpoint,
    McpAuthenticationType AuthenticationType,
    string? BearerToken,
    DateTimeOffset? ExpiresAtUtc) : IQuery<IReadOnlyList<McpToolDescriptor>>
{
    public override string ToString() => nameof(DiscoverMcpToolsQuery);
}
