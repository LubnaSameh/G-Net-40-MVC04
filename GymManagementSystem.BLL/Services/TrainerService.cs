using Microsoft.EntityFrameworkCore;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.BLL.Services;

public class TrainerService : ITrainerService
{
    private readonly ApplicationDbContext _context;

    public TrainerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TrainerDto>> GetAllTrainersAsync()
    {
        return await _context.Trainers
            .Select(t => new TrainerDto
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Specialization = t.Specialization,
                Photo = t.Photo
            })
            .ToListAsync();
    }

    public async Task<TrainerDto?> GetTrainerByIdAsync(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null) return null;

        return new TrainerDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            Specialization = trainer.Specialization,
            Photo = trainer.Photo
        };
    }

    public async Task CreateTrainerAsync(TrainerDto dto)
    {
        var trainer = new Trainer
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Specialization = dto.Specialization,
            Photo = dto.Photo
        };

        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateTrainerAsync(TrainerDto dto)
    {
        var trainer = await _context.Trainers.FindAsync(dto.Id);
        if (trainer == null) return;

        trainer.Name = dto.Name;
        trainer.Email = dto.Email;
        trainer.Phone = dto.Phone;
        trainer.Specialization = dto.Specialization;
        trainer.Photo = dto.Photo;

        _context.Trainers.Update(trainer);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTrainerAsync(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null) return;

        _context.Trainers.Remove(trainer);
        await _context.SaveChangesAsync();
    }
}
