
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
    public DbSet<ActivityFieldOverride> ActivityFieldOverrides { get; set; }
    public DbSet<ActivityGroupNote> ActivityGroupNotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Standardcategories
        modelBuilder.Entity<ActivityCategory>().HasData(
            new ActivityCategory { Id = 1, Name = "Sports", IsDefault = true },
            new ActivityCategory { Id = 2, Name = "Running", IsDefault = true },
            new ActivityCategory { Id = 3, Name = "Calisthenics", IsDefault = true },
            new ActivityCategory { Id = 4, Name = "Strength Training", IsDefault = true },
            new ActivityCategory { Id = 5, Name = "Martial Arts", IsDefault = true },
            new ActivityCategory { Id = 6, Name = "Swimming", IsDefault = true },
            new ActivityCategory { Id = 7, Name = "Cycling", IsDefault = true }
        );

        // Standardactivities
        modelBuilder.Entity<ActivityType>().HasData(
            new ActivityType { Id = 1, Name = "Football", ActivityCategoryId = 1, IsDefault = true },
            new ActivityType { Id = 2, Name = "Basketball", ActivityCategoryId = 1, IsDefault = true },
            new ActivityType { Id = 3, Name = "Tennis", ActivityCategoryId = 1, IsDefault = true },
            new ActivityType { Id = 4, Name = "Running", ActivityCategoryId = 2, IsDefault = true },
            new ActivityType { Id = 5, Name = "Calisthenics", ActivityCategoryId = 3, IsDefault = true },
            new ActivityType { Id = 6, Name = "Strength Training", ActivityCategoryId = 4, IsDefault = true },
            new ActivityType { Id = 7, Name = "Martial Arts", ActivityCategoryId = 5, IsDefault = true },
            new ActivityType { Id = 8, Name = "Swimming", ActivityCategoryId = 6, IsDefault = true },
            new ActivityType { Id = 9, Name = "Cycling", ActivityCategoryId = 7, IsDefault = true }
        );

        // Standardfield for activities
        modelBuilder.Entity<ActivityField>().HasData(
            // Strength Training – repeatable
            new ActivityField { Id = 1, ActivityTypeId = 6, Name = "exercise", Label = "Exercise", FieldType = "Text", GroupName = "Exercise", SortOrder = 1 },
            new ActivityField { Id = 2, ActivityTypeId = 6, Name = "sets", Label = "Sets", FieldType = "Number", GroupName = "Exercise", SortOrder = 2 },
            new ActivityField { Id = 3, ActivityTypeId = 6, Name = "reps", Label = "Reps", FieldType = "Number", GroupName = "Exercise", SortOrder = 3 },
            new ActivityField { Id = 4, ActivityTypeId = 6, Name = "weight", Label = "Weight (kg)", FieldType = "Number", GroupName = "Exercise", SortOrder = 4 },

            // Running
            new ActivityField { Id = 5, ActivityTypeId = 4, Name = "distance", Label = "Distance (km)", FieldType = "Number", SortOrder = 1 },
            new ActivityField { Id = 6, ActivityTypeId = 4, Name = "duration", Label = "Duration (minutes)", FieldType = "Number", SortOrder = 2 },

            // Cycling
            new ActivityField { Id = 7, ActivityTypeId = 9, Name = "distance", Label = "Distance (km)", FieldType = "Number", SortOrder = 1 },
            new ActivityField { Id = 8, ActivityTypeId = 9, Name = "duration", Label = "Duration (minutes)", FieldType = "Number", SortOrder = 2 },

            // Swimming
            new ActivityField { Id = 9, ActivityTypeId = 8, Name = "distance", Label = "Distance (meters)", FieldType = "Number", SortOrder = 1 },
            new ActivityField { Id = 10, ActivityTypeId = 8, Name = "duration", FieldType = "Number", SortOrder = 2 },

            // Football
            new ActivityField { Id = 11, ActivityTypeId = 1, Name = "duration", Label = "Duration (minutes)", FieldType = "Number", SortOrder = 1 },
            new ActivityField { Id = 12, ActivityTypeId = 1, Name = "opponent", Label = "Opponent", FieldType = "Text", SortOrder = 2 },
            new ActivityField { Id = 13, ActivityTypeId = 1, Name = "result", Label = "Result", FieldType = "Text", SortOrder = 3 },

            // Basketball
            new ActivityField { Id = 14, ActivityTypeId = 2, Name = "duration", Label = "Duration (minutes)", FieldType = "Number", SortOrder = 1 },
            new ActivityField { Id = 15, ActivityTypeId = 2, Name = "points", Label = "Points scored", FieldType = "Number", SortOrder = 2 },

            // Tennis
            new ActivityField { Id = 16, ActivityTypeId = 3, Name = "duration", Label = "Duration (minutes)", FieldType = "Number", SortOrder = 1 },
            new ActivityField { Id = 17, ActivityTypeId = 3, Name = "opponent", Label = "Opponent", FieldType = "Text", SortOrder = 2 },

            // Calisthenics – repeatable exercises
            new ActivityField { Id = 18, ActivityTypeId = 5, Name = "exercise", Label = "Exercise", FieldType = "Text", GroupName = "Exercise", SortOrder = 1 },
            new ActivityField { Id = 19, ActivityTypeId = 5, Name = "sets", Label = "Sets", FieldType = "Number", GroupName = "Exercise", SortOrder = 2 },
            new ActivityField { Id = 20, ActivityTypeId = 5, Name = "reps", Label = "Reps", FieldType = "Number", GroupName = "Exercise", SortOrder = 3 },

            // Martial Arts
            new ActivityField { Id = 21, ActivityTypeId = 7, Name = "rounds", Label = "Rounds", FieldType = "Number", SortOrder = 1 },
            new ActivityField { Id = 22, ActivityTypeId = 7, Name = "duration", Label = "Duration (minutes)", FieldType = "Number", SortOrder = 2 }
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

        // ActivityFieldOverride -> ActivityField
        modelBuilder.Entity<ActivityFieldOverride>()
            .HasOne(o => o.ActivityField)
            .WithMany()
            .HasForeignKey(o => o.ActivityFieldId)
            .OnDelete(DeleteBehavior.Restrict);

        // ActivityFieldOverride -> ApplicationUser
        modelBuilder.Entity<ActivityFieldOverride>()
            .HasOne(o => o.User)
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // One override per user and standardfield
        modelBuilder.Entity<ActivityFieldOverride>()
            .HasIndex(o => new { o.UserId, o.ActivityFieldId })
            .IsUnique();

        // ActivityGroupNote -> WorkoutSession
        modelBuilder.Entity<ActivityGroupNote>()
            .HasOne(n => n.WorkoutSession)
            .WithMany()
            .HasForeignKey(n => n.WorkoutSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // One note per exercise group and workout session
        modelBuilder.Entity<ActivityGroupNote>()
            .HasIndex(n => new
            {
                n.WorkoutSessionId,
                n.GroupName,
                n.GroupIndex
            })
            .IsUnique();
    }
}
