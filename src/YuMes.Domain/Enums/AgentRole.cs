using System.ComponentModel.DataAnnotations;

namespace YuMes.Domain.Enums;

public enum AgentRole
{
    Architect = 0,
    Coder = 1,
    Qa = 2,
    Reviewer = 3,
    Researcher = 4,
    Docs = 5,
    DevOps = 6,
    Planner = 7,

    [Display(Name = "Product Manager")]
    ProductManager = 8,

    [Display(Name = "UX/UI Designer")]
    Designer = 9,

    [Display(Name = "Software Engineer")]
    SoftwareEngineer = 10,

    [Display(Name = "QA Engineer")]
    QaEngineer = 11,

    [Display(Name = "DevOps Engineer")]
    DevOpsEngineer = 12,

    [Display(Name = "Security Analyst")]
    SecurityAnalyst = 13
}

public static class AgentRoleExtensions
{
    public static string GetDisplayName(this AgentRole role) => role switch
    {
        AgentRole.Qa => "QA",
        AgentRole.Docs => "Documentation",
        AgentRole.ProductManager => "Product Manager",
        AgentRole.Designer => "UX/UI Designer",
        AgentRole.SoftwareEngineer => "Software Engineer",
        AgentRole.QaEngineer => "QA Engineer",
        AgentRole.DevOpsEngineer => "DevOps Engineer",
        AgentRole.SecurityAnalyst => "Security Analyst",
        _ => role.ToString()
    };
}
    public static string GetIconName(this AgentRole role) => role switch
    {
        AgentRole.Planner => "agent-planner",
        AgentRole.Architect => "office",
        AgentRole.Coder or AgentRole.SoftwareEngineer => "agent-coder",
        AgentRole.Reviewer => "agent-reviewer",
        _ => "agents"
    };
