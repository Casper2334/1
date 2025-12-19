using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetAppointmentMvc.Data;
using VetAppointmentMvc.Models;

namespace VetAppointmentMvc.Controllers
{
    public class ClientsController : Controller
    {
        private readonly AppDbContext _context;

        public ClientsController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index() => View(await _context.Clients.Include(c => c.Pets).ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (ModelState.IsValid)
            {
                _context.Add(client);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(client);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = await _context.Clients.Include(c => c.Pets).FirstOrDefaultAsync(c => c.Id == id);
            if (client == null) return NotFound();

            if (client.Pets.Any())
            {
                TempData["Error"] = "Неможливо видалити власника, бо у нього є тварини.";
                return RedirectToAction(nameof(Index));
            }

            return View(client);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}