using Forged.Models;
using Forged.Models.User;
using Forged.Models.Activity;
using Forged.Models.Workout;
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
    public DbSet<ActivityCategory> ActivityCategories { get; set; }
    public DbSet<ActivityField> ActivityFields { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Standardkategorier
        modelBuilder.Entity<ActivityCategory>().HasData(
            new ActivityCategory { Id = 1, Name = "Sports", IsDefault = true },
            new ActivityCategory { Id = 2, Name = "Running", IsDefault = true },
            new ActivityCategory { Id = 3, Name = "Calisthenics", IsDefault = true },
            new ActivityCategory { Id = 4, Name = "Strength Training", IsDefault = true },
            new ActivityCategory { Id = 5, Name = "Martial Arts", IsDefault = true },
            new ActivityCategory { Id = 6, Name = "Swimming", IsDefault = true },
            new ActivityCategory { Id = 7, Name = "Cycling", IsDefault = true }
        );

        // Standardaktiviteter
        modelBuilder.Entity<ActivityType>().HasData(
            new ActivityType { Id = 1, Name = "Football", ActivityCategoryId = 1, IsDefault = true },
            new ActivityType { Id = 2, Name = "Basketball", ActivityCategoryId = 1, IsDefault = true },
            new ActivityType { Id = 3, Name = "Tennis", ActivityCategoryId = 1, IsDefault = true },
            new ActivityType { Id = 4, Name = "Running", ActivityCategoryId = 2, IsDefault = true },
            new ActivityType { Id = 5, Name = "Calisthenics", ActivityCategoryId = 3, IsDefault = true },
            new ActivityType { Id = 6, Name = "Strength Training", ActivityCategoryId = 4, IsDefault = true },
            new ActivityType { Id = 7, Name = "Boxing", ActivityCategoryId = 5, IsDefault = true },
            new ActivityType { Id = 8, Name = "Swimming", ActivityCategoryId = 6, IsDefault = true },
            new ActivityType { Id = 9, Name = "Cycling", ActivityCategoryId = 7, IsDefault = true }
        );

        // WorkoutSession -> User
        modelBuilder.Entity<WorkoutSession>()
            .HasOne(w => w.User)
            .WithMany(u => u.WorkoutSessions)
            .HasForeignKey(w => w.UserId);

        // WorkoutSession -> ActivityType
        modelBuilder.Entity<WorkoutSession>()
            .HasOne(w => w.ActivityType)
            .WithMany(a => a.WorkoutSessions)
            .HasForeignKey(w => w.ActivityTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        // ActivityType -> ActivityCategory
        modelBuilder.Entity<ActivityType>()
            .HasOne(a => a.ActivityCategory)
            .WithMany(c => c.ActivityTypes)
            .HasForeignKey(a => a.ActivityCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // ActivityDetail -> WorkoutSession
        modelBuilder.Entity<ActivityDetail>()
            .HasOne(a => a.WorkoutSession)
            .WithMany(w => w.ActivityDetails)
            .HasForeignKey(a => a.WorkoutSessionId);

        // ActivityField -> ActivityType
        modelBuilder.Entity<ActivityField>()
            .HasOne(f => f.ActivityType)
            .WithMany(a => a.ActivityFields)
            .HasForeignKey(f => f.ActivityTypeId)
            .OnDelete(DeleteBehavior.Cascade);

        // ActivityCategory -> ApplicationUser
        modelBuilder.Entity<ActivityCategory>()
            .HasOne(c => c.User)
            .WithMany(u => u.ActivityCategories)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ActivityType -> ApplicationUser
        modelBuilder.Entity<ActivityType>()
            .HasOne(a => a.User)
            .WithMany(u => u.ActivityTypes)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ActivityField -> ApplicationUser
        modelBuilder.Entity<ActivityField>()
            .HasOne(f => f.User)
            .WithMany()
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ActivityDetail -> ActivityField
        modelBuilder.Entity<ActivityDetail>()
            .HasOne(a => a.ActivityField)
            .WithMany()
            .HasForeignKey(a => a.ActivityFieldId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}