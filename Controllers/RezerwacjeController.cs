using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BoiskaSportowe.Data;
using BoiskaSportowe.Models;

namespace BoiskaSportowe.Controllers
{
    [Authorize]
    public class RezerwacjeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RezerwacjeController(ApplicationDbContext context)
        {
            _context = context;
        }

        private List<string> WszystkieGodziny()
        {
            return new List<string>
            {
                "08:00", "09:00", "10:00", "11:00", "12:00",
                "13:00", "14:00", "15:00", "16:00", "17:00",
                "18:00", "19:00", "20:00"
            };
        }

        private void PrzygotujListy()
        {
            ViewData["BoiskoId"] = new SelectList(_context.Boiska, "Id", "Nazwa");
            ViewBag.Godziny = WszystkieGodziny();
        }

        private bool CzyTerminZPrzeszlosci(Rezerwacja rezerwacja)
        {
            if (string.IsNullOrEmpty(rezerwacja.Godzina))
                return true;

            DateTime wybranyTermin = rezerwacja.Data.Date.Add(TimeSpan.Parse(rezerwacja.Godzina));

            return wybranyTermin <= DateTime.Now;
        }

        [HttpGet]
        public async Task<JsonResult> PobierzWolneGodziny(int boiskoId, DateTime data)
        {
            var teraz = DateTime.Now;

            var zajeteGodziny = await _context.Rezerwacje
                .Where(r => r.BoiskoId == boiskoId
                         && r.Data.Date == data.Date
                         && r.Status == "Zatwierdzona")
                .Select(r => r.Godzina)
                .ToListAsync();

            var wolneGodziny = WszystkieGodziny()
                .Except(zajeteGodziny)
                .Where(g =>
                {
                    var termin = data.Date.Add(TimeSpan.Parse(g));
                    return termin > teraz;
                })
                .ToList();

            return Json(wolneGodziny);
        }

        [HttpGet]
        public async Task<JsonResult> PobierzZdjecieBoiska(int boiskoId)
        {
            var boisko = await _context.Boiska
                .Where(b => b.Id == boiskoId)
                .Select(b => new
                {
                    zdjecieUrl = b.ZdjecieUrl,
                    nazwa = b.Nazwa
                })
                .FirstOrDefaultAsync();

            return Json(boisko);
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var query = _context.Rezerwacje
                .Include(r => r.Boisko)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                query = query.Where(r => r.UserId == userId);
            }

            var rezerwacje = await query
                .OrderBy(r => r.Data)
                .ThenBy(r => r.Godzina)
                .ToListAsync();

            return View(rezerwacje);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var rezerwacja = await _context.Rezerwacje
                .Include(r => r.Boisko)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rezerwacja == null) return NotFound();

            if (rezerwacja.UserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            return View(rezerwacja);
        }

        public IActionResult Create()
        {
            PrzygotujListy();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Data,Godzina,BoiskoId")] Rezerwacja rezerwacja)
        {
            rezerwacja.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            rezerwacja.EmailUzytkownika = User.Identity?.Name;
            rezerwacja.Status = "Oczekująca";

            ModelState.Remove("UserId");
            ModelState.Remove("EmailUzytkownika");
            ModelState.Remove("Status");
            ModelState.Remove("Boisko");

            if (CzyTerminZPrzeszlosci(rezerwacja))
            {
                ModelState.AddModelError("", "Nie można rezerwować terminów z przeszłości.");
            }

            if (ModelState.IsValid)
            {
                bool terminZajety = await _context.Rezerwacje.AnyAsync(r =>
                    r.Data.Date == rezerwacja.Data.Date &&
                    r.Godzina == rezerwacja.Godzina &&
                    r.BoiskoId == rezerwacja.BoiskoId &&
                    r.Status == "Zatwierdzona");

                if (terminZajety)
                {
                    ModelState.AddModelError("", "Ten termin jest już zatwierdzony i nie można go zarezerwować.");
                    PrzygotujListy();
                    return View(rezerwacja);
                }

                _context.Rezerwacje.Add(rezerwacja);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PrzygotujListy();
            return View(rezerwacja);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var rezerwacja = await _context.Rezerwacje.FindAsync(id);

            if (rezerwacja == null) return NotFound();

            if (rezerwacja.UserId != userId && !User.IsInRole("Admin"))
                return RedirectToAction(nameof(Index));

            if (rezerwacja.Status == "Zatwierdzona" && !User.IsInRole("Admin"))
                return RedirectToAction(nameof(Index));

            PrzygotujListy();
            return View(rezerwacja);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Data,Godzina,BoiskoId")] Rezerwacja rezerwacja)
        {
            if (id != rezerwacja.Id) return NotFound();

            var oldReservation = await _context.Rezerwacje
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (oldReservation == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (oldReservation.UserId != userId && !User.IsInRole("Admin"))
                return RedirectToAction(nameof(Index));

            if (oldReservation.Status == "Zatwierdzona" && !User.IsInRole("Admin"))
                return RedirectToAction(nameof(Index));

            rezerwacja.UserId = oldReservation.UserId;
            rezerwacja.EmailUzytkownika = oldReservation.EmailUzytkownika;
            rezerwacja.Status = oldReservation.Status;

            ModelState.Remove("UserId");
            ModelState.Remove("EmailUzytkownika");
            ModelState.Remove("Status");
            ModelState.Remove("Boisko");

            if (CzyTerminZPrzeszlosci(rezerwacja))
            {
                ModelState.AddModelError("", "Nie można ustawić terminu z przeszłości.");
            }

            if (ModelState.IsValid)
            {
                bool terminZajety = await _context.Rezerwacje.AnyAsync(r =>
                    r.Id != rezerwacja.Id &&
                    r.Data.Date == rezerwacja.Data.Date &&
                    r.Godzina == rezerwacja.Godzina &&
                    r.BoiskoId == rezerwacja.BoiskoId &&
                    r.Status == "Zatwierdzona");

                if (terminZajety)
                {
                    ModelState.AddModelError("", "Ten termin jest już zatwierdzony i nie można go zarezerwować.");
                    PrzygotujListy();
                    return View(rezerwacja);
                }

                _context.Rezerwacje.Update(rezerwacja);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PrzygotujListy();
            return View(rezerwacja);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var rezerwacja = await _context.Rezerwacje
                .Include(r => r.Boisko)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rezerwacja == null) return NotFound();

            if (rezerwacja.UserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            return View(rezerwacja);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rezerwacja = await _context.Rezerwacje.FindAsync(id);

            if (rezerwacja == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (rezerwacja.UserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            _context.Rezerwacje.Remove(rezerwacja);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Zatwierdz(int id)
        {
            var rezerwacja = await _context.Rezerwacje.FindAsync(id);

            if (rezerwacja == null) return NotFound();

            rezerwacja.Status = "Zatwierdzona";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Odrzuc(int id)
        {
            var rezerwacja = await _context.Rezerwacje.FindAsync(id);

            if (rezerwacja == null) return NotFound();

            rezerwacja.Status = "Odrzucona";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}