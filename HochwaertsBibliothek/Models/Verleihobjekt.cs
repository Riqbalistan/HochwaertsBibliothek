namespace HochwaertsBibliothek.Models
{
    public class Verleihobjekt
    {
        public int VerleihobjektId { get; set; }

        public int BuchId { get; set; }
        public Buch? Buch { get; set; }

        public BuchStatus Status { get; set; } = BuchStatus.Ausleihbar;

        public Beschaedigungsgrad Beschaedigungsgrad{ get; set; }
        public DateTime? VerschollenSeit { get; set; }
        public ICollection<Ausleihe> Ausleihen { get; set; } = new List<Ausleihe>();
    }
}
