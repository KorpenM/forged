using Forged.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Forged.Data;

public class ForgedDbContext : IdentityDbContext<ApplicationUser>
{
    public ForgedDbContext(
        DbContextOptions<ForgedDbContext> options)
        : base(options)
    {
    }

    public DbSet<WorkoutSession> WorkoutSessions { get; set; }
    public DbSet<ActivityDetail> ActivityDetails { get; set; }
    public DbSet<ActivityType> ActivityTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<WorkoutSession>()
            .HasOne(w => w.User)
            .WithMany(u => u.WorkoutSessions)
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkoutSession>()
            .HasOne(w => w.ActivityType)
            .WithMany(a => a.WorkoutSessions)
            .HasForeignKey(w => w.ActivityTypeId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ActivityType>()
            .HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ActivityDetail>()
            .HasOne(a => a.WorkoutSession)
            .WithMany(w => w.ActivityDetails)
            .HasForeignKey(a => a.WorkoutSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}