using Microsoft.AspNetCore.Identity;

namespace Kudos_Wall.Models
{
public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Avatar { get; set; } = string.Empty;
}

}