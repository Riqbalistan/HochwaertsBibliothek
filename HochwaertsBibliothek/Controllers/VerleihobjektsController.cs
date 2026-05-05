using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HochwaertsBibliothek.Data;
using HochwaertsBibliothek.Models;

namespace HochwaertsBibliothek.Controllers
{
    public class VerleihobjektsController : Controller
    {
        private readonly HochwaertsDbContext _context;

        public VerleihobjektsController(HochwaertsDbContext context)
        {
            _context = context;
        }

        // GET: Verleihobjekts
        public async Task<IActionResult> Index()
        {
            var hochwaertsDbContext = _context.Verleihobjekte.Include(v => v.Buch);
            return View(await hochwaertsDbContext.ToListAsync());
        }

        // GET: Verleihobjekts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var verleihobjekt = await _context.Verleihobjekte
                .Include(v => v.Buch)
                .FirstOrDefaultAsync(m => m.VerleihobjektId == id);
            if (verleihobjekt == null)
            {
                return NotFound();
            }

            return View(verleihobjekt);
        }

        // GET: Verleihobjekts/Create
        public IActionResult Create()
        {
            ViewData["BuchId"] = new SelectList(_context.Buecher, "BuchId", "Titel");
            return View();
        }

        // POST: Verleihobjekts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VerleihobjektId,BuchId,Status,Beschaedigungsgrad,VerschollenSeit")] Verleihobjekt verleihobjekt)
        {
            if (ModelState.IsValid)
            {
                _context.Add(verleihobjekt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BuchId"] = new SelectList(_context.Buecher, "BuchId", "Titel", verleihobjekt.BuchId);
            return View(verleihobjekt);
        }

        // GET: Verleihobjekts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var verleihobjekt = await _context.Verleihobjekte.FindAsync(id);
            if (verleihobjekt == null)
            {
                return NotFound();
            }
            ViewData["BuchId"] = new SelectList(_context.Buecher, "BuchId", "Titel", verleihobjekt.BuchId);
            return View(verleihobjekt);
        }

        // POST: Verleihobjekts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VerleihobjektId,BuchId,Status,Beschaedigungsgrad,VerschollenSeit")] Verleihobjekt verleihobjekt)
        {
            if (id != verleihobjekt.VerleihobjektId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(verleihobjekt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VerleihobjektExists(verleihobjekt.VerleihobjektId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BuchId"] = new SelectList(_context.Buecher, "BuchId", "Titel", verleihobjekt.BuchId);
            return View(verleihobjekt);
        }

        // GET: Verleihobjekts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var verleihobjekt = await _context.Verleihobjekte
                .Include(v => v.Buch)
                .FirstOrDefaultAsync(m => m.VerleihobjektId == id);
            if (verleihobjekt == null)
            {
                return NotFound();
            }

            return View(verleihobjekt);
        }

        // POST: Verleihobjekts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var verleihobjekt = await _context.Verleihobjekte.FindAsync(id);
            if (verleihobjekt != null)
            {
                _context.Verleihobjekte.Remove(verleihobjekt);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VerleihobjektExists(int id)
        {
            return _context.Verleihobjekte.Any(e => e.VerleihobjektId == id);
        }
        public async Task<IActionResult> InPruefung()
        {
            var liste = await _context.Verleihobjekte
                .Include(v => v.Buch)
                .Where(v => v.Status == BuchStatus.InPruefung)
                .ToListAsync();

            return View(liste);
        }
        public async Task<IActionResult> DeleteOldVerschollene()
        {
            var grenze = DateTime.Now.AddYears(-1);

            var alte = await _context.Verleihobjekte
                .Where(v => v.Status == BuchStatus.Verschollen &&
                            v.VerschollenSeit < grenze)
                .ToListAsync();

            _context.Verleihobjekte.RemoveRange(alte);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }
}
