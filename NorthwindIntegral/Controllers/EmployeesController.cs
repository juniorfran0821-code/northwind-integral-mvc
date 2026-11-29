using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class EmployeesController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public EmployeesController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.Employees.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.Employees
                .Include(e => e.ReportsToNavigation)
                .OrderBy(e => e.EmployeeId)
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
            var employee = await _context.Employees
                .Include(e => e.ReportsToNavigation)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee employee)
        {
            await ValidateAsync(employee);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(employee.ReportsTo);
                return View(employee);
            }
            _context.Add(employee);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Employee created successfully.";
            return RedirectToAction(nameof(Details), new { id = employee.EmployeeId });
        }

        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null) return NotFound();
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            await LoadListsAsync(employee.ReportsTo, employee.EmployeeId);
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("EmployeeId,LastName,FirstName,Title,TitleOfCourtesy,BirthDate,HireDate,Address,City,Region,PostalCode,Country,HomePhone,Extension,Notes,ReportsTo,PhotoPath")] Employee employee)
        {
            if (id != employee.EmployeeId) return NotFound();
            if (!await _context.Employees.AnyAsync(e => e.EmployeeId == id)) return NotFound();
            await ValidateAsync(employee);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(employee.ReportsTo, employee.EmployeeId);
                return View(employee);
            }
            _context.Update(employee);
            _context.Entry(employee).Property(e => e.Photo).IsModified = false;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Employee updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null) return NotFound();
            var employee = await _context.Employees
                .Include(e => e.ReportsToNavigation)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
            if (employee == null) return NotFound();
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            var hasOrders = await _context.Orders.AnyAsync(o => o.EmployeeId == id);
            var hasTerritories = await _context.EmployeeTerritories.AnyAsync(t => t.EmployeeId == id);
            var hasSubordinates = await _context.Employees.AnyAsync(e => e.ReportsTo == id);
            if (hasOrders || hasTerritories || hasSubordinates)
            {
                TempData["Error"] = "The employee cannot be deleted because it has related orders, territories or subordinates.";
                return RedirectToAction(nameof(Index));
            }
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Employee deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidateAsync(Employee employee)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            if (employee.BirthDate > today)
                ModelState.AddModelError(nameof(Employee.BirthDate), "The birth date cannot be in the future.");
            if (employee.BirthDate != null && employee.HireDate != null && employee.HireDate <= employee.BirthDate)
                ModelState.AddModelError(nameof(Employee.HireDate), "The hire date must be after the birth date.");
            if (employee.ReportsTo != null)
            {
                if (employee.ReportsTo == employee.EmployeeId)
                    ModelState.AddModelError(nameof(Employee.ReportsTo), "An employee cannot report to himself.");
                else if (!await _context.Employees.AnyAsync(e => e.EmployeeId == employee.ReportsTo))
                    ModelState.AddModelError(nameof(Employee.ReportsTo), "Select a valid manager.");
            }
        }

        private async Task LoadListsAsync(short? reportsTo = null, short? excludeId = null)
        {
            var employees = await _context.Employees
                .Where(e => e.EmployeeId != excludeId)
                .OrderBy(e => e.LastName)
                .Select(e => new { e.EmployeeId, FullName = e.LastName + ", " + e.FirstName })
                .ToListAsync();
            ViewData["ReportsTo"] = new SelectList(employees, "EmployeeId", "FullName", reportsTo);
        }
    }
}