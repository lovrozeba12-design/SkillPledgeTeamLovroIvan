using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeamLovroIvan.Data;
using SkillPledgeTeamLovroIvan.Models;

namespace SkillPledgeTeamLovroIvan.Controllers;

public class ProjectsController(
    ApplicationDbContext dbContext,
    UserManager<IdentityUser> userManager) : Controller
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

        ViewData["CurrentUserId"] = userManager.GetUserId(User);

        return project is null ? NotFound() : View(project);
    }

    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(project => project.Pledges)
            .SingleOrDefaultAsync(project => project.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!IsOwner(project))
        {
            return Forbid();
        }

        return View(project);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var project = await dbContext.Projects
            .SingleOrDefaultAsync(project => project.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!IsOwner(project))
        {
            return Forbid();
        }

        dbContext.Projects.Remove(project);
        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool IsOwner(Project project) =>
        project.OwnerId == userManager.GetUserId(User);
}
