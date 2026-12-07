using System.ComponentModel.DataAnnotations;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Application.Users.Queries;

namespace Relay.Web.ViewModels;

public sealed class ProjectForm
{
    [Required, StringLength(Project.NameLimit)]
    public string Name { get; set; } = "";
    [StringLength(Project.DescriptionLimit)]
    public string? Description { get; set; }
    [StringLength(Project.LogoUrlLimit)]
    public string? LogoUrl { get; set; }

    public static bool IsSafeLogo(string? value) => string.IsNullOrWhiteSpace(value) ||
        (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps);
}

public sealed record ProjectMembersViewModel(Project Project, IReadOnlyList<ProjectMemberSummary> Members, UserPage Users);

public sealed record ProjectProfileViewModel(Project Project, IReadOnlyList<ProjectMemberSummary> Members);
