namespace GymManagementSystem.BLL.DTOs;

public class MemberDetailsDto
{
    public string Name { get; set; } = string.Empty;
    public string? PlanName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string? MembershipStartDate { get; set; }
    public string? MembershipEndDate { get; set; }
    public int BuildingNumber { get; set; }
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}
