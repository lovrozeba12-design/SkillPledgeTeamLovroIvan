using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using SkillPledgeTeamLovroIvan.Models;

namespace SkillPledgeTeamLovroIvan.ViewModels;

public class ProjectFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime? Deadline { get; set; }

    [EnumDataType(typeof(ProjectStatus))]
    public ProjectStatus Status { get; set; } = ProjectStatus.Open;

    public List<int> SelectedSkillIds { get; set; } = [];

    [ValidateNever]
    public List<SelectListItem> AvailableSkills { get; set; } = [];
}
