using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class HomeController : Controller
    {
        private readonly NorthwindContext _context;

        public HomeController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            ViewBag.TotalSuppliers = await _context.Suppliers.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();
            ViewBag.TotalOrderDetails = await _context.OrderDetails.CountAsync();
            ViewBag.TotalCustomers = await _context.Customers.CountAsync();
            ViewBag.TotalShippers = await _context.Shippers.CountAsync();
            ViewBag.TotalEmployees = await _context.Employees.CountAsync();
            ViewBag.TotalEmployeeTerritories = await _context.EmployeeTerritories.CountAsync();
            ViewBag.TotalTerritories = await _context.Territories.CountAsync();
            ViewBag.TotalRegions = await _context.Regions.CountAsync();
            ViewBag.TotalUsStates = await _context.UsStates.CountAsync();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}