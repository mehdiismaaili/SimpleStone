
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SimpleStone.Models;

public class ListTaksViewModel
{
    public IEnumerable<WorkItem> WorkItems {get; set;}

    public IEnumerable<SelectListItem> ProjectOptions { get; set; } = new List<SelectListItem>();

    public int? ProjectId {get; set;}



}