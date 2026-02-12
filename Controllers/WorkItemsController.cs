
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SimpleStone.Models;
using SimpleStone.Services;

namespace SimpleStone.Controllers;

public class WorkItemsController : Controller
{
    private IWorkItemService _workItemService;
    private IProjectService _projectService;

    public WorkItemsController(IWorkItemService workItemService, IProjectService projectService)
    {
        this._workItemService = workItemService;
        this._projectService = projectService;
    }

    public IActionResult Index(int projectId)
    {
        var workItems = (projectId > 0) 
        ? _workItemService.WorkItemsByProjectId(projectId) 
        : _workItemService.GetWorkItems();


    var projects = _projectService.GetProjects();
    var model = new ListTaksViewModel
    {
        WorkItems = workItems,
        ProjectOptions = new SelectList(projects, "Id", "Name"),
        ProjectId = projectId

    };

    return View(model);
    }

    // Get
    public IActionResult Create()
    {
        var CreatViewModel = new CreateTaskViewModel
        {
            TaskDueDate = DateOnly.FromDateTime(DateTime.Now),
            ProjectOptions = _projectService.GetProjects()
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name})
        };

        return View(CreatViewModel);
    }


    [HttpPost]
    public IActionResult Create(CreateTaskViewModel model)
    {

        if (!ModelState.IsValid)
        {
            model.ProjectOptions = _projectService.GetProjects()
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name});
            return View();
        }

        if(model.TaskDueDate < DateOnly.FromDateTime(DateTime.Now))
        {
            ModelState.AddModelError("TaskDueDate", "Due Date cant be in the past");

            model.ProjectOptions = _projectService.GetProjects()
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name});
            return View(model);
        }

        var ItemToSave = new WorkItem
        {
            Title = model.TaskTitle,
            Description  = model.TaskDescription,
            Priority = model.TaskPriority, 
            DueDate = model.TaskDueDate,
            ProjectId = model.ProjectId
        };

        _workItemService.AddWorkItem(ItemToSave);

        return RedirectToAction("Index");
    }

    
    public IActionResult Edit(int Id)
    {
        var workitem =_workItemService.GetWorkItemById(Id);

        if (workitem == null)
        {
            return NotFound();
        }


        var editViewModel = new EditTaskViewModel
        {
            TaskTitle = workitem.Title,
            TaskDescription = workitem.Description,
            TaskDueDate = workitem.DueDate,
            TaskPriority = workitem.Priority,
            ProjectId = workitem.ProjectId,
            ProjectOptions = _projectService.GetProjects()
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name})
        };

        return View(editViewModel);
    }


    [HttpPost]
    public IActionResult Edit(EditTaskViewModel model)
    {
        if(!ModelState.IsValid)
        {
            model.ProjectOptions = _projectService.GetProjects()
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name});
            return View(model);
        }

        var itemfordate = _workItemService.GetWorkItemByIdForDate(model.Id);

        if(itemfordate == null)
        {
            return NotFound();
        }

        if(model.TaskDueDate < itemfordate.DueDate)
        {
            ModelState.AddModelError("TaskDueDate", "Due Date cant be in the past");
            model.ProjectOptions = _projectService.GetProjects()
                    .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Name});
            return View(model);
        }

        var ItemToUpdate = new WorkItem
        {
            Id = model.Id,
            Title = model.TaskTitle,
            Description  = model.TaskDescription,
            Priority = model.TaskPriority, 
            DueDate = model.TaskDueDate,
            ProjectId = model.ProjectId
        };

        _workItemService.UpdateWorkItem(ItemToUpdate);

        return RedirectToAction("Index");
    }


    [HttpPost]
    public IActionResult Delete(int Id)
    {
        _workItemService.DeleteWorkItem(Id);

        return RedirectToAction("Index");
    }
}