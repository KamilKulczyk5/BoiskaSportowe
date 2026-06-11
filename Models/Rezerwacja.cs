using System.ComponentModel.DataAnnotations;

namespace BoiskaSportowe.Models
{
    public class Rezerwacja
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Data")]
        public DateTime Data { get; set; }

        [Required]
        [Display(Name = "Godzina")]
        public string Godzina { get; set; } = string.Empty;

        public string? UserId { get; set; }

        public string? EmailUzytkownika { get; set; }

        [Required]
        [Display(Name = "Boisko")]
        public int BoiskoId { get; set; }

        public Boisko? Boisko { get; set; }

        public string Status { get; set; } = "Oczekująca";
    }
}