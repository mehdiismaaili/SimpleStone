

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleStone.Models;

public enum PriorityEnum
{
    Low,
    Medium,
    High
}
public class WorkItem
{
    public int Id {get; set;}

    [Required(ErrorMessage = "Title can't be empty")]
    [StringLength(100)]
    public string Title {get; set;} = string.Empty;

    [Required(ErrorMessage = "Description can't be empty")]
    [StringLength(100)]
    public string Description {get; set;} = string.Empty;
    
    [Required(ErrorMessage = "Must Choose a Priority")]
    public PriorityEnum Priority {get; set;}

    [Required(ErrorMessage = "Must Choose a parent project")]
    public int ProjectId {get; set;}

    [ForeignKey(nameof(ProjectId))]
    public Project Project {get; set;}

    [Required(ErrorMessage = "Must Choose a due date")]
    public DateOnly DueDate {get; set;}
}