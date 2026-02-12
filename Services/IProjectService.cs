
using SimpleStone.Models;

namespace SimpleStone.Services;

public interface IProjectService
{
    List<Project> GetProjects();

    Project? GetProjectById(int Id);

    Project? GetProjectByIdForDate(int Id);

    void AddProject(Project project);

    void UpdateProject(Project project);

    void DeleteProject(int Id);
}