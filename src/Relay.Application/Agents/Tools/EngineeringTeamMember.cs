namespace Relay.Application.Agents.Tools;

internal sealed record EngineeringTeamMember(Guid Id, string Name, string Role, string? Description, string ConfigurationStatus);
