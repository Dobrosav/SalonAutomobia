using System.ComponentModel.DataAnnotations;

namespace SalanAutomobila.Models
{
    public class Kupac
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Ime { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string BrojLicneKarte { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<PoslovneInformacije> Kupovine { get; set; } = new List<PoslovneInformacije>();
    }
}
