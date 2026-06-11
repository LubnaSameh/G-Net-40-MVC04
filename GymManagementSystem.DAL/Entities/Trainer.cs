namespace GymManagementSystem.DAL.Entities;

public class Trainer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public string? Photo { get; set; }

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
