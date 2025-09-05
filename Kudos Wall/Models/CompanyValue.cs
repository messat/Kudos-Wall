using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kudos_Wall.Models
{
    public class CompanyValue
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CompanyValueId { get; set; }

        [Required]
        [MinLength(2), MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(10)]
        public string ColourKudosTag { get; set; } = "#FFFFFF";

        public ICollection<KudosSticker> StickerKudos { get; set; } = null!;
    }
}
