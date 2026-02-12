
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SimpleStone.Models;

public class CreateTaskViewModel
{
    public int Id {get; set;}

    [Required(ErrorMessage = "Title can't be empty")]
    [StringLength(100)]
    public string TaskTitle {get; set;} = string.Empty;

    [Required(ErrorMessage = "Description can't be empty")]
    [StringLength(100)]
    public string TaskDescription {get; set;} = string.Empty;

    [Required(ErrorMessage = "Must Choose a Priority")]
    public PriorityEnum TaskPriority {get; set;}

    public IEnumerable<SelectListItem> ProjectOptions { get; set; } = new List<SelectListItem>();

    [Required(ErrorMessage = "Must Choose a due date")]
    public DateOnly TaskDueDate {get; set;}

    [Required(ErrorMessage = "Must Choose a Project")]
    public int ProjectId {get; set;}
}