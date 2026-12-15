using Microsoft.AspNetCore.DataProtection;
using Relay.Domain.Services;
using Relay.Infrastructure.Security;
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
        services.AddScoped<ISecretProtector, DataProtectionSecretProtector>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAgentRepository, AgentRepository>();
        services.AddScoped<IToolRepository, ToolRepository>();
        services.AddScoped<IMcpServerRepository, McpServerRepository>();
        services.AddScoped<IMcpToolRepository, McpToolRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITeamDirectoryRepository, TeamDirectoryRepository>();
        return services.AddDbContextFactory<RelayDbContext>(options => options.UseNpgsql(
            configuration.GetConnectionString("Relay") ?? throw new InvalidOperationException(
                "Set ConnectionStrings__Relay before using the PostgreSQL database.")), ServiceLifetime.Scoped);
    }
}