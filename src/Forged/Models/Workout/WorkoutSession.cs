using Forged.Models.Activity;
using Forged.Models.User;
using System.ComponentModel.DataAnnotations;

namespace Forged.Models.Workout;

public class WorkoutSession
{
    public int Id { get; set; }

    // Koppling till användaren
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required]
    public DateTime Date { get; set; } = DateTime.Today;

    // Koppling till aktivitetstyp

    public int ActivityTypeId { get; set; }

    public ActivityType? ActivityType { get; set; }

    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ActivityDetail> ActivityDetails { get; set; }
        = new List<ActivityDetail>();
}