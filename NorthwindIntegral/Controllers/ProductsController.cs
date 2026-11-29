using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class ProductsController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public ProductsController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.Products.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .OrderBy(p => p.ProductId)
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
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null) return NotFound();
            return View(product);
        }

        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            await ValidateAsync(product);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(product.CategoryId, product.SupplierId);
                return View(product);
            }
            _context.Add(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Product created successfully.";
            return RedirectToAction(nameof(Details), new { id = product.ProductId });
        }

        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            await LoadListsAsync(product.CategoryId, product.SupplierId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            if (id != product.ProductId) return NotFound();
            if (!await _context.Products.AnyAsync(p => p.ProductId == id)) return NotFound();
            await ValidateAsync(product);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(product.CategoryId, product.SupplierId);
                return View(product);
            }
            _context.Update(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Product updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            if (await _context.OrderDetails.AnyAsync(d => d.ProductId == id))
            {
                TempData["Error"] = "The product cannot be deleted because it appears in order details.";
                return RedirectToAction(nameof(Index));
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Product deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateAsync(Product product)
        {
            if (product.CategoryId != null && !await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId))
                ModelState.AddModelError(nameof(Product.CategoryId), "Select a valid category.");
            if (product.SupplierId != null && !await _context.Suppliers.AnyAsync(s => s.SupplierId == product.SupplierId))
                ModelState.AddModelError(nameof(Product.SupplierId), "Select a valid supplier.");
            if (product.UnitPrice < 0)
                ModelState.AddModelError(nameof(Product.UnitPrice), "The unit price cannot be negative.");
            if (product.UnitsInStock < 0)
                ModelState.AddModelError(nameof(Product.UnitsInStock), "The units in stock cannot be negative.");
            if (product.UnitsOnOrder < 0)
                ModelState.AddModelError(nameof(Product.UnitsOnOrder), "The units on order cannot be negative.");
            if (product.ReorderLevel < 0)
                ModelState.AddModelError(nameof(Product.ReorderLevel), "The reorder level cannot be negative.");
        }

        private async Task LoadListsAsync(short? categoryId = null, short? supplierId = null)
        {
            var categories = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
            var suppliers = await _context.Suppliers.OrderBy(s => s.CompanyName).ToListAsync();
            ViewData["CategoryId"] = new SelectList(categories, "CategoryId", "CategoryName", categoryId);
            ViewData["SupplierId"] = new SelectList(suppliers, "SupplierId", "CompanyName", supplierId);
        }
    }
}