using System.ComponentModel.DataAnnotations;

namespace SmucarskiKlubBlazor.Models;


public class SmucarVKlubu
{
    public int Id { get; set; }

    public int SmucarId { get; set; }

    public int KlubId { get; set; }
 
    public int OdLeta { get; set; }
 
    public int DoLeta { get; set; }

    public int Tekmovanja { get; set; }

    public Smucar? Smucar { get; set; }

    public Klub? Klub { get; set; }
}