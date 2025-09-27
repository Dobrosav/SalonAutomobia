using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalanAutomobila.Models
{
    public class Marka
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string DrzavaNastanka { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Model> Modeli { get; set; } = new List<Model>();
        public virtual ICollection<Automobil> Automobili { get; set; } = new List<Automobil>();
    }
}
