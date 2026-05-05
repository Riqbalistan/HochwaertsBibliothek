namespace HochwaertsBibliothek.Models
{
    public class Buch
    {
        public int BuchId { get; set; }
        public string Titel { get; set; }
        public string Autor { get; set; }
        public int? Erscheinungsjahr { get; set; }   // nullable
        public string? ISBN { get; set; }            // nullable
        public string? Klappentext { get; set; }     // nullable
        public string? Inhalt { get; set; }          // nullable

        public ICollection<Verleihobjekt> Verleihobjekte { get; set; } = new List<Verleihobjekt>();
    }

}
