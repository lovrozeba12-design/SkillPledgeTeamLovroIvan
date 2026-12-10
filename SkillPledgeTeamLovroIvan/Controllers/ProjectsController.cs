using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeamLovroIvan.Data;
using SkillPledgeTeamLovroIvan.Models;
using SkillPledgeTeamLovroIvan.ViewModels;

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
    public async Task<IActionResult> Create()
    {
        var model = new ProjectFormViewModel
        {
            AvailableSkills = await GetAvailableSkillsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(ProjectFormViewModel model)
    {
        var selectedSkills = await GetSelectedSkillsAsync(model);

        if (model.Deadline.HasValue && model.Deadline.Value.Date <= DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.Deadline), "The deadline must be in the future");
        }

        if (!ModelState.IsValid)
        {
            model.AvailableSkills = await GetAvailableSkillsAsync();
            return View(model);
        }

        var ownerId = userManager.GetUserId(User);
        if (ownerId is null)
        {
            return Challenge();
        }

        var project = new Project
        {
            Title = model.Title,
            Description = model.Description,
            Deadline = model.Deadline!.Value,
            Status = ProjectStatus.Open,
            OwnerId = ownerId,
            SkillsNeeded = selectedSkills
        };

        dbContext.Projects.Add(project);
        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var project = await dbContext.Projects
            .AsNoTracking()
            .Include(project => project.SkillsNeeded)
            .SingleOrDefaultAsync(project => project.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!IsOwner(project))
        {
            return Forbid();
        }

        ViewData["ShowStatus"] = true;
        var model = new ProjectFormViewModel
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description,
            Deadline = project.Deadline,
            Status = project.Status,
            SelectedSkillIds = project.SkillsNeeded.Select(skill => skill.Id).ToList(),
            AvailableSkills = await GetAvailableSkillsAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Edit(int id, ProjectFormViewModel model)
    {
        var project = await dbContext.Projects
            .Include(project => project.SkillsNeeded)
            .SingleOrDefaultAsync(project => project.Id == id);

        if (project is null)
        {
            return NotFound();
        }

        if (!IsOwner(project))
        {
            return Forbid();
        }

        if (model.Id != id)
        {
            return BadRequest();
        }

        var selectedSkills = await GetSelectedSkillsAsync(model);

        if (model.Deadline.HasValue
            && model.Deadline.Value.Date != project.Deadline.Date
            && model.Deadline.Value.Date <= DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.Deadline), "The deadline must be in the future");
        }

        if (!ModelState.IsValid)
        {
            ViewData["ShowStatus"] = true;
            model.AvailableSkills = await GetAvailableSkillsAsync();
            return View(model);
        }

        project.Title = model.Title;
        project.Description = model.Description;
        project.Deadline = model.Deadline!.Value;
        project.Status = model.Status;
        project.SkillsNeeded.Clear();
        foreach (var skill in selectedSkills)
        {
            project.SkillsNeeded.Add(skill);
        }

        await dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = project.Id });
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

    private async Task<List<SelectListItem>> GetAvailableSkillsAsync() =>
        await dbContext.Skills
            .AsNoTracking()
            .OrderBy(skill => skill.Name)
            .Select(skill => new SelectListItem(skill.Name, skill.Id.ToString()))
            .ToListAsync();

    private async Task<List<Skill>> GetSelectedSkillsAsync(ProjectFormViewModel model)
    {
        if (model.SelectedSkillIds.Count == 0)
        {
            ModelState.AddModelError(nameof(model.SelectedSkillIds), "Choose at least one skill");
            return [];
        }

        var skills = await dbContext.Skills
            .Where(skill => model.SelectedSkillIds.Contains(skill.Id))
            .ToListAsync();

        if (skills.Count != model.SelectedSkillIds.Distinct().Count())
        {
            ModelState.AddModelError(nameof(model.SelectedSkillIds), "Select valid skills");
        }

        return skills;
    }
}
