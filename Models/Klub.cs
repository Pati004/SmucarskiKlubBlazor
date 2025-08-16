using System.ComponentModel.DataAnnotations;

namespace SmucarskiKlubBlazor.Models
{
    public class Klub
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Podatek obvezen")]
        public string Ime { get; set; } = string.Empty;
        [Required(ErrorMessage = "Podatek obvezen")]
        public string Mesto { get; set; } = string.Empty;
        [Required(ErrorMessage = "Podatek obvezen")]
        public int SteviloSmucarjev { get; set; }
    }
}
