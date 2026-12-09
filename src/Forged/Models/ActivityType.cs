namespace Forged.Models;

public class ActivityType
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public string? UserId { get; set; }

    public ApplicationUser? User { get; set; }

    public ICollection<WorkoutSession> WorkoutSessions { get; set; }
        = new List<WorkoutSession>();
}