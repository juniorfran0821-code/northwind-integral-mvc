using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class OrdersController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public OrdersController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.Orders.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .OrderBy(o => o.OrderId)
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
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null) return NotFound();
            return View(order);
        }

        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View(new Order { OrderDate = DateOnly.FromDateTime(DateTime.Today) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            await ValidateAsync(order);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(order.CustomerId, order.EmployeeId, order.ShipVia);
                return View(order);
            }
            _context.Add(order);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Order created successfully.";
            return RedirectToAction(nameof(Details), new { id = order.OrderId });
        }

        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null) return NotFound();
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();
            await LoadListsAsync(order.CustomerId, order.EmployeeId, order.ShipVia);
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (id != order.OrderId) return NotFound();
            if (!await _context.Orders.AnyAsync(o => o.OrderId == id)) return NotFound();
            await ValidateAsync(order);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(order.CustomerId, order.EmployeeId, order.ShipVia);
                return View(order);
            }
            _context.Update(order);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Order updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null) return NotFound();
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();
            if (await _context.OrderDetails.AnyAsync(d => d.OrderId == id))
            {
                TempData["Error"] = "The order cannot be deleted because it has order details.";
                return RedirectToAction(nameof(Index));
            }
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Order deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateAsync(Order order)
        {
            if (order.CustomerId != null && !await _context.Customers.AnyAsync(c => c.CustomerId == order.CustomerId))
                ModelState.AddModelError(nameof(Order.CustomerId), "Select a valid customer.");
            if (order.EmployeeId != null && !await _context.Employees.AnyAsync(e => e.EmployeeId == order.EmployeeId))
                ModelState.AddModelError(nameof(Order.EmployeeId), "Select a valid employee.");
            if (order.ShipVia != null && !await _context.Shippers.AnyAsync(s => s.ShipperId == order.ShipVia))
                ModelState.AddModelError(nameof(Order.ShipVia), "Select a valid shipper.");
            if (order.Freight < 0)
                ModelState.AddModelError(nameof(Order.Freight), "The freight cannot be negative.");
            if (order.OrderDate != null && order.RequiredDate < order.OrderDate)
                ModelState.AddModelError(nameof(Order.RequiredDate), "The required date cannot be earlier than the order date.");
            if (order.OrderDate != null && order.ShippedDate < order.OrderDate)
                ModelState.AddModelError(nameof(Order.ShippedDate), "The shipped date cannot be earlier than the order date.");
        }

        private async Task LoadListsAsync(string? customerId = null, short? employeeId = null, short? shipVia = null)
        {
            var customers = await _context.Customers.OrderBy(c => c.CompanyName).ToListAsync();
            var employees = await _context.Employees
                .OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, FullName = e.LastName + ", " + e.FirstName })
                .ToListAsync();
            var shippers = await _context.Shippers.OrderBy(s => s.CompanyName).ToListAsync();
            ViewData["CustomerId"] = new SelectList(customers, "CustomerId", "CompanyName", customerId);
            ViewData["EmployeeId"] = new SelectList(employees, "EmployeeId", "FullName", employeeId);
            ViewData["ShipVia"] = new SelectList(shippers, "ShipperId", "CompanyName", shipVia);
        }
    }
}