using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalanAutomobila.Models
{
    public class PoslovneInformacije
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AutomobilId { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal CenaNabavke { get; set; }

        [Required]
        public DateTime DatumNabavke { get; set; }

        public bool Prodato { get; set; } = false;

        [Column(TypeName = "decimal(10,2)")]
        public decimal? CenaProdaje { get; set; }

        public DateTime? DatumProdaje { get; set; }

        public int? ProdavacId { get; set; }

        public int? KupacId { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        [ForeignKey("AutomobilId")]
        public virtual Automobil? Automobil { get; set; }

        [ForeignKey("ProdavacId")]
        public virtual Korisnik? Prodavac { get; set; }

        [ForeignKey("KupacId")]
        public virtual Kupac? Kupac { get; set; }
    }
}
