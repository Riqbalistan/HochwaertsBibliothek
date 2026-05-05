namespace HochwaertsBibliothek.Models
{
    public class Mahnung
    {
        public int MahnungId { get; set; }

        public int AusleiheId { get; set; }
        public Ausleihe? Ausleihe { get; set; }
        public decimal Betrag { get; set; }
        public DateTime Mahndatum { get; set; } = DateTime.Now;
        public int Mahnstufe { get; set; }
    }
}
