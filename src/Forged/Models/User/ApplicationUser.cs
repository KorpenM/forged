using Microsoft.AspNetCore.Identity;
using Forged.Models.Activity;
using Forged.Models.Workout;

namespace Forged.Models.User;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WorkoutSession> WorkoutSessions { get; set; }
        = new List<WorkoutSession>();

    public ICollection<ActivityCategory> ActivityCategories { get; set; }
        = new List<ActivityCategory>();

    public ICollection<ActivityType> ActivityTypes { get; set; }
        = new List<ActivityType>();
}
