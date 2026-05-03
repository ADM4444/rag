using Microsoft.AspNetCore.Identity;

namespace HogwartsAdminWeb.Models;

public class ApplicationUser : IdentityUser
{
    public Houses House { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
