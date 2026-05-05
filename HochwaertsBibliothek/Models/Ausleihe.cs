namespace HochwaertsBibliothek.Models
{
    public class Ausleihe
    {
        public int AusleiheId { get; set; }

        public int VerleihobjektId { get; set; }
        public Verleihobjekt? Verleihobjekt { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public DateTime Ausleihdatum { get; set; } = DateTime.Now;
        public DateTime Faelligkeitsdatum { get; set; }

        public DateTime? Rueckgabedatum { get; set; }
        public bool IstAbgeschlossen { get; set; }

        // Navigation
        public ICollection<Mahnung> Mahnungen { get; set; } = new List<Mahnung>();
    }

}