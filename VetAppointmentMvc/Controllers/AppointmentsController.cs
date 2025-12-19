using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetAppointmentMvc.Data;
using VetAppointmentMvc.Models;

namespace VetAppointmentMvc.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly AppDbContext _context;

        public AppointmentsController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Pet)
                .ThenInclude(p => p.Client)
                .OrderBy(a => a.DateTime)
                .ToListAsync();
            return View(appointments);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Pets = await _context.Pets.Include(p => p.Client).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (appointment.DateTime < DateTime.Now)
                ModelState.AddModelError("DateTime", "Дата не може бути в минулому");

            var conflict = await _context.Appointments
                .AnyAsync(a => a.DateTime == appointment.DateTime);

            if (conflict)
                ModelState.AddModelError("DateTime", "Цей час вже зайнятий");

            if (ModelState.IsValid)
            {
                _context.Add(appointment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Pets = await _context.Pets.Include(p => p.Client).ToListAsync();
            return View(appointment);
        }
    }
}