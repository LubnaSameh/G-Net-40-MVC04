using GymManagementSystem.BLL.DTOs;

namespace GymManagementSystem.BLL.Interfaces;

public interface ISessionService
{
    Task<IEnumerable<SessionDto>> GetAllSessionsAsync();
    Task<SessionDto?> GetSessionByIdAsync(int id);
    Task CreateSessionAsync(CreateSessionDto dto);
    Task UpdateSessionAsync(UpdateSessionDto dto);
    Task DeleteSessionAsync(int id);
}
