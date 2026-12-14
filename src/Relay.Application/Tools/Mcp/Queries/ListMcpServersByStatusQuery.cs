using Mediator;
using Relay.Domain.Entities;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed record ListMcpServersByStatusQuery(bool? Enabled) : IQuery<IReadOnlyList<McpServer>>;
