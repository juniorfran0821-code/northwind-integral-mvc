using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class EmployeeTerritoriesController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public EmployeeTerritoriesController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.EmployeeTerritories.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.EmployeeTerritories
                .Include(et => et.Employee)
                .Include(et => et.Territory)
                .OrderBy(et => et.EmployeeId)
                .ThenBy(et => et.TerritoryId)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;
            return View(items);
        }

        public async Task<IActionResult> Details(short? employeeId, string? territoryId)
        {
            if (employeeId == null || territoryId == null) return NotFound();
            var item = await FindWithRelationsAsync(employeeId.Value, territoryId);
            if (item == null) return NotFound();
            return View(item);
        }

        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,TerritoryId")] EmployeeTerritory employeeTerritory)
        {
            ModelState.Remove(nameof(EmployeeTerritory.Employee));
            ModelState.Remove(nameof(EmployeeTerritory.Territory));
            await ValidateAsync(employeeTerritory);
            if (await ExistsAsync(employeeTerritory.EmployeeId, employeeTerritory.TerritoryId))
                ModelState.AddModelError(string.Empty, "This employee already has the selected territory.");
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(employeeTerritory.EmployeeId, employeeTerritory.TerritoryId);
                return View(employeeTerritory);
            }
            _context.Add(employeeTerritory);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Territory assigned successfully.";
            return RedirectToAction(nameof(Details), new { employeeId = employeeTerritory.EmployeeId, territoryId = employeeTerritory.TerritoryId });
        }

        public async Task<IActionResult> Edit(short? employeeId, string? territoryId)
        {
            if (employeeId == null || territoryId == null) return NotFound();
            var item = await _context.EmployeeTerritories.FindAsync(employeeId, territoryId);
            if (item == null) return NotFound();
            ViewBag.OriginalEmployeeId = item.EmployeeId;
            ViewBag.OriginalTerritoryId = item.TerritoryId;
            await LoadListsAsync(item.EmployeeId, item.TerritoryId);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short originalEmployeeId, string originalTerritoryId, [Bind("EmployeeId,TerritoryId")] EmployeeTerritory employeeTerritory)
        {
            var original = await _context.EmployeeTerritories.FindAsync(originalEmployeeId, originalTerritoryId);
            if (original == null) return NotFound();
            ModelState.Remove(nameof(EmployeeTerritory.Employee));
            ModelState.Remove(nameof(EmployeeTerritory.Territory));
            await ValidateAsync(employeeTerritory);
            var changed = employeeTerritory.EmployeeId != originalEmployeeId || employeeTerritory.TerritoryId != originalTerritoryId;
            if (changed && await ExistsAsync(employeeTerritory.EmployeeId, employeeTerritory.TerritoryId))
                ModelState.AddModelError(string.Empty, "This employee already has the selected territory.");
            if (!ModelState.IsValid)
            {
                ViewBag.OriginalEmployeeId = originalEmployeeId;
                ViewBag.OriginalTerritoryId = originalTerritoryId;
                await LoadListsAsync(employeeTerritory.EmployeeId, employeeTerritory.TerritoryId);
                return View(employeeTerritory);
            }
            if (changed)
            {
                _context.EmployeeTerritories.Remove(original);
                _context.EmployeeTerritories.Add(employeeTerritory);
                await _context.SaveChangesAsync();
            }
            TempData["Success"] = "Assignment updated successfully.";
            return RedirectToAction(nameof(Details), new { employeeId = employeeTerritory.EmployeeId, territoryId = employeeTerritory.TerritoryId });
        }

        public async Task<IActionResult> Delete(short? employeeId, string? territoryId)
        {
            if (employeeId == null || territoryId == null) return NotFound();
            var item = await FindWithRelationsAsync(employeeId.Value, territoryId);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short employeeId, string territoryId)
        {
            var item = await _context.EmployeeTerritories.FindAsync(employeeId, territoryId);
            if (item == null) return NotFound();
            _context.EmployeeTerritories.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Assignment deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private Task<EmployeeTerritory?> FindWithRelationsAsync(short employeeId, string territoryId)
        {
            return _context.EmployeeTerritories
                .Include(et => et.Employee)
                .Include(et => et.Territory).ThenInclude(t => t.Region)
                .FirstOrDefaultAsync(et => et.EmployeeId == employeeId && et.TerritoryId == territoryId);
        }

        private Task<bool> ExistsAsync(short employeeId, string territoryId)
        {
            return _context.EmployeeTerritories.AnyAsync(et => et.EmployeeId == employeeId && et.TerritoryId == territoryId);
        }

        private async Task ValidateAsync(EmployeeTerritory employeeTerritory)
        {
            if (!await _context.Employees.AnyAsync(e => e.EmployeeId == employeeTerritory.EmployeeId))
                ModelState.AddModelError(nameof(EmployeeTerritory.EmployeeId), "Select a valid employee.");
            if (!await _context.Territories.AnyAsync(t => t.TerritoryId == employeeTerritory.TerritoryId))
                ModelState.AddModelError(nameof(EmployeeTerritory.TerritoryId), "Select a valid territory.");
        }

        private async Task LoadListsAsync(short? employeeId = null, string? territoryId = null)
        {
            var employees = await _context.Employees
                .OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, FullName = e.LastName + ", " + e.FirstName })
                .ToListAsync();
            var territories = await _context.Territories.OrderBy(t => t.TerritoryId).ToListAsync();
            ViewData["EmployeeId"] = new SelectList(employees, "EmployeeId", "FullName", employeeId);
            ViewData["TerritoryId"] = new SelectList(territories.Select(t => new { t.TerritoryId, Text = $"{t.TerritoryId} - {t.TerritoryDescription}" }), "TerritoryId", "Text", territoryId);
        }
    }
}