using Forged.Models.Workout;
using System.ComponentModel.DataAnnotations;

namespace Forged.Models.Activity;

public class ActivityGroupNote
{
    public int Id { get; set; }

    [Required]
    public int WorkoutSessionId { get; set; }

    public WorkoutSession? WorkoutSession { get; set; }

    [Required]
    [MaxLength(100)]
    public string GroupName { get; set; } = string.Empty;

    public int GroupIndex { get; set; }

    [MaxLength(2000)]
    public string Note { get; set; } = string.Empty;
}
