using System.ComponentModel.DataAnnotations;

namespace Practical11_SmartCampus.Models;

public class CampusEvent
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string Location { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Event Date")]
    public DateTime EventDate { get; set; } = DateTime.Today;
}
