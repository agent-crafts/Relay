using System.ComponentModel.DataAnnotations;
using Relay.Domain.Entities;

namespace Relay.Web.ViewModels;

public sealed class DepartmentForm
{
    [Required, StringLength(Department.NameLimit)]
    public string Name { get; set; } = "";
}
