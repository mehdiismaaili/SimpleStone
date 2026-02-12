

using Microsoft.EntityFrameworkCore;
using SimpleStone.Data;
using SimpleStone.Models;

namespace SimpleStone.Services;

public class WorkItemService : IWorkItemService
{
    private AppDbContext _context;

    public WorkItemService(AppDbContext context)
    {
        this._context = context;
    }

    public IEnumerable<WorkItem> GetWorkItems()
    {
        return _context.WorkItems
                    .Include(w => w.Project) 
                    .ToList();
    }

    public WorkItem? GetWorkItemById(int Id)
    {
        return _context.WorkItems.Find(Id);
    }

    public IEnumerable<WorkItem> WorkItemsByProjectId(int projectId)
    {
        return _context.WorkItems
                                .Include(w => w.Project)
                                .Where(w => w.ProjectId == projectId)
                                .ToList();
    }


    public WorkItem? GetWorkItemByIdForDate(int Id)
    {
        var workitem = _context.WorkItems
                              .AsNoTracking()
                              .FirstOrDefault(w => w.Id == Id);
        
        return workitem;
    }

    public void AddWorkItem(WorkItem workItem)
    {
        _context.WorkItems.Add(workItem);

        _context.SaveChanges();
    }

    public void UpdateWorkItem(WorkItem workItem)
    {
        _context.WorkItems.Update(workItem);

        _context.SaveChanges();        
    }

    public void DeleteWorkItem(int Id)
    {
        var workitem = _context.WorkItems.Find(Id);

        if (workitem != null)
        {
             _context.WorkItems.Remove(workitem);

             _context.SaveChanges();
        }
       
    }
}