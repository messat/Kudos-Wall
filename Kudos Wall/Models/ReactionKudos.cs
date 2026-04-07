using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kudos_Wall.Models
{
    public class ReactionKudo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReactionId { get; set; }


        public int KudosIdPost {  get; set; }
        [ForeignKey(nameof(KudosIdPost))]
        public KudosSticker Kudos { get; set; } = null!;


        public string StaffIdPostedOnKudos { get; set; } = null!;
        [ForeignKey(nameof(StaffIdPostedOnKudos))]
        public ApplicationUser Staff { get; set; } = null!;

        
        public int LikesCounter { get; set; }

    }
}
