using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HochwaertsBibliothek.Data;
using HochwaertsBibliothek.Models;
using HochwaertsBibliothek.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace HochwaertsBibliothek.Controllers
{
    [Authorize]
    public class AusleihsController : Controller
    {
        private readonly HochwaertsDbContext _context;
        private readonly VerleihService _verleihService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AusleihsController(
            HochwaertsDbContext context,
            VerleihService verleihService,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _verleihService = verleihService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var ausleihen = await _context.Ausleihen
                .Include(a => a.Verleihobjekt)
                    .ThenInclude(v => v.Buch)
                .Include(a => a.User)
                .Include(a => a.Mahnungen)
                .ToListAsync();

            return View(ausleihen);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ausleihe = await _context.Ausleihen
                .Include(a => a.Verleihobjekt)
                    .ThenInclude(v => v.Buch)
                .Include(a => a.User)
                .Include(a => a.Mahnungen)
                .FirstOrDefaultAsync(m => m.AusleiheId == id);

            if (ausleihe == null) return NotFound();

            return View(ausleihe);
        }

        public async Task<IActionResult> Create()
        {
            var verleihobjekte = await _context.Verleihobjekte
                .Include(v => v.Buch)
                .Where(v => v.Status == BuchStatus.Ausleihbar)
                .OrderBy(v => v.Buch.Titel)
                .ToListAsync();

            ViewBag.VerleihobjektId = new SelectList(
                verleihobjekte.Select(v => new {
                    v.VerleihobjektId,
                    Anzeige = $"{v.Buch.Titel} – Exemplar {v.VerleihobjektId}"
                }),
                "VerleihobjektId",
                "Anzeige"
            );


            var model = new Ausleihe
            {
                Ausleihdatum = DateTime.Now,
                Faelligkeitsdatum = DateTime.Now.AddDays(30)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ausleihe ausleihe)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            ausleihe.UserId = user.Id;
            ausleihe.Ausleihdatum = DateTime.Now;
            ausleihe.Faelligkeitsdatum = DateTime.Now.AddDays(30);
            ausleihe.IstAbgeschlossen = false;

            var verleihobjekt = await _context.Verleihobjekte.FindAsync(ausleihe.VerleihobjektId);
            if (verleihobjekt == null)
                return NotFound();

            //WICHTIG: Status prüfen
            if (verleihobjekt.Status != BuchStatus.Ausleihbar)
            {
                ModelState.AddModelError("", "Dieses Buch kann nicht ausgeliehen werden, da es nicht ausleihbar ist.");
                return View(ausleihe);
            }

            //Status korrekt setzen
            verleihobjekt.Status = BuchStatus.Verliehen;

            _context.Add(ausleihe);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rueckgabe(int ausleiheId)
        {
            var ausleihe = await _context.Ausleihen
                .Include(a => a.Verleihobjekt)
                .FirstOrDefaultAsync(a => a.AusleiheId == ausleiheId);

            if (ausleihe == null)
                return NotFound();

            if (ausleihe.IstAbgeschlossen)
                return BadRequest("Diese Ausleihe wurde bereits zurückgegeben.");

            ausleihe.IstAbgeschlossen = true;
            ausleihe.Rueckgabedatum = DateTime.Now;

            // ⭐ Buch geht in Prüfung
            ausleihe.Verleihobjekt.Status = BuchStatus.InPruefung;

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> PruefungBestanden(int id)
        {
            var obj = await _context.Verleihobjekte.FindAsync(id);
            if (obj == null)
                return NotFound();

            if (obj.Status != BuchStatus.InPruefung)
                return BadRequest("Dieses Buch befindet sich nicht in der Prüfung.");

            obj.Status = BuchStatus.Ausleihbar;
            await _context.SaveChangesAsync();

            return RedirectToAction("InPruefung", "Verleihobjekts");
        }

        public async Task<IActionResult> PruefungSchlecht(int id)
        {
            var obj = await _context.Verleihobjekte.FindAsync(id);
            if (obj == null)
                return NotFound();

            if (obj.Status != BuchStatus.InPruefung)
                return BadRequest("Dieses Buch befindet sich nicht in der Prüfung.");

            obj.Status = BuchStatus.Verkaufbar;
            await _context.SaveChangesAsync();

            return RedirectToAction("InPruefung", "Verleihobjekts");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PruefungAbschliessen(int id, Beschaedigungsgrad grad)
        {
            var obj = await _context.Verleihobjekte.FindAsync(id);
            if (obj == null)
                return NotFound();

            obj.Beschaedigungsgrad = grad;

            if (grad == Beschaedigungsgrad.Unbrauchbar)
                obj.Status = BuchStatus.Verkaufbar;
            else
                obj.Status = BuchStatus.Ausleihbar;

            await _context.SaveChangesAsync();

            return RedirectToAction("InPruefung", "Verleihobjekts");
        }




    }
}
