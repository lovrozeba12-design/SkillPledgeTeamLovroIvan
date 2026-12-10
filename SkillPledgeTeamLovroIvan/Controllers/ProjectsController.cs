using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeamLovroIvan.Data;

namespace SkillPledgeTeamLovroIvan.Controllers;

public class ProjectsController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index()
    {
        var projects = await dbContext.Projects
            .AsNoTracking()
            .Include(project => project.SkillsNeeded)
            .OrderByDescending(project => project.CreatedAt)
            .ToListAsync();

        return View(projects);
    }

    public async Task<IActionResult> Details(int id)
    {
        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(project => project.Owner)
            .Include(project => project.SkillsNeeded)
            .SingleOrDefaultAsync(project => project.Id == id);

        return project is null ? NotFound() : View(project);
    }
}
