using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class SuppliersController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public SuppliersController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.Suppliers.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.Suppliers
                .OrderBy(s => s.SupplierId)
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
            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == id);
            if (supplier == null) return NotFound();
            return View(supplier);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax,Homepage")] Supplier supplier)
        {
            if (!ModelState.IsValid) return View(supplier);
            _context.Add(supplier);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Supplier created successfully.";
            return RedirectToAction(nameof(Details), new { id = supplier.SupplierId });
        }

        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null) return NotFound();
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound();
            return View(supplier);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("SupplierId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax,Homepage")] Supplier supplier)
        {
            if (id != supplier.SupplierId) return NotFound();
            if (!await _context.Suppliers.AnyAsync(s => s.SupplierId == id)) return NotFound();
            if (!ModelState.IsValid) return View(supplier);
            _context.Update(supplier);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Supplier updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null) return NotFound();
            var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.SupplierId == id);
            if (supplier == null) return NotFound();
            return View(supplier);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound();
            if (await _context.Products.AnyAsync(p => p.SupplierId == id))
            {
                TempData["Error"] = "The supplier cannot be deleted because it has related products.";
                return RedirectToAction(nameof(Index));
            }
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Supplier deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}