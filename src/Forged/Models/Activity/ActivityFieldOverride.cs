using Forged.Models.User;

namespace Forged.Models.Activity;

public class ActivityFieldOverride
{
    public int Id { get; set; }

    public int ActivityFieldId { get; set; }
    public ActivityField? ActivityField { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public string? Label { get; set; }
    public string? FieldType { get; set; }

    public bool? IsRequired { get; set; }
    public bool IsEnabled { get; set; } = true;
}
