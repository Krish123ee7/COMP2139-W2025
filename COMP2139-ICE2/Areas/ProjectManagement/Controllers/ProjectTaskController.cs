using COMP2139_ICE2.Areas.ProjectManagement.Models;
using COMP2139_ICE2.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace COMP2139_ICE2.Areas.ProjectManagement.Controllers;

[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]")]
public class ProjectTaskController : Controller
{
    private readonly ILogger<ProjectTaskController> _logger;
    private readonly ApplicationDbContext _context;

    public ProjectTaskController(ILogger<ProjectTaskController> logger, ApplicationDbContext context)
    {
        _context = context;
        _logger = logger;
    }

    // GET: ProjectManagement/ProjectTask/Index
    [HttpGet]
    public async Task<IActionResult> Index(int projectId)
    {
        var tasks = await _context.ProjectTasks
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

        ViewBag.ProjectId = projectId;
        ViewData["Title"] = "Project Tasks";
        _logger.LogInformation("Getting project task with id{ProjectId}", projectId);

        return View(tasks);
    }

    // GET: ProjectManagement/ProjectTask/Details/{id}
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var task = await _context.ProjectTasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.ProjectTaskId == id);

        if (task == null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Task Details";
        return View(task);
    }

    // GET: ProjectManagement/ProjectTask/Create
    [HttpGet]
    public async Task<IActionResult> Create(int projectId)
    {
        var project = await _context.Projects.FindAsync(projectId);

        if (project == null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Create Task";
        var task = new ProjectTask
        {
            ProjectId = projectId,
            Title = string.Empty,
            Description = string.Empty
        };

        return View(task);
    }

    // POST: ProjectManagement/ProjectTask/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title", "Description", "ProjectId")] ProjectTask task)
    {
        if (ModelState.IsValid)
        {
            _context.ProjectTasks.Add(task);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { projectId = task.ProjectId });
        }

        ViewBag.Projects = new SelectList(
            await _context.Projects.ToListAsync(),
            "ProjectId",
            "Name",
            task.ProjectId);

        return View(task);
    }

    // GET: ProjectManagement/ProjectTask/Edit/{id}
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _context.ProjectTasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.ProjectTaskId == id);

        if (task == null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Edit Task";
        ViewBag.Projects = new SelectList(
            await _context.Projects.ToListAsync(),
            "ProjectId",
            "Name",
            task.ProjectId);

        return View(task);
    }

    // POST: ProjectManagement/ProjectTask/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("ProjectTaskId", "Title", "Description", "ProjectId")] ProjectTask task)
    {
        if (id != task.ProjectTaskId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingTask = await _context.ProjectTasks.FindAsync(id);
            if (existingTask == null)
            {
                return NotFound();
            }

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.ProjectId = task.ProjectId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { projectId = existingTask.ProjectId });
        }

        ViewBag.Projects = new SelectList(
            await _context.Projects.ToListAsync(),
            "ProjectId",
            "Name",
            task.ProjectId);

        return View(task);
    }

    // GET: ProjectManagement/ProjectTask/Delete/{id}
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _context.ProjectTasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.ProjectTaskId == id);

        if (task == null)
        {
            return NotFound();
        }

        ViewData["Title"] = "Delete Task";
        return View(task);
    }

    // POST: ProjectManagement/ProjectTask/DeleteConfirmed/{id}
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var task = await _context.ProjectTasks.FindAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        var projectId = task.ProjectId;
        _context.ProjectTasks.Remove(task);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { projectId });
    }

    // GET: ProjectManagement/ProjectTask/Search
    [HttpGet("Search")]
    public async Task<IActionResult> Search(int? projectId, string searchString)
    {
        var taskQuery = _context.ProjectTasks.AsQueryable();

        bool searchPerformed = !string.IsNullOrWhiteSpace(searchString);

        if (projectId.HasValue)
        {
            taskQuery = taskQuery.Where(t => t.ProjectId == projectId.Value);
        }

        if (searchPerformed)
        {
            var normalized = searchString.Trim().ToLower();
            taskQuery = taskQuery.Where(t =>
                t.Title.ToLower().Contains(normalized) ||
                (t.Description != null && t.Description.ToLower().Contains(normalized))
            );
        }

        var tasks = await taskQuery.ToListAsync();

        ViewBag.ProjectId = projectId;
        ViewData["SearchPerformed"] = searchPerformed;
        ViewData["SearchString"] = searchString;

        return View("Index", tasks);
    }
}