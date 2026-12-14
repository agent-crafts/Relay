using Relay.Application.Tools;
using Relay.Application.Tools.Mcp;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Application.Tools.Native.AgentManagement;
using Microsoft.Extensions.DependencyInjection;
using Relay.Domain.Services;
using Relay.Application.Services;
using Relay.Agentic.Abstractions.Tools;
using Relay.Application.Tools.Native;
using Relay.Application.Tools.Native.Commands;
using Relay.Application.Tools.Native.Queries;
using Relay.Application.Tools.Mcp.Commands;
using Relay.Application.Tools.Mcp.Queries;
using Relay.Application.Agents.Commands;
using Relay.Application.Agents.Queries;
using Relay.Application.TeamDirectory.Queries;
using Relay.Application.TeamDirectory.Commands;
using Relay.Application.Departments.Commands;
using Relay.Application.Departments.Queries;
using Relay.Application.Users.Commands;
using Relay.Application.Users.Queries;

using Relay.Application.Projects.Commands;
using Relay.Application.Projects.Queries;

namespace Relay.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddSingleton<IConfigService, ConfigService>()
            .AddScoped<ResolveGoogleUserHandler>().AddScoped<ListUsersHandler>().AddScoped<UpdateUserAccessHandler>()
            .AddScoped<ListAgentsHandler>().AddScoped<GetAgentHandler>().AddScoped<RunAgentPlaygroundHandler>()
            .AddScoped<IToolDefinitionProvider, ListEngineeringAgentsTool>()
            .AddScoped<AuthorizedToolProvider>()
            .AddScoped<IMcpCredentialProvider, StoredMcpCredentialProvider>()
            .AddScoped<NativeToolDefinitions>()
            .AddScoped<DiscoverNativeToolsHandler>()
            .AddScoped<RegisterNativeToolsHandler>()
            .AddScoped<ListMcpServersHandler>()
            .AddScoped<ListMcpServersByStatusHandler>()
            .AddScoped<GetMcpServerHandler>()
            .AddScoped<ListMcpServerToolsHandler>()
            .AddScoped<ListMcpServerToolDetailsHandler>()
            .AddScoped<DiscoverMcpToolsHandler>()
            .AddScoped<DiscoverMcpServerToolsHandler>()
            .AddScoped<AddMcpServerToolsHandler>()
            .AddScoped<RemoveMcpServerToolHandler>()
            .AddScoped<ImportMcpServerHandler>()
            .AddScoped<SetMcpServerStatusHandler>()
            .AddScoped<SaveMcpBearerTokenHandler>()
            .AddScoped<RemoveMcpCredentialHandler>()
            .AddScoped<ConfigureMcpAnonymousHandler>()
            .AddScoped<Relay.Application.Tools.Queries.ListToolsHandler>()
            .AddScoped<Relay.Application.Tools.Queries.GetToolHandler>()
            .AddScoped<Relay.Application.Tools.Commands.SetToolPermissionsHandler>()
            .AddScoped<Relay.Application.Tools.Commands.SetToolUserPermissionsHandler>()
            .AddScoped<Relay.Application.Tools.Commands.ManageToolHandler>()
            .AddScoped<Relay.Application.Tools.Commands.RenameToolHandler>()
            .AddScoped<CreateAgentHandler>().AddScoped<UpdateAgentHandler>().AddScoped<DeleteAgentHandler>().AddScoped<SetAgentStatusHandler>()
            .AddScoped<AddAgentDraftHandler>().AddScoped<UpdateAgentDraftHandler>().AddScoped<ActivateAgentVersionHandler>()
            .AddScoped<ListTeamDirectoryHandler>()
            .AddScoped<CreateTeamMemberHandler>().AddScoped<UpdateTeamMemberHandler>().AddScoped<DeleteTeamMemberHandler>()
            .AddScoped<ListDepartmentsHandler>().AddScoped<CreateDepartmentHandler>().AddScoped<UpdateDepartmentHandler>().AddScoped<DeleteDepartmentHandler>()
            .AddScoped<CreateProjectHandler>().AddScoped<UpdateProjectHandler>().AddScoped<DeleteProjectHandler>().AddScoped<AssignProjectMemberHandler>().AddScoped<RemoveProjectMemberHandler>().AddScoped<ListProjectsHandler>().AddScoped<ListAssignedProjectsHandler>().AddScoped<GetProjectHandler>().AddScoped<ListProjectMembersHandler>().AddScoped<CheckProjectAssignmentHandler>();
}