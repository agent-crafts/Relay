using Microsoft.AspNetCore.DataProtection;
using Relay.Application.Tools.Mcp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;
using Relay.Infrastructure.Repositories;

namespace Relay.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataProtection();
        services.AddScoped<IMcpCredentialStore, ProtectedMcpCredentialStore>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAgentRepository, AgentRepository>();
        services.AddScoped<IToolRepository, ToolRepository>();
        services.AddScoped<IMcpServerRepository, McpServerRepository>();
        services.AddScoped<IMcpCredentialRepository, McpCredentialRepository>();
        services.AddScoped<IMcpToolRepository, McpToolRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITeamDirectoryRepository, TeamDirectoryRepository>();
        return services.AddDbContext<RelayDbContext>(options => options.UseNpgsql(
            configuration.GetConnectionString("Relay") ?? throw new InvalidOperationException(
                "Set ConnectionStrings__Relay before using the PostgreSQL database.")));
    }
}