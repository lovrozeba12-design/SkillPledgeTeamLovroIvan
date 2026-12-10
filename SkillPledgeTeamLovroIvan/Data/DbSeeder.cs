using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeamLovroIvan.Models;

namespace SkillPledgeTeamLovroIvan.Data;

public static class DbSeeder
{
    private const string DemoPassword = "Demo!2026";

    private static readonly (string UserName, string Email)[] DemoUsers =
    [
        ("alex.morgan", "alex.morgan@skillpledge.local"),
        ("samira.chen", "samira.chen@skillpledge.local")
    ];

    private static readonly string[] SkillNames =
    [
        "Marketing",
        "Business plan",
        "Graphic design",
        "UX design",
        "Web development",
        "Mobile development",
        "Data analysis",
        "Financial planning",
        "Legal advice",
        "Social media",
        "Photography & video",
        "Copywriting"
    ];

    public static async Task SeedAsync(
        ApplicationDbContext dbContext,
        UserManager<IdentityUser> userManager)
    {
        await dbContext.Database.MigrateAsync();

        var hasDomainData =
            await dbContext.Projects.AnyAsync() ||
            await dbContext.Skills.AnyAsync() ||
            await dbContext.Pledges.AnyAsync();

        var users = new Dictionary<string, IdentityUser?>();
        foreach (var (userName, email) in DemoUsers)
        {
            users[email] = await EnsureDemoUserAsync(
                userManager,
                userName,
                email,
                createIfMissing: !hasDomainData);
        }

        if (hasDomainData)
        {
            return;
        }

        var alex = users["alex.morgan@skillpledge.local"]
            ?? throw new InvalidOperationException("The Alex demo account could not be seeded.");
        var samira = users["samira.chen@skillpledge.local"]
            ?? throw new InvalidOperationException("The Samira demo account could not be seeded.");
        var skills = SkillNames
            .Select(name => new Skill { Name = name })
            .ToDictionary(skill => skill.Name);
        dbContext.Skills.AddRange(skills.Values);

        var projects = new[]
        {
            new Project
            {
                Title = "Campus Food Sharing Map",
                Description = "Build a student-led map that helps campus communities share surplus food safely and reduce waste.",
                Deadline = DateTime.UtcNow.AddDays(75),
                OwnerId = alex.Id,
                SkillsNeeded = [skills["Web development"], skills["UX design"], skills["Data analysis"]]
            },
            new Project
            {
                Title = "River Biodiversity Field Guide",
                Description = "Create an accessible digital field guide documenting local river species and practical conservation actions.",
                Deadline = DateTime.UtcNow.AddDays(110),
                OwnerId = samira.Id,
                SkillsNeeded = [skills["Photography & video"], skills["Copywriting"], skills["Marketing"]]
            },
            new Project
            {
                Title = "Accessible Student Housing Toolkit",
                Description = "Develop a multilingual toolkit to help students assess housing accessibility and communicate accommodation needs.",
                Deadline = DateTime.UtcNow.AddDays(90),
                OwnerId = alex.Id,
                SkillsNeeded = [skills["Graphic design"], skills["Legal advice"], skills["UX design"]]
            },
            new Project
            {
                Title = "Community Health Workshop Series",
                Description = "Organize peer-led workshops that share evidence-based wellbeing resources with international students.",
                Deadline = DateTime.UtcNow.AddDays(60),
                OwnerId = samira.Id,
                SkillsNeeded = [skills["Marketing"], skills["Social media"], skills["Photography & video"]]
            }
        };
        dbContext.Projects.AddRange(projects);
        dbContext.Pledges.AddRange(
            new Pledge
            {
                Project = projects[0],
                UserId = samira.Id,
                Skill = skills["UX design"],
                Hours = 8,
                Message = "I can help test early layouts with students."
            },
            new Pledge
            {
                Project = projects[1],
                UserId = alex.Id,
                Skill = skills["Photography & video"],
                Hours = 5,
                Message = "Happy to contribute field photos for the guide."
            });

        await dbContext.SaveChangesAsync();
    }

    private static async Task<IdentityUser?> EnsureDemoUserAsync(
        UserManager<IdentityUser> userManager,
        string userName,
        string email,
        bool createIfMissing)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            if (!createIfMissing)
            {
                return null;
            }

            user = new IdentityUser
            {
                UserName = userName,
                Email = email,
                EmailConfirmed = true
            };
            var createResult = await userManager.CreateAsync(user, DemoPassword);
            EnsureSucceeded(createResult);
            return user;
        }

        if (string.IsNullOrEmpty(user.PasswordHash))
        {
            var addPasswordResult = await userManager.AddPasswordAsync(user, DemoPassword);
            EnsureSucceeded(addPasswordResult);
        }

        return user;
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not seed a demo account: {errors}");
        }
    }
}
