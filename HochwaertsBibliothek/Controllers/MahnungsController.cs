using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HochwaertsBibliothek.Data;
using HochwaertsBibliothek.Models;

namespace HochwaertsBibliothek.Controllers
{
    public class MahnungsController : Controller
    {
        private readonly HochwaertsDbContext _context;

        public MahnungsController(HochwaertsDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> ErstellenAutomatisch(int ausleiheId)
        {
            var ausleihe = await _context.Ausleihen
                .Include(a => a.Mahnungen)
                .Include(a => a.Verleihobjekt)
                .FirstOrDefaultAsync(a => a.AusleiheId == ausleiheId);

            if (ausleihe == null)
                return NotFound();

            //30-Tage-Regel
            var tageÜberfällig = (DateTime.Now - ausleihe.Ausleihdatum).TotalDays;

            if (ausleihe.Rueckgabedatum != null || tageÜberfällig < 30)
                return BadRequest("Für diese Ausleihe ist noch keine Mahnung fällig.");

            //nächste Mahnstufe bestimmen
            int neueStufe = ausleihe.Mahnungen.Any()
                ? ausleihe.Mahnungen.Max(m => m.Mahnstufe) + 1
                : 1;

            if (neueStufe > 3)
                return BadRequest("Es wurden bereits drei Mahnungen erstellt.");

            //Betrag 2,50 € pro Mahnstufe
            decimal betrag = neueStufe * 2.50m;

            var mahnung = new Mahnung
            {
                AusleiheId = ausleiheId,
                Mahnstufe = neueStufe,
                Betrag = betrag,
                Mahndatum = DateTime.Now
            };

            _context.Mahnungen.Add(mahnung);

            //3. Mahnung = Buch verschollen :'<
            if (neueStufe == 3 && ausleihe.Verleihobjekt != null)
            {
                ausleihe.Verleihobjekt.Status = BuchStatus.Verschollen;
                ausleihe.Verleihobjekt.VerschollenSeit = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "Ausleihs", new { id = ausleiheId });
        }

        // GET: Mahnungs
        public async Task<IActionResult> Index()
        {
            var hochwaertsDbContext = _context.Mahnungen.Include(m => m.Ausleihe);
            return View(await hochwaertsDbContext.ToListAsync());
        }

        // GET: Mahnungs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var mahnung = await _context.Mahnungen
                .Include(m => m.Ausleihe)
                .FirstOrDefaultAsync(m => m.MahnungId == id);

            if (mahnung == null)
                return NotFound();

            return View(mahnung);
        }

        // GET: Mahnungs/Create
        public IActionResult Create()
        {
            ViewData["AusleiheId"] = new SelectList(_context.Ausleihen, "AusleiheId", "AusleiheId");
            return View();
        }

        // POST: Mahnungs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MahnungId,AusleiheId,Betrag,Mahndatum,Mahnstufe")] Mahnung mahnung)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mahnung);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["AusleiheId"] = new SelectList(_context.Ausleihen, "AusleiheId", "AusleiheId", mahnung.AusleiheId);
            return View(mahnung);
        }

        // GET: Mahnungs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var mahnung = await _context.Mahnungen.FindAsync(id);
            if (mahnung == null)
                return NotFound();

            ViewData["AusleiheId"] = new SelectList(_context.Ausleihen, "AusleiheId", "AusleiheId", mahnung.AusleiheId);
            return View(mahnung);
        }

        // POST: Mahnungs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MahnungId,AusleiheId,Betrag,Mahndatum,Mahnstufe")] Mahnung mahnung)
        {
            if (id != mahnung.MahnungId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mahnung);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MahnungExists(mahnung.MahnungId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["AusleiheId"] = new SelectList(_context.Ausleihen, "AusleiheId", "AusleiheId", mahnung.AusleiheId);
            return View(mahnung);
        }

        // GET: Mahnungs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var mahnung = await _context.Mahnungen
                .Include(m => m.Ausleihe)
                .FirstOrDefaultAsync(m => m.MahnungId == id);

            if (mahnung == null)
                return NotFound();

            return View(mahnung);
        }

        // POST: Mahnungs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mahnung = await _context.Mahnungen.FindAsync(id);
            if (mahnung != null)
                _context.Mahnungen.Remove(mahnung);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MahnungExists(int id)
        {
            return _context.Mahnungen.Any(e => e.MahnungId == id);
        }
    }
}
