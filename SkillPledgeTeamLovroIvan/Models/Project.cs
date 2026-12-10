using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SkillPledgeTeamLovroIvan.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    public DateTime Deadline { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Open;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public IdentityUser Owner { get; set; } = null!;

    public ICollection<Skill> SkillsNeeded { get; set; } = new List<Skill>();

    public ICollection<Pledge> Pledges { get; set; } = new List<Pledge>();
}
