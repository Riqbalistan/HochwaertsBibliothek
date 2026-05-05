using HochwaertsBibliothek.Data;
using HochwaertsBibliothek.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class HomeController : Controller
{
    private readonly HochwaertsDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(HochwaertsDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        // Wenn nicht eingeloggt → normale Startseite
        if (!User.Identity.IsAuthenticated)
            return View(null);

        // Benutzer laden
        var user = await _userManager.GetUserAsync(User);

        // Ausleihen laden, aber sicher
        var ausleihen = await _context.Ausleihen
            .Include(a => a.Verleihobjekt)
                .ThenInclude(v => v.Buch)
            .Where(a => a.UserId == user.Id && !a.IstAbgeschlossen)
            .ToListAsync();

        // Falls DB leer ist → leere Liste zurückgeben
        if (ausleihen == null)
            ausleihen = new List<Ausleihe>();

        return View(ausleihen);
    }

}
