using Microsoft.EntityFrameworkCore;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.BLL.Services;

public class SessionService : ISessionService
{
    private readonly ApplicationDbContext _context;

    public SessionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SessionDto>> GetAllSessionsAsync()
    {
        var now = DateTime.Now;
        return await _context.Sessions
            .Include(s => s.Trainer)
            .Include(s => s.Category)
            .Select(s => new SessionDto
            {
                Id = s.Id,
                Description = s.Description,
                Capacity = s.Capacity,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                TrainerId = s.TrainerId,
                TrainerName = s.Trainer.Name,
                CategoryId = s.CategoryId,
                CategoryName = s.Category.CategoryName,
                AvailableSlots = s.Capacity
            })
            .ToListAsync();
    }

    public async Task<SessionDto?> GetSessionByIdAsync(int id)
    {
        var session = await _context.Sessions
            .Include(s => s.Trainer)
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session == null) return null;

        return new SessionDto
        {
            Id = session.Id,
            Description = session.Description,
            Capacity = session.Capacity,
            StartDate = session.StartDate,
            EndDate = session.EndDate,
            TrainerName = session.Trainer.Name,
            CategoryName = session.Category.CategoryName,
            AvailableSlots = session.Capacity
        };
    }

    public async Task CreateSessionAsync(CreateSessionDto dto)
    {
        var session = new Session
        {
            Description = dto.Description,
            Capacity = dto.Capacity,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            TrainerId = dto.TrainerId,
            CategoryId = dto.CategoryId
        };

        _context.Sessions.Add(session);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateSessionAsync(UpdateSessionDto dto)
    {
        var session = await _context.Sessions.FindAsync(dto.Id);
        if (session == null) return;

        session.Description = dto.Description;
        session.StartDate = dto.StartDate;
        session.EndDate = dto.EndDate;
        session.TrainerId = dto.TrainerId;

        _context.Sessions.Update(session);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSessionAsync(int id)
    {
        var session = await _context.Sessions.FindAsync(id);
        if (session == null) return;

        _context.Sessions.Remove(session);
        await _context.SaveChangesAsync();
    }
}
