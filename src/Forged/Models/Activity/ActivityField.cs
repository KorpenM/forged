
using Forged.Models.User;

namespace Forged.Models.Activity;

public class ActivityField
{
    public int Id { get; set; }
    public string? GroupName { get; set; }

    // Koppling till aktivitet
    public int ActivityTypeId { get; set; }
    public ActivityType? ActivityType { get; set; }

    // Ägare: null innebär standardfält
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    // Fältets namn och etikett
    public string Name { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;

    // Text, Number, Duration, Date eller Boolean
    public string FieldType { get; set; } = "Text";

    public bool IsRequired { get; set; }

    public int SortOrder { get; set; }
}
