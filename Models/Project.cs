using System.ComponentModel.DataAnnotations;
namespace SimpleStone.Models;

public class Project
{
    public int Id {get; set;}

    [Required(ErrorMessage = "Name can't be empty")]
    [StringLength(100)]
    public string Name {get; set;} = string.Empty;

    [Required(ErrorMessage = "Unique Code can't be empty")]
    [StringLength(10)]
    public string UniqueCode {get; set;} = string.Empty;

    [Required(ErrorMessage = "Must Choose a starting date for the project")]
    public DateOnly StartDate {get; set;}
}