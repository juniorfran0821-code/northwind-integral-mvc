using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class EmployeeTerritoriesController : Controller
    {
        private readonly NorthwindContext _context;

        public EmployeeTerritoriesController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: EmployeeTerritories
        public async Task<IActionResult> Index()
        {
            var northwindContext = _context.EmployeeTerritories.Include(e => e.Employee).Include(e => e.Territory);
            return View(await northwindContext.ToListAsync());
        }

        // GET: EmployeeTerritories/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employeeTerritory = await _context.EmployeeTerritories
                .Include(e => e.Employee)
                .Include(e => e.Territory)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employeeTerritory == null)
            {
                return NotFound();
            }

            return View(employeeTerritory);
        }

        // GET: EmployeeTerritories/Create
        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId");
            ViewData["TerritoryId"] = new SelectList(_context.Territories, "TerritoryId", "TerritoryId");
            return View();
        }

        // POST: EmployeeTerritories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeId,TerritoryId")] EmployeeTerritory employeeTerritory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employeeTerritory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", employeeTerritory.EmployeeId);
            ViewData["TerritoryId"] = new SelectList(_context.Territories, "TerritoryId", "TerritoryId", employeeTerritory.TerritoryId);
            return View(employeeTerritory);
        }

        // GET: EmployeeTerritories/Edit/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employeeTerritory = await _context.EmployeeTerritories.FindAsync(id);
            if (employeeTerritory == null)
            {
                return NotFound();
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", employeeTerritory.EmployeeId);
            ViewData["TerritoryId"] = new SelectList(_context.Territories, "TerritoryId", "TerritoryId", employeeTerritory.TerritoryId);
            return View(employeeTerritory);
        }

        // POST: EmployeeTerritories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("EmployeeId,TerritoryId")] EmployeeTerritory employeeTerritory)
        {
            if (id != employeeTerritory.EmployeeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employeeTerritory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeTerritoryExists(employeeTerritory.EmployeeId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", employeeTerritory.EmployeeId);
            ViewData["TerritoryId"] = new SelectList(_context.Territories, "TerritoryId", "TerritoryId", employeeTerritory.TerritoryId);
            return View(employeeTerritory);
        }

        // GET: EmployeeTerritories/Delete/5
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employeeTerritory = await _context.EmployeeTerritories
                .Include(e => e.Employee)
                .Include(e => e.Territory)
                .FirstOrDefaultAsync(m => m.EmployeeId == id);
            if (employeeTerritory == null)
            {
                return NotFound();
            }

            return View(employeeTerritory);
        }

        // POST: EmployeeTerritories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var employeeTerritory = await _context.EmployeeTerritories.FindAsync(id);
            if (employeeTerritory != null)
            {
                _context.EmployeeTerritories.Remove(employeeTerritory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeTerritoryExists(short id)
        {
            return _context.EmployeeTerritories.Any(e => e.EmployeeId == id);
        }
    }
}
