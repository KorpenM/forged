using Forged.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Forged.Data;

public class ForgedDbContext : IdentityDbContext<ApplicationUser>
{
    public ForgedDbContext(DbContextOptions<ForgedDbContext> options)
        : base(options)
    {
    }

    public DbSet<WorkoutSession> WorkoutSessions { get; set; }
    public DbSet<ActivityDetail> ActivityDetails { get; set; }
    public DbSet<ActivityType> ActivityTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ActivityType>().HasData(
            new ActivityType { Id = 1, Name = "Gym", IsDefault = true },
            new ActivityType { Id = 2, Name = "Home Workout", IsDefault = true },
            new ActivityType { Id = 3, Name = "Calisthenics", IsDefault = true },
            new ActivityType { Id = 4, Name = "Running", IsDefault = true },
            new ActivityType { Id = 5, Name = "Cycling", IsDefault = true },
            new ActivityType { Id = 6, Name = "Yoga", IsDefault = true },
            new ActivityType { Id = 7, Name = "Team Sport", IsDefault = true },
            new ActivityType { Id = 8, Name = "Tennis", IsDefault = true },
            new ActivityType { Id = 9, Name = "Swimming", IsDefault = true },
            new ActivityType { Id = 10, Name = "Other", IsDefault = true }
        );

        modelBuilder.Entity<WorkoutSession>()
            .HasOne(w => w.User)
            .WithMany(u => u.WorkoutSessions)
            .HasForeignKey(w => w.UserId);

        modelBuilder.Entity<WorkoutSession>()
            .HasOne(w => w.ActivityType)
            .WithMany(a => a.WorkoutSessions)
            .HasForeignKey(w => w.ActivityTypeId);

        modelBuilder.Entity<ActivityDetail>()
            .HasOne(a => a.WorkoutSession)
            .WithMany(w => w.ActivityDetails)
            .HasForeignKey(a => a.WorkoutSessionId);
    }
}