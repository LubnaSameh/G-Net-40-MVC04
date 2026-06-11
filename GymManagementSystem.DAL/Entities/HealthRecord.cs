namespace GymManagementSystem.DAL.Entities;

public class HealthRecord
{
    public int Id { get; set; }
    public decimal Height { get; set; }
    public decimal Weight { get; set; }
    public string BloodType { get; set; } = string.Empty;
    public string? Note { get; set; }

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
}
