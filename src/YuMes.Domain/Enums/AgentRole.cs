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