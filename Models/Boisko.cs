using System.ComponentModel.DataAnnotations;

namespace BoiskaSportowe.Models
{
    public class Boisko
    {
        public int Id { get; set; }

        [Required]
        public string Nazwa { get; set; }

        public string Opis { get; set; }

        [Required]
        [Display(Name = "Cena za godzinę")]
        public decimal CenaZaGodzine { get; set; }

        public List<Rezerwacja>? Rezerwacje { get; set; }

        public string? ZdjecieUrl { get; set; }
    }
}