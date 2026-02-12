
using SimpleStone.Models;

namespace SimpleStone.Services;

public interface IWorkItemService
{
    IEnumerable<WorkItem> GetWorkItems();

    WorkItem? GetWorkItemById(int Id);

    WorkItem? GetWorkItemByIdForDate(int Id);

    IEnumerable<WorkItem> WorkItemsByProjectId(int ProjectId);

    void AddWorkItem(WorkItem workItem);

    void UpdateWorkItem(WorkItem workItem);

    void DeleteWorkItem(int Id);
}