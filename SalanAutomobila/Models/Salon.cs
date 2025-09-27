using System.ComponentModel.DataAnnotations;

namespace SalanAutomobila.Models
{
    public class Salon
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Naziv { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Adresa { get; set; } = string.Empty;

        [StringLength(20)]
        public string Telefon { get; set; } = string.Empty;

        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
    }
}
