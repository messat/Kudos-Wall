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

        public int GiverId { get; set; }
        [ForeignKey(nameof(GiverId))]
        public Staff Giver { get; set; } = null!;


        public int ReceiverId { get; set; }
        [ForeignKey(nameof(ReceiverId))]
        public Staff Receiver { get; set;} = null!;


        public int CompanyIDValue { get; set; }
        [ForeignKey(nameof(CompanyIDValue))]
        public CompanyValue CompanyVal { get; set; } = null!;



        public ICollection<ReactionKudo> ReactionKudos { get; set; } = null!;


    }
}
