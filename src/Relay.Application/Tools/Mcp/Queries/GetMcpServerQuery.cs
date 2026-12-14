using Mediator;
using Relay.Domain.Entities;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed record GetMcpServerQuery(Guid ServerId) : IQuery<McpServer?>;
