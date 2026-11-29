using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class ShippersController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public ShippersController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.Shippers.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.Shippers
                .OrderBy(s => s.ShipperId)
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
            var shipper = await _context.Shippers.FirstOrDefaultAsync(s => s.ShipperId == id);
            if (shipper == null) return NotFound();
            return View(shipper);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CompanyName,Phone")] Shipper shipper)
        {
            if (!ModelState.IsValid) return View(shipper);
            _context.Add(shipper);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Shipper created successfully.";
            return RedirectToAction(nameof(Details), new { id = shipper.ShipperId });
        }

        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null) return NotFound();
            var shipper = await _context.Shippers.FindAsync(id);
            if (shipper == null) return NotFound();
            return View(shipper);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("ShipperId,CompanyName,Phone")] Shipper shipper)
        {
            if (id != shipper.ShipperId) return NotFound();
            if (!await _context.Shippers.AnyAsync(s => s.ShipperId == id)) return NotFound();
            if (!ModelState.IsValid) return View(shipper);
            _context.Update(shipper);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Shipper updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null) return NotFound();
            var shipper = await _context.Shippers.FirstOrDefaultAsync(s => s.ShipperId == id);
            if (shipper == null) return NotFound();
            return View(shipper);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var shipper = await _context.Shippers.FindAsync(id);
            if (shipper == null) return NotFound();
            if (await _context.Orders.AnyAsync(o => o.ShipVia == id))
            {
                TempData["Error"] = "The shipper cannot be deleted because it has related orders.";
                return RedirectToAction(nameof(Index));
            }
            _context.Shippers.Remove(shipper);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Shipper deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}