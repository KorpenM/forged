using Forged.Models.User;
using Forged.Models.Workout;

namespace Forged.Models.Activity;

public class ActivityType
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Koppling till kategori
    public int ActivityCategoryId { get; set; }
    public ActivityCategory? ActivityCategory { get; set; }

    // Standardaktivitet eller användarskapad aktivitet
    public bool IsDefault { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public ICollection<ActivityField> ActivityFields { get; set; }
        = new List<ActivityField>();

    public ICollection<WorkoutSession> WorkoutSessions { get; set; }
        = new List<WorkoutSession>();
}
