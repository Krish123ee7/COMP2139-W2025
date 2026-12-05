using COMP2139_ICE2.Areas.ProjectManagement.Models;
using COMP2139_ICE2.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_ICE2.Areas.ProjectManagement.Controllers;

[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]")]
[Route("Project")]
public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProjectController> _logger;

    public ProjectController(ILogger<ProjectController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    // GET: Project/Index
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var projects = await _context.Projects
            .Include(p => p.ProjectTasks)
            .ToListAsync();

        _logger.LogInformation("Getting all projects.");

        ViewData["Title"] = "Projects";
        ViewBag.ProjectCount = projects.Count;

        return View(projects);
    }

    // GET: Project/Create
    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Create Project";
        return View();
    }

    // POST: Project/Create
    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project project)
    {
        if (ModelState.IsValid)
        {
            project.StartDate = ToUtc(project.StartDate);
            project.EndDate = ToUtc(project.EndDate);

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Project created");
            return RedirectToAction(nameof(Index));
        }

        return View(project);
    }

    // GET: Project/Details/{id}
    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var project = await _context.Projects
            .Include(p => p.ProjectTasks)
            .FirstOrDefaultAsync(p => p.ProjectId == id);

        if (project == null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Project Details";
        return View(project);
    }

    // GET: Project/Edit/{id}
    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var project = await _context.Projects.FindAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit Project";
        return View(project);
    }

    // POST: Project/Edit/{id}
    [HttpPost("Edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("ProjectId,Name,Description,StartDate,EndDate,Status")] Project project)
    {
        if (id != project.ProjectId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingProject = await _context.Projects.FindAsync(id);
            if (existingProject == null)
            {
                return NotFound();
            }

            try
            {
                existingProject.Name = project.Name;
                existingProject.Description = project.Description;
                existingProject.Status = project.Status;
                existingProject.StartDate = ToUtc(project.StartDate);
                existingProject.EndDate = ToUtc(project.EndDate);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ProjectExistsAsync(project.ProjectId))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(project);
    }

    // GET: Project/Delete/{id}
    [HttpGet("Delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.ProjectId == id);

        if (project == null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Delete Project";
        return View(project);
    }

    // POST: Project/DeleteConfirmed/{id}
    [HttpPost("DeleteConfirmed/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var project = await _context.Projects.FindAsync(id);

        if (project != null)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return NotFound();
    }

    // GET: Project/Search/{searchString?}
    [HttpGet("Search/{searchString?}")]
    public async Task<IActionResult> Search(string searchString)
    {
        var projectsQuery = _context.Projects
            .Include(p => p.ProjectTasks)
            .AsQueryable();

        bool searchPerformed = !string.IsNullOrWhiteSpace(searchString);

        if (searchPerformed)
        {
            var normalized = searchString.Trim().ToLower();
            projectsQuery = projectsQuery.Where(p =>
                p.Name.ToLower().Contains(normalized) ||
                (p.Description != null && p.Description.ToLower().Contains(normalized)));
        }

        var projects = await projectsQuery.ToListAsync();

        ViewData["Title"] = "Project Search";
        ViewData["SearchPerformed"] = searchPerformed;
        ViewData["SearchString"] = searchString;

        return View("Index", projects);
    }

    private async Task<bool> ProjectExistsAsync(int id)
    {
        return await _context.Projects.AnyAsync(e => e.ProjectId == id);
    }

    private DateTime ToUtc(DateTime input)
    {
        if (input.Kind == DateTimeKind.Utc)
            return input;
        if (input.Kind == DateTimeKind.Unspecified)
            return DateTime.SpecifyKind(input, DateTimeKind.Utc);
        return input.ToUniversalTime();
    }
}