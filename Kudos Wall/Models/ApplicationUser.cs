using Microsoft.AspNetCore.Identity;

namespace Kudos_Wall.Models
{
public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Avatar { get; set; } = "https://media.istockphoto.com/id/1495088043/vector/user-profile-icon-avatar-or-person-icon-profile-picture-portrait-symbol-default-portrait.jpg?s=612x612&w=0&k=20&c=dhV2p1JwmloBTOaGAtaA3AW1KSnjsdMt7-U_3EZElZ0=";
    public ICollection<KudosSticker> GivenKudos { get; set; } = new List<KudosSticker>();
    public ICollection<KudosSticker> ReceivedKudos { get; set; } = new List<KudosSticker>();
    public ICollection<ReactionKudo> Reactions { get; set; } = new List<ReactionKudo>();
    
    }

}