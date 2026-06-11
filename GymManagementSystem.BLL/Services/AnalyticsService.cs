using Microsoft.EntityFrameworkCore;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.DAL.Data;

namespace GymManagementSystem.BLL.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly ApplicationDbContext _context;

    public AnalyticsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AnalyticsDto> GetAnalyticsAsync()
    {
        var now = DateTime.Now;

        var totalMembers = await _context.Members.CountAsync();
        var activeMembers = await _context.Memberships
            .CountAsync(m => m.StartDate <= now && m.EndDate >= now);
        var totalTrainers = await _context.Trainers.CountAsync();
        var upcomingSessions = await _context.Sessions
            .CountAsync(s => s.StartDate > now);
        var ongoingSessions = await _context.Sessions
            .CountAsync(s => s.StartDate <= now && s.EndDate >= now);
        var completedSessions = await _context.Sessions
            .CountAsync(s => s.EndDate < now);

        return new AnalyticsDto
        {
            TotalMembers = totalMembers,
            ActiveMembers = activeMembers,
            TotalTrainers = totalTrainers,
            UpcomingSessions = upcomingSessions,
            OngoingSessions = ongoingSessions,
            CompletedSessions = completedSessions
        };
    }
}
