using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BoiskaSportowe.Data;

namespace BoiskaSportowe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            ViewBag.LiczbaBoisk = _context.Boiska.Count();

            ViewBag.LiczbaRezerwacji =
                _context.Rezerwacje.Count();

            ViewBag.LiczbaZatwierdzonych =
                _context.Rezerwacje.Count(r => r.Status == "Zatwierdzona");

            ViewBag.LiczbaOczekujacych =
                _context.Rezerwacje.Count(r => r.Status == "Oczekująca");

            return View();
        }
    }
}