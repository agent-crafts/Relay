using Relay.Application.Tools.NativeTools.AgentManagement;
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Tools;
using Relay.Application.Tools.NativeTools;
using Relay.Application.Agents.Commands;
using Relay.Application.Agents.Queries;
using Relay.Application.TeamDirectory.Queries;
using Relay.Application.TeamDirectory.Commands;
using Relay.Application.Departments.Commands;
using Relay.Application.Departments.Queries;
using Relay.Application.Users.Commands;
using Relay.Application.Users.Queries;

namespace Relay.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddScoped<ResolveGoogleUserHandler>().AddScoped<ListUsersHandler>().AddScoped<UpdateUserAccessHandler>()
            .AddScoped<ListAgentsHandler>().AddScoped<GetAgentHandler>().AddScoped<RunAgentPlaygroundHandler>()
            .AddScoped<INativeToolDefinition, ListEngineeringAgentsTool>()
            .AddScoped<CreateAgentHandler>().AddScoped<UpdateAgentHandler>().AddScoped<DeleteAgentHandler>().AddScoped<SetAgentStatusHandler>()
            .AddScoped<AddAgentDraftHandler>().AddScoped<UpdateAgentDraftHandler>().AddScoped<ActivateAgentVersionHandler>()
            .AddScoped<ListTeamDirectoryHandler>()
            .AddScoped<CreateTeamMemberHandler>().AddScoped<UpdateTeamMemberHandler>().AddScoped<DeleteTeamMemberHandler>()
            .AddScoped<ListDepartmentsHandler>().AddScoped<CreateDepartmentHandler>().AddScoped<UpdateDepartmentHandler>().AddScoped<DeleteDepartmentHandler>();
}