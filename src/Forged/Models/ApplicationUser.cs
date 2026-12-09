using Microsoft.AspNetCore.Identity;

namespace Forged.Models;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WorkoutSession> WorkoutSessions { get; set; }
        = new List<WorkoutSession>();
}