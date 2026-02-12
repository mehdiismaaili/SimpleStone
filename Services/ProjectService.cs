
using Microsoft.EntityFrameworkCore;
using SimpleStone.Data;
using SimpleStone.Models;

namespace SimpleStone.Services;

public class ProjectService : IProjectService
{
    private AppDbContext _context;

    public ProjectService(AppDbContext context)
    {
        this._context = context;
    }

    public List<Project> GetProjects()
    {
        return _context.Projects.ToList();
    }

    public Project? GetProjectById(int Id)
    {
        return _context.Projects.Find(Id);
    }

    public Project? GetProjectByIdForDate(int Id)
    {

        var project = _context.Projects
                              .AsNoTracking()
                              .FirstOrDefault(p => p.Id == Id);
        
        return project;
    }

    public void AddProject(Project project)
    {
        _context.Projects.Add(project);

        _context.SaveChanges();
    }

    public void UpdateProject(Project project)
    {
        _context.Projects.Update(project);

        _context.SaveChanges();
    }

    public void DeleteProject(int Id)
    {
        var project = _context.Projects.Find(Id);

        if (project != null)
        {
             _context.Projects.Remove(project);

             _context.SaveChanges();
        }
       
    }
}