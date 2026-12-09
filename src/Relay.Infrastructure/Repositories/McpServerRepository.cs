using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class McpServerRepository(RelayDbContext context) : GenericRepository<McpServer>(context), IMcpServerRepository
{
}
