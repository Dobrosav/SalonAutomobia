using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalanAutomobila.Models
{
    public class Automobil
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string IdentifikacioniBroj { get; set; } = string.Empty;

        [Required]
        public int MarkaId { get; set; }

        [Required]
        public int ModelId { get; set; }

        [Required]
        [Range(1900, 2030)]
        public int Godiste { get; set; }

        [Required]
        [Range(1, 2000)]
        public int Snaga { get; set; } // u konjskim snagama

        [Required]
        public TipGoriva Pogon { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        [ForeignKey("MarkaId")]
        public virtual Marka? Marka { get; set; }

        [ForeignKey("ModelId")]
        public virtual Model? Model { get; set; }

        public virtual PoslovneInformacije? PoslovneInformacije { get; set; }
    }
}
