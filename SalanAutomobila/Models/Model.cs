using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalanAutomobila.Models
{
    public class Model
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [Required]
        public int MarkaId { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        [ForeignKey("MarkaId")]
        public virtual Marka? Marka { get; set; }

        public virtual ICollection<Automobil> Automobili { get; set; } = new List<Automobil>();
    }
}
