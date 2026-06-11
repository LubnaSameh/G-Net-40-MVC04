namespace GymManagementSystem.BLL.DTOs;

public class UpdateMemberDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Photo { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int BuildingNumber { get; set; }
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
}
