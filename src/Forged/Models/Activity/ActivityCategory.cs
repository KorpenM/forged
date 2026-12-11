using Forged.Models.Activity;
using Forged.Models.User;

namespace Forged.Models.Activity;

public class ActivityCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsDefault { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public ICollection<ActivityType> ActivityTypes { get; set; }
        = new List<ActivityType>();
}
