using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindIntegral.Data;
using NorthwindIntegral.Models;

namespace NorthwindIntegral.Controllers
{
    public class OrderDetailsController : Controller
    {
        private const int PageSize = 5;
        private readonly NorthwindContext _context;

        public OrderDetailsController(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var totalRecords = await _context.OrderDetails.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalRecords / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            var items = await _context.OrderDetails
                .Include(d => d.Product)
                .OrderBy(d => d.OrderId)
                .ThenBy(d => d.ProductId)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalRecords = totalRecords;
            return View(items);
        }

        public async Task<IActionResult> Details(short? orderId, short? productId)
        {
            if (orderId == null || productId == null) return NotFound();
            var detail = await FindWithRelationsAsync(orderId.Value, productId.Value);
            if (detail == null) return NotFound();
            return View(detail);
        }

        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View(new OrderDetail { Quantity = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
        {
            ModelState.Remove(nameof(OrderDetail.Order));
            ModelState.Remove(nameof(OrderDetail.Product));
            if (!await _context.Orders.AnyAsync(o => o.OrderId == orderDetail.OrderId))
                ModelState.AddModelError(nameof(OrderDetail.OrderId), "Select a valid order.");
            if (!await _context.Products.AnyAsync(p => p.ProductId == orderDetail.ProductId))
                ModelState.AddModelError(nameof(OrderDetail.ProductId), "Select a valid product.");
            if (await _context.OrderDetails.AnyAsync(d => d.OrderId == orderDetail.OrderId && d.ProductId == orderDetail.ProductId))
                ModelState.AddModelError(string.Empty, "This product is already registered in the selected order.");
            ValidateValues(orderDetail);
            if (!ModelState.IsValid)
            {
                await LoadListsAsync(orderDetail.OrderId, orderDetail.ProductId);
                return View(orderDetail);
            }
            _context.Add(orderDetail);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Order detail created successfully.";
            return RedirectToAction(nameof(Details), new { orderId = orderDetail.OrderId, productId = orderDetail.ProductId });
        }

        public async Task<IActionResult> Edit(short? orderId, short? productId)
        {
            if (orderId == null || productId == null) return NotFound();
            var detail = await _context.OrderDetails.FindAsync(orderId, productId);
            if (detail == null) return NotFound();
            await LoadNamesAsync(detail.OrderId, detail.ProductId);
            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("OrderId,ProductId,UnitPrice,Quantity,Discount")] OrderDetail orderDetail)
        {
            if (!await _context.OrderDetails.AnyAsync(d => d.OrderId == orderDetail.OrderId && d.ProductId == orderDetail.ProductId))
                return NotFound();
            ModelState.Remove(nameof(OrderDetail.Order));
            ModelState.Remove(nameof(OrderDetail.Product));
            ValidateValues(orderDetail);
            if (!ModelState.IsValid)
            {
                await LoadNamesAsync(orderDetail.OrderId, orderDetail.ProductId);
                return View(orderDetail);
            }
            _context.Update(orderDetail);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Order detail updated successfully.";
            return RedirectToAction(nameof(Details), new { orderId = orderDetail.OrderId, productId = orderDetail.ProductId });
        }

        public async Task<IActionResult> Delete(short? orderId, short? productId)
        {
            if (orderId == null || productId == null) return NotFound();
            var detail = await FindWithRelationsAsync(orderId.Value, productId.Value);
            if (detail == null) return NotFound();
            return View(detail);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short orderId, short productId)
        {
            var detail = await _context.OrderDetails.FindAsync(orderId, productId);
            if (detail == null) return NotFound();
            _context.OrderDetails.Remove(detail);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Order detail deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        private Task<OrderDetail?> FindWithRelationsAsync(short orderId, short productId)
        {
            return _context.OrderDetails
                .Include(d => d.Order).ThenInclude(o => o.Customer)
                .Include(d => d.Product)
                .FirstOrDefaultAsync(d => d.OrderId == orderId && d.ProductId == productId);
        }

        private void ValidateValues(OrderDetail orderDetail)
        {
            if (orderDetail.UnitPrice < 0)
                ModelState.AddModelError(nameof(OrderDetail.UnitPrice), "The unit price cannot be negative.");
            if (orderDetail.Quantity <= 0)
                ModelState.AddModelError(nameof(OrderDetail.Quantity), "The quantity must be greater than 0.");
            if (orderDetail.Discount < 0 || orderDetail.Discount > 1)
                ModelState.AddModelError(nameof(OrderDetail.Discount), "The discount must be between 0 and 1.");
        }

        private async Task LoadNamesAsync(short orderId, short productId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            var product = await _context.Products.FindAsync(productId);
            ViewBag.OrderText = $"#{orderId} - {order?.ShipName}";
            ViewBag.ProductName = product?.ProductName;
        }

        private async Task LoadListsAsync(short? orderId = null, short? productId = null)
        {
            var orders = await _context.Orders
                .OrderBy(o => o.OrderId)
                .Select(o => new { o.OrderId, o.ShipName })
                .ToListAsync();
            var products = await _context.Products.OrderBy(p => p.ProductName).ToListAsync();
            ViewData["OrderId"] = new SelectList(orders.Select(o => new { o.OrderId, Text = $"#{o.OrderId} - {o.ShipName}" }), "OrderId", "Text", orderId);
            ViewData["ProductId"] = new SelectList(products, "ProductId", "ProductName", productId);
        }
    }
}