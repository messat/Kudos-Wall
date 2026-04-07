using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kudos_Wall.Models
{
    public class Staff
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StaffId { get; set; }

        [Required]
        [MinLength(2), MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required]
        [MinLength(3),MaxLength(100)]
        public string Role { get; set; } = "Apprentice";

        [Required]
        [MinLength(10), MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(5), MaxLength(50)]
        public string Username { get; set; } = null!;

        [MaxLength(50)]
        public string Password { get; set; } = "admin";

        public string Avatar { get; set; } = "https://media.istockphoto.com/id/1495088043/vector/user-profile-icon-avatar-or-person-icon-profile-picture-portrait-symbol-default-portrait.jpg?s=612x612&w=0&k=20&c=dhV2p1JwmloBTOaGAtaA3AW1KSnjsdMt7-U_3EZElZ0=";

        //public ICollection<KudosSticker> GivenKudos { get; set; } = null!;
        //public ICollection<KudosSticker> ReceivedKudos { get; set; } = null!;


        //public ICollection<ReactionKudo> Reactions { get; set; } = null!;

        


    }
}
