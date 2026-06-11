using Microsoft.EntityFrameworkCore;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.DAL.Data;

namespace GymManagementSystem.BLL.Services;

public class PlanService : IPlanService
{
    private readonly ApplicationDbContext _context;

    public PlanService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PlanDto>> GetAllPlansAsync()
    {
        return await _context.Plans
            .Select(p => new PlanDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Duration = p.Duration,
                Description = p.Description,
                IsActive = p.IsActive
            })
            .ToListAsync();
    }

    public async Task<PlanDto?> GetPlanByIdAsync(int id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null) return null;

        return new PlanDto
        {
            Id = plan.Id,
            Name = plan.Name,
            Price = plan.Price,
            Duration = plan.Duration,
            Description = plan.Description,
            IsActive = plan.IsActive
        };
    }

    public async Task TogglePlanStatusAsync(int id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null) return;

        plan.IsActive = !plan.IsActive;
        _context.Plans.Update(plan);
        await _context.SaveChangesAsync();
    }
}
