using Mediator;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed record DiscoverMcpServerToolsQuery(McpServer Server) : IQuery<IReadOnlyList<McpToolDescriptor>>;
