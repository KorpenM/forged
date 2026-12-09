
using System.ComponentModel.DataAnnotations;

namespace Forged.Models;

public enum ActivityType
{
    Gym,

    [Display(Name = "Home Workout")]
    HomeWorkout,

    Calisthenics,
    Running,
    Cycling,
    Yoga,

    [Display(Name = "Team Sport")]
    TeamSport,

    Tennis,
    Swimming,
    Other
}

public class WorkoutSession
{
    public int Id { get; set; }

    // Identity user relationship
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    [Required]
    public DateTime Date { get; set; } = DateTime.Today;

    public ActivityType? ActivityType { get; set; }

    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ActivityDetail> ActivityDetails { get; set; }
        = new List<ActivityDetail>();
}
