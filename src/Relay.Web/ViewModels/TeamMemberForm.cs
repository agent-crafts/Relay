using System.ComponentModel.DataAnnotations;
using Relay.Domain.Entities;

namespace Relay.Web.ViewModels;

public sealed class TeamMemberForm
{
    [Required, StringLength(TeamMember.NameLimit)]
    public string Name { get; set; } = "";
    [Required, StringLength(TeamMember.IconLimit)]
    public string Icon { get; set; } = "";
    [Required, StringLength(TeamMember.JobTitleLimit)]
    public string JobTitle { get; set; } = "";
    public Guid AgentId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid? ReportsToId { get; set; }
    [StringLength(TeamMember.DescriptionLimit)]
    public string? Description { get; set; }
    [StringLength(TeamMember.AdditionalInstructionsLimit)]
    public string? AdditionalInstructions { get; set; }
}
