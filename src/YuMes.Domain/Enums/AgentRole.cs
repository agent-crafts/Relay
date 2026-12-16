using System.ComponentModel.DataAnnotations;

namespace YuMes.Domain.Enums;

public enum AgentRole
{
    [Display(Name = "Product Manager")]
    ProductManager = 0,

    [Display(Name = "UX/UI Designer")]
    Designer = 1,

    [Display(Name = "Software Engineer")]
    SoftwareEngineer = 2,

    [Display(Name = "QA Engineer")]
    QaEngineer = 3,

    [Display(Name = "DevOps Engineer")]
    DevOpsEngineer = 4,

    [Display(Name = "Security Analyst")]
    SecurityAnalyst = 5
}

public static class AgentRoleExtensions
{
    public static string GetDisplayName(this AgentRole role) => role switch
    {
        AgentRole.ProductManager => "Product Manager",
        AgentRole.Designer => "UX/UI Designer",
        AgentRole.SoftwareEngineer => "Software Engineer",
        AgentRole.QaEngineer => "QA Engineer",
        AgentRole.DevOpsEngineer => "DevOps Engineer",
        AgentRole.SecurityAnalyst => "Security Analyst",
        _ => role.ToString()
    };

    public static string GetIconName(this AgentRole role) => role switch
    {
        AgentRole.ProductManager => "clipboard-list",
        AgentRole.Designer => "pen-tool",
        AgentRole.SoftwareEngineer => "code-xml",
        AgentRole.QaEngineer => "bug",
        AgentRole.DevOpsEngineer => "workflow",
        AgentRole.SecurityAnalyst => "shield-check",
        _ => "agents"
    };
}
