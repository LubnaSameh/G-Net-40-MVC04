using GymManagementSystem.BLL.DTOs;

namespace GymManagementSystem.BLL.Interfaces;

public interface ITrainerService
{
    Task<IEnumerable<TrainerDto>> GetAllTrainersAsync();
    Task<TrainerDto?> GetTrainerByIdAsync(int id);
    Task CreateTrainerAsync(TrainerDto dto);
    Task UpdateTrainerAsync(TrainerDto dto);
    Task DeleteTrainerAsync(int id);
}
