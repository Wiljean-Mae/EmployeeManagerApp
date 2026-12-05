using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EquipmentController> _logger;

        // Both services are supplied by dependency injection.
        public EquipmentController(ApplicationDbContext context, ILogger<EquipmentController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Equipment
        public async Task<IActionResult> Index()
        {
            var items = await _context.Equipment
                .AsNoTracking()
                .OrderBy(e => e.ItemName)
                .ToListAsync();

            return View(items);
        }

        // GET: /Equipment/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Equipment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ItemName,Category,Price")] Equipment equipment)
        {
            if (!ModelState.IsValid)
            {
                return View(equipment);
            }

            try
            {
                _context.Equipment.Add(equipment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Equipment created successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error creating equipment.");
                ModelState.AddModelError(string.Empty, "Unable to save. Please try again.");
                return View(equipment);
            }
        }

        // GET: /Equipment/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        // POST: /Equipment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ItemName,Category,Price")] Equipment equipment)
        {
            if (id != equipment.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(equipment);
            }

            var existing = await _context.Equipment.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.ItemName = equipment.ItemName;
            existing.Category = equipment.Category;
            existing.Price = equipment.Price;

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Equipment updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // The row changed or disappeared between reading and saving.
                if (!await EquipmentExistsAsync(id))
                {
                    return NotFound();
                }

                _logger.LogError(ex, "Concurrency error updating equipment {Id}.", id);
                ModelState.AddModelError(string.Empty, "The record was changed. Reload and try again.");
                return View(equipment);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error updating equipment {Id}.", id);
                ModelState.AddModelError(string.Empty, "Unable to save. Please try again.");
                return View(equipment);
            }
        }

        // GET: /Equipment/Delete/5  (shows the confirmation page only)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipment
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        // POST: /Equipment/Delete/5  (performs the deletion)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipment = await _context.Equipment.FindAsync(id);
            if (equipment == null)
            {
                return NotFound();
            }

            try
            {
                _context.Equipment.Remove(equipment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Equipment deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Error deleting equipment {Id}.", id);
                ModelState.AddModelError(string.Empty, "Unable to delete this record. Please try again.");
                return View(equipment);
            }
        }

        private Task<bool> EquipmentExistsAsync(int id)
        {
            return _context.Equipment.AnyAsync(e => e.Id == id);
        }
    }
}