
using Microsoft.AspNetCore.Mvc;
using SimpleStone.Data;
using SimpleStone.Models;
using SimpleStone.Services;

namespace SimpleStone.Controllers;

public class ProjectsController : Controller
{

    private IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        this._projectService = projectService;
    }


    // Get
    public IActionResult Index()
    {
        var AllProjects = _projectService.GetProjects();

        return View(AllProjects);
    }

    // Get
    public IActionResult Create()
    {
        return View();
    }


    // Post
    [HttpPost]
    public IActionResult Create(Project project)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }

        if(project.StartDate < DateOnly.FromDateTime(DateTime.Now))
        {
            ModelState.AddModelError("StartDate", "Start Date cant be in the past");
            return View();
        }

        _projectService.AddProject(project);

        return RedirectToAction("Index");
    }


    // Get
    public IActionResult Edit(int Id)
    {

        var project = _projectService.GetProjectById(Id);

        if (project == null)
        {
            return NotFound();
        }

        return View(project);
    }


    // Post
    [HttpPost]
    public IActionResult Edit(Project project)
    {
        

        if (!ModelState.IsValid)
        {
            return View();
        }

        var projectfordate = _projectService.GetProjectByIdForDate(project.Id);
        
        if(projectfordate == null)
        {
            return NotFound();
        }
        
        if(project.StartDate < projectfordate.StartDate)
        {
            ModelState.AddModelError("StartDate", "Start Date cant be in the past");
            return View(project);
        }

        _projectService.UpdateProject(project);

        return RedirectToAction("Index");
    }


    // Post
    [HttpPost]
    public IActionResult Delete(int Id)
    {
        _projectService.DeleteProject(Id);

        return RedirectToAction("Index");
    }

    
}