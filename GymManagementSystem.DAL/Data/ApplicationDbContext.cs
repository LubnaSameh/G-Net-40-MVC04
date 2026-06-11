using Microsoft.EntityFrameworkCore;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Enums;

namespace GymManagementSystem.DAL.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<HealthRecord> HealthRecords => Set<HealthRecord>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Session> Sessions => Set<Session>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(20).IsRequired();
            entity.Property(e => e.City).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Street).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Photo).HasMaxLength(500);

            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Phone).IsUnique();

            entity.Property(e => e.Gender)
                  .HasConversion<string>()
                  .HasMaxLength(10);
        });

        modelBuilder.Entity<HealthRecord>(entity =>
        {
            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.Note).HasMaxLength(500);

            entity.HasOne(e => e.Member)
                  .WithOne(m => m.HealthRecord)
                  .HasForeignKey<HealthRecord>(e => e.MemberId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.HasOne(e => e.Member)
                  .WithMany(m => m.Memberships)
                  .HasForeignKey(e => e.MemberId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Plan)
                  .WithMany(p => p.Memberships)
                  .HasForeignKey(e => e.PlanId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Specialization).HasMaxLength(100);
            entity.Property(e => e.Photo).HasMaxLength(500);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.Property(e => e.Description).HasMaxLength(500).IsRequired();

            entity.HasOne(e => e.Trainer)
                  .WithMany(t => t.Sessions)
                  .HasForeignKey(e => e.TrainerId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Sessions)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}
