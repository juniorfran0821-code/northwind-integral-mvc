using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class CustomersController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public CustomersController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.Customers.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.Customers
                .OrderBy(c => c.CustomerId)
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
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            customer.CustomerId = (customer.CustomerId ?? string.Empty).Trim().ToUpperInvariant();
            if (customer.CustomerId.Length > 0)
            {
                if (!Regex.IsMatch(customer.CustomerId, "^[A-Z]{5}$"))
                    ModelState.AddModelError(nameof(Customer.CustomerId), "The customer ID must have exactly 5 letters.");
                else if (await _context.Customers.AnyAsync(c => c.CustomerId == customer.CustomerId))
                    ModelState.AddModelError(nameof(Customer.CustomerId), "A customer with this ID already exists.");
            }
            if (!ModelState.IsValid) return View(customer);
            _context.Add(customer);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Customer created successfully.";
            return RedirectToAction(nameof(Details), new { id = customer.CustomerId });
        }

        public async Task<IActionResult> Edit(string? id)
        {
            if (id == null) return NotFound();
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (id != customer.CustomerId) return NotFound();
            if (!await _context.Customers.AnyAsync(c => c.CustomerId == id)) return NotFound();
            if (!ModelState.IsValid) return View(customer);
            _context.Update(customer);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Customer updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Delete(string? id)
        {
            if (id == null) return NotFound();
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();
            if (await _context.Orders.AnyAsync(o => o.CustomerId == id))
            {
                TempData["Error"] = "The customer cannot be deleted because it has related orders.";
                return RedirectToAction(nameof(Index));
            }
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Customer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}