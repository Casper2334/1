using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetAppointmentMvc.Data;
using VetAppointmentMvc.Models;

namespace VetAppointmentMvc.Controllers
{
    public class PetsController : Controller
    {
        private readonly AppDbContext _context;

        public PetsController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.Pets.Include(p => p.Client).ToListAsync());

        public async Task<IActionResult> Create()
        {
            if (!await _context.Clients.AnyAsync())
            {
                TempData["Error"] = "Спочатку додайте власника!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = await _context.Clients.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Pet pet)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pet);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = await _context.Clients.ToListAsync();
            return View(pet);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _context.Pets.Include(p => p.Client).FirstOrDefaultAsync(p => p.Id == id);
            if (pet == null) return NotFound();
            return View(pet);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet != null)
            {
                _context.Pets.Remove(pet);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}