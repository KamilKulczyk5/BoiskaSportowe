using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BoiskaSportowe.Data;
using BoiskaSportowe.Models;

namespace BoiskaSportowe.Controllers
{
    [Authorize]
    public class BoiskaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BoiskaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Boiska.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var boisko = await _context.Boiska
                .FirstOrDefaultAsync(m => m.Id == id);

            if (boisko == null) return NotFound();

            return View(boisko);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,Nazwa,Opis,CenaZaGodzine,ZdjecieUrl")] Boisko boisko)
        {
            if (ModelState.IsValid)
            {
                _context.Boiska.Add(boisko);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(boisko);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var boisko = await _context.Boiska.FindAsync(id);

            if (boisko == null) return NotFound();

            return View(boisko);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nazwa,Opis,CenaZaGodzine,ZdjecieUrl")] Boisko boisko)
        {
            if (id != boisko.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Boiska.Update(boisko);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BoiskoExists(boisko.Id))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(boisko);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var boisko = await _context.Boiska
                .FirstOrDefaultAsync(m => m.Id == id);

            if (boisko == null) return NotFound();

            return View(boisko);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var boisko = await _context.Boiska.FindAsync(id);

            if (boisko != null)
            {
                _context.Boiska.Remove(boisko);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BoiskoExists(int id)
        {
            return _context.Boiska.Any(e => e.Id == id);
        }
    }
}