using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.Presentation.ViewModels;

public class CreateSessionViewModel
{
    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Description must be between 10 and 500 characters")]
    public string Description { get; set; } = default!;

    [Required(ErrorMessage = "Capacity is required")]
    [Range(0, 25, ErrorMessage = "Capacity must be between 0 and 25")]
    public int Capacity { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    [Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateTime StartDateOnly { get; set; }

    [Required(ErrorMessage = "Start time is required")]
    [Display(Name = "Start Time")]
    public string StartTimeOnly { get; set; } = "09:00";

    [Required(ErrorMessage = "End date is required")]
    [Display(Name = "End Date")]
    [DataType(DataType.Date)]
    public DateTime EndDateOnly { get; set; }

    [Required(ErrorMessage = "End time is required")]
    [Display(Name = "End Time")]
    public string EndTimeOnly { get; set; } = "10:00";

    [Required(ErrorMessage = "Trainer is required")]
    [Display(Name = "Trainer")]
    public int TrainerId { get; set; }

    [Required(ErrorMessage = "Category is required")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
}
