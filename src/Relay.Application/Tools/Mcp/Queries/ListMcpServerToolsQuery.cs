using Mediator;
using Relay.Domain.Entities;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed record ListMcpServerToolsQuery(Guid ServerId) : IQuery<IReadOnlyList<(McpTool RemoteTool, Tool Detail)>>;
