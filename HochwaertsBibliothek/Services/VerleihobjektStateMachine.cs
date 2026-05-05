using HochwaertsBibliothek.Models;

namespace HochwaertsBibliothek.Services
{
    public class VerleihobjektStateMachine
    {
        public BuchStatus Status { get; private set; }

        public VerleihobjektStateMachine(BuchStatus initialStatus)
        {
            Status = initialStatus;
        }

        public void Ausleihen()
        {
            if (Status != BuchStatus.Ausleihbar)
                throw new InvalidOperationException("Das Buch kann nicht ausgeliehen werden.");

            Status = BuchStatus.Verliehen;
        }

        public void Zurueckgeben()
        {
            if (Status != BuchStatus.Verliehen)
                throw new InvalidOperationException("Nur 'verliehene' Bücher können zurückgegeben werden.");

            Status = BuchStatus.InPruefung;
        }

        public void PruefungBestanden()
        {
            if (Status != BuchStatus.InPruefung)
                throw new InvalidOperationException("Nur Bücher 'in Prüfung' können freigegeben werden.");

            Status = BuchStatus.Ausleihbar;
        }

        public void PruefungSchlecht()
        {
            if (Status != BuchStatus.InPruefung)
                throw new InvalidOperationException("Nur Bücher in Prüfung können als 'Verkaufbar' markiert werden.");

            Status = BuchStatus.Verkaufbar;
        }

        public void MarkiereAlsVerschollen()
        {
            if (Status != BuchStatus.Verliehen)
                throw new InvalidOperationException("Nur 'verliehene' Bücher können als verschollen markiert werden.");

            Status = BuchStatus.Verschollen;
        }

        public void Abschreiben()
        {
            if (Status != BuchStatus.Verschollen)
                throw new InvalidOperationException("Nur 'verschollene' Bücher können abgeschrieben werden.");
        }
    }

}
