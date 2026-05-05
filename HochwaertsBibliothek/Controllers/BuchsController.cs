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
    public class BuchsController : Controller
    {
        private readonly HochwaertsDbContext _context;

        public BuchsController(HochwaertsDbContext context)
        {
            _context = context;
        }

        // GET: Buchs
        public async Task<IActionResult> Index()
        {
            return View(await _context.Buecher.ToListAsync());
        }

        // GET: Buchs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var buch = await _context.Buecher
                .FirstOrDefaultAsync(m => m.BuchId == id);
            if (buch == null)
            {
                return NotFound();
            }

            return View(buch);
        }

        // GET: Buchs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Buchs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BuchId,Titel,Autor,Erscheinungsjahr,ISBN,Klappentext,Inhalt")] Buch buch)
        {
            if (ModelState.IsValid)
            {
                _context.Add(buch);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(buch);
        }

        // GET: Buchs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var buch = await _context.Buecher.FindAsync(id);
            if (buch == null)
            {
                return NotFound();
            }
            return View(buch);
        }

        // POST: Buchs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BuchId,Titel,Autor,Erscheinungsjahr,ISBN,Klappentext,Inhalt")] Buch buch)
        {
            if (id != buch.BuchId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(buch);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BuchExists(buch.BuchId))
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
            return View(buch);
        }

        // GET: Buchs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var buch = await _context.Buecher
                .FirstOrDefaultAsync(m => m.BuchId == id);
            if (buch == null)
            {
                return NotFound();
            }

            return View(buch);
        }

        // POST: Buchs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var buch = await _context.Buecher.FindAsync(id);
            if (buch != null)
            {
                _context.Buecher.Remove(buch);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BuchExists(int id)
        {
            return _context.Buecher.Any(e => e.BuchId == id);
        }
    }
}
