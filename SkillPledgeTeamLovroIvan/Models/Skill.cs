using System.ComponentModel.DataAnnotations;

namespace SkillPledgeTeamLovroIvan.Models;

public class Skill
{
    public int Id { get; set; }

    [Required]
    [StringLength(60)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
