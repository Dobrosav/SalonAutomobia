using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalanAutomobila.Models
{
    public class Korisnik
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Ime { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string KorisnickoIme { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Lozinka { get; set; } = string.Empty; // hashed password

        [Required]
        [StringLength(13)]
        public string JMBG { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Zarada { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<PoslovneInformacije> Prodaje { get; set; } = new List<PoslovneInformacije>();
    }
}
