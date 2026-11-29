using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class RegionsController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public RegionsController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.Regions.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.Regions
                .OrderBy(r => r.RegionId)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;
            return View(items);
        }

        public async Task<IActionResult> Details(short? id)
        {
            if (id == null) return NotFound();
            var region = await _context.Regions.FirstOrDefaultAsync(r => r.RegionId == id);
            if (region == null) return NotFound();
            return View(region);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RegionDescription")] Region region)
        {
            if (!ModelState.IsValid) return View(region);
            _context.Add(region);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Region created successfully.";
            return RedirectToAction(nameof(Details), new { id = region.RegionId });
        }

        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null) return NotFound();
            var region = await _context.Regions.FindAsync(id);
            if (region == null) return NotFound();
            return View(region);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("RegionId,RegionDescription")] Region region)
        {
            if (id != region.RegionId) return NotFound();
            if (!await _context.Regions.AnyAsync(r => r.RegionId == id)) return NotFound();
            if (!ModelState.IsValid) return View(region);
            _context.Update(region);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Region updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null) return NotFound();
            var region = await _context.Regions.FirstOrDefaultAsync(r => r.RegionId == id);
            if (region == null) return NotFound();
            return View(region);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var region = await _context.Regions.FindAsync(id);
            if (region == null) return NotFound();
            if (await _context.Territories.AnyAsync(t => t.RegionId == id))
            {
                TempData["Error"] = "The region cannot be deleted because it has related territories.";
                return RedirectToAction(nameof(Index));
            }
            _context.Regions.Remove(region);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Region deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}