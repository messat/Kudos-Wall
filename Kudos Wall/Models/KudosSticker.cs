using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kudos_Wall.Models
{
    public class KudosSticker
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KudosId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Body { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public string GiverId { get; set; } = null!;
        [ForeignKey(nameof(GiverId))]
        public ApplicationUser Giver { get; set; } = null!;


        public string ReceiverId { get; set; } = null!;
        [ForeignKey(nameof(ReceiverId))]
        public ApplicationUser Receiver { get; set;} = null!;


        public int CompanyIDValue { get; set; }
        [ForeignKey(nameof(CompanyIDValue))]
        public CompanyValue CompanyVal { get; set; } = null!;



        public ICollection<ReactionKudo> ReactionKudos { get; set; } = null!;


    }
}
