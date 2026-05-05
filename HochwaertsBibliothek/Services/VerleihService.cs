using HochwaertsBibliothek.Data;
using HochwaertsBibliothek.Models;
using Microsoft.EntityFrameworkCore;

namespace HochwaertsBibliothek.Services
{
    public class VerleihService
    {
        private readonly HochwaertsDbContext _context;

        public VerleihService(HochwaertsDbContext context)
        {
            _context = context;
        }
        private void AusleihenStatus(Verleihobjekt obj)
        {
            var sm = new VerleihobjektStateMachine(obj.Status);
            sm.Ausleihen();
            obj.Status = sm.Status;
        }

        private void ZurueckgebenStatus(Verleihobjekt obj)
        {
            var sm = new VerleihobjektStateMachine(obj.Status);
            sm.Zurueckgeben();
            obj.Status = sm.Status;
        }

        private void PruefungBestandenStatus(Verleihobjekt obj)
        {
            var sm = new VerleihobjektStateMachine(obj.Status);
            sm.PruefungBestanden();
            obj.Status = sm.Status;
        }

        private void PruefungSchlechtStatus(Verleihobjekt obj)
        {
            var sm = new VerleihobjektStateMachine(obj.Status);
            sm.PruefungSchlecht();
            obj.Status = sm.Status;
        }

        private void MarkiereAlsVerschollenStatus(Verleihobjekt obj)
        {
            var sm = new VerleihobjektStateMachine(obj.Status);
            sm.MarkiereAlsVerschollen();
            obj.Status = sm.Status;
        }

        private void AbschreibenStatus(Verleihobjekt obj)
        {
            var sm = new VerleihobjektStateMachine(obj.Status);
            sm.Abschreiben();
            obj.Status = sm.Status;
        }
        public async Task<Ausleihe> AusleihenAsync(int verleihobjektId, string userId)
        {
            var obj = await _context.Verleihobjekte.FindAsync(verleihobjektId);
            if (obj == null)
                throw new Exception("Verleihobjekt wurde nicht gefunden.");

            // Status ändern
            AusleihenStatus(obj);

            // Ausleihe anlegen
            var ausleihe = new Ausleihe
            {
                VerleihobjektId = verleihobjektId,
                UserId = userId,
                Ausleihdatum = DateTime.Now,
                Faelligkeitsdatum = DateTime.Now.AddDays(14),
                IstAbgeschlossen = false
            };

            _context.Ausleihen.Add(ausleihe);
            await _context.SaveChangesAsync();

            return ausleihe;
        }

        public async Task RueckgabeAsync(int ausleiheId)
        {
            var ausleihe = await _context.Ausleihen
                .Include(a => a.Verleihobjekt)
                .FirstOrDefaultAsync(a => a.AusleiheId == ausleiheId);

            if (ausleihe == null)
                throw new Exception("Ausleihe wurde nicht gefunden.");

            if (ausleihe.IstAbgeschlossen)
                throw new Exception("Diese Ausleihe ist bereits abgeschlossen.");

            // Status ändern
            ZurueckgebenStatus(ausleihe.Verleihobjekt);

            // Rückgabe eintragen
            ausleihe.Rueckgabedatum = DateTime.Now;
            ausleihe.IstAbgeschlossen = true;

            await _context.SaveChangesAsync();
        }

        public async Task PruefungBestandenAsync(int verleihobjektId)
        {
            var obj = await _context.Verleihobjekte.FindAsync(verleihobjektId);
            if (obj == null)
                throw new Exception("Verleihobjekt wurde nicht gefunden.");

            PruefungBestandenStatus(obj);
            await _context.SaveChangesAsync();
        }

        public async Task PruefungSchlechtAsync(int verleihobjektId)
        {
            var obj = await _context.Verleihobjekte.FindAsync(verleihobjektId);
            if (obj == null)
                throw new Exception("Verleihobjekt wurde nicht gefunden.");

            PruefungSchlechtStatus(obj);
            await _context.SaveChangesAsync();
        }


        public async Task MarkiereAlsVerschollenAsync(int verleihobjektId)
        {
            var obj = await _context.Verleihobjekte.FindAsync(verleihobjektId);
            if (obj == null)
                throw new Exception("Verleihobjekt wurde nicht gefunden.");

            MarkiereAlsVerschollenStatus(obj);
            await _context.SaveChangesAsync();
        }

        public async Task AbschreibenAsync(int verleihobjektId)
        {
            var obj = await _context.Verleihobjekte.FindAsync(verleihobjektId);
            if (obj == null)
                throw new Exception("Verleihobjekt wurde nicht gefunden.");

            AbschreibenStatus(obj);
            await _context.SaveChangesAsync();
        }

        // ---------------------------------------------------------
        // 6) MAHNUNGEN ERZEUGEN
        // ---------------------------------------------------------

        public async Task<List<Mahnung>> ErzeugeMahnungenAsync()
        {
            var heute = DateTime.Now;

            var ueberfaellige = await _context.Ausleihen
                .Include(a => a.Mahnungen)
                .Where(a => !a.IstAbgeschlossen && a.Faelligkeitsdatum < heute)
                .ToListAsync();

            var erzeugteMahnungen = new List<Mahnung>();

            foreach (var ausleihe in ueberfaellige)
            {
                // Prüfen, ob heute schon eine Mahnung erstellt wurde
                if (ausleihe.Mahnungen.Any(m => m.Mahndatum.Date == heute.Date))
                    continue;

                var mahnung = new Mahnung
                {
                    AusleiheId = ausleihe.AusleiheId,
                    Mahndatum = heute,
                    Betrag = BerechneMahnbetrag(ausleihe)
                };

                _context.Mahnungen.Add(mahnung);
                erzeugteMahnungen.Add(mahnung);
            }

            await _context.SaveChangesAsync();
            return erzeugteMahnungen;
        }

        private decimal BerechneMahnbetrag(Ausleihe ausleihe)
        {
            var tage = (DateTime.Now - ausleihe.Faelligkeitsdatum).Days;
            return Math.Max(0, tage * 0.50m);
        }
    }
}
