namespace GymManagementSystem.BLL.DTOs;

public class SessionDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int AvailableSlots { get; set; }

    public string DateDisplay => $"{StartDate:MMM dd , yyyy}";
    public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
    public TimeSpan Duration => EndDate - StartDate;
    public string Status
    {
        get
        {
            if (StartDate > DateTime.Now)
                return "Upcoming";
            else if (StartDate <= DateTime.Now && EndDate >= DateTime.Now)
                return "Ongoing";
            else
                return "Completed";
        }
    }
}
