namespace GymManagementSystem.BLL.DTOs;

public class UpdateSessionDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TrainerId { get; set; }
}
