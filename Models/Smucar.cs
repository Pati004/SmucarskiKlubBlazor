using System.ComponentModel.DataAnnotations;

namespace SmucarskiKlubBlazor.Models
{
    public class Smucar
    {
        public int Id { get; set; }



        [Required(ErrorMessage = "Podatek obvezen")]
        public string Ime { get; set; } = string.Empty;
        [Required(ErrorMessage = "Podatek obvezen")]
        public string Priimek { get; set; } = string.Empty;
        [Required(ErrorMessage = "Podatek obvezen")]
        public int LetoRojstva { get; set; }
        [Required(ErrorMessage = "Podatek obvezen")]
        public string Drzava { get; set; } = string.Empty;
    }
}
