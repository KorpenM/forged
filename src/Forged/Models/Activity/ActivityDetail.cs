using Forged.Models.Workout;

namespace Forged.Models.Activity;

public class ActivityDetail
{
    public int Id { get; set; }
    public int GroupIndex { get; set; }

    public int WorkoutSessionId { get; set; }
    public WorkoutSession? WorkoutSession { get; set; }

    public int ActivityFieldId { get; set; }
    public ActivityField? ActivityField { get; set; }

    public string Value { get; set; } = string.Empty;
}