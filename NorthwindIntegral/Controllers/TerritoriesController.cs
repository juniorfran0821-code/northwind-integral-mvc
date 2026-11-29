using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class TerritoriesController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public TerritoriesController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.Territories.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.Territories
                .Include(t => t.Region)
                .OrderBy(t => t.TerritoryId)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;
            return View(items);
        }

        public async Task<IActionResult> Details(string? id)
        {
            if (id == null) return NotFound();
            var territory = await _context.Territories
                .Include(t => t.Region)
                .FirstOrDefaultAsync(t => t.TerritoryId == id);
            if (territory == null) return NotFound();
            return View(territory);
        }

        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TerritoryId,TerritoryDescription,RegionId")] Territory territory)
        {
            ModelState.Remove(nameof(Territory.Region));
            territory.TerritoryId = (territory.TerritoryId ?? string.Empty).Trim();
            if (territory.TerritoryId.Length > 0)
            {
                if (!Regex.IsMatch(territory.TerritoryId, "^[0-9]+$"))
                    ModelState.AddModelError(nameof(Territory.TerritoryId), "The territory ID must contain only digits.");
                else if (await _context.Territories.AnyAsync(t => t.TerritoryId == territory.TerritoryId))
                    ModelState.AddModelError(nameof(Territory.TerritoryId), "A territory with this ID already exists.");
            }
            await ValidateAsync(territory);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(territory.RegionId);
                return View(territory);
            }
            _context.Add(territory);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Territory created successfully.";
            return RedirectToAction(nameof(Details), new { id = territory.TerritoryId });
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();
            var territory = await _context.Territories.FindAsync(id);
            if (territory == null) return NotFound();
            await LoadListsAsync(territory.RegionId);
            return View(territory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("TerritoryId,TerritoryDescription,RegionId")] Territory territory)
        {
            if (id != territory.TerritoryId) return NotFound();
            if (!await _context.Territories.AnyAsync(t => t.TerritoryId == id)) return NotFound();
            ModelState.Remove(nameof(Territory.Region));
            await ValidateAsync(territory);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(territory.RegionId);
                return View(territory);
            }
            _context.Update(territory);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Territory updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();
            var territory = await _context.Territories
                .Include(t => t.Region)
                .FirstOrDefaultAsync(t => t.TerritoryId == id);
            if (territory == null) return NotFound();
            return View(territory);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var territory = await _context.Territories.FindAsync(id);
            if (territory == null) return NotFound();
            if (await _context.EmployeeTerritories.AnyAsync(et => et.TerritoryId == id))
            {
                TempData["Error"] = "The territory cannot be deleted because it is assigned to employees.";
                return RedirectToAction(nameof(Index));
            }
            _context.Territories.Remove(territory);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Territory deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateAsync(Territory territory)
        {
            if (!await _context.Regions.AnyAsync(r => r.RegionId == territory.RegionId))
                ModelState.AddModelError(nameof(Territory.RegionId), "Select a valid region.");
        }

        private async Task LoadListsAsync(short? regionId = null)
        {
            var regions = await _context.Regions.OrderBy(r => r.RegionDescription).ToListAsync();
            ViewData["RegionId"] = new SelectList(regions, "RegionId", "RegionDescription", regionId);
        }
    }
}