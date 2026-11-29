using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class UsStatesController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public UsStatesController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.UsStates.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.UsStates
                .OrderBy(s => s.StateId)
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
            var state = await _context.UsStates.FirstOrDefaultAsync(s => s.StateId == id);
            if (state == null) return NotFound();
            return View(state);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StateName,StateAbbr,StateRegion")] UsState usState)
        {
            Validate(usState);
            if (!ModelState.IsValid) return View(usState);
            _context.Add(usState);
            await _context.SaveChangesAsync();
            TempData["Success"] = "State created successfully.";
            return RedirectToAction(nameof(Details), new { id = usState.StateId });
        }

        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null) return NotFound();
            var state = await _context.UsStates.FindAsync(id);
            if (state == null) return NotFound();
            return View(state);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("StateId,StateName,StateAbbr,StateRegion")] UsState usState)
        {
            if (id != usState.StateId) return NotFound();
            if (!await _context.UsStates.AnyAsync(s => s.StateId == id)) return NotFound();
            Validate(usState);
            if (!ModelState.IsValid) return View(usState);
            _context.Update(usState);
            await _context.SaveChangesAsync();
            TempData["Success"] = "State updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null) return NotFound();
            var state = await _context.UsStates.FirstOrDefaultAsync(s => s.StateId == id);
            if (state == null) return NotFound();
            return View(state);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var state = await _context.UsStates.FindAsync(id);
            if (state == null) return NotFound();
            _context.UsStates.Remove(state);
            await _context.SaveChangesAsync();
            TempData["Success"] = "State deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private void Validate(UsState usState)
        {
            if (string.IsNullOrWhiteSpace(usState.StateName))
                ModelState.AddModelError(nameof(UsState.StateName), "The state name is required.");
            if (!string.IsNullOrEmpty(usState.StateAbbr) && !Regex.IsMatch(usState.StateAbbr, "^[A-Z]{2}$"))
                ModelState.AddModelError(nameof(UsState.StateAbbr), "The abbreviation must have 2 uppercase letters.");
        }
    }
}