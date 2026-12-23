using System.Security.Claims;
using ECommerce.DataAccess.Context;
using ECommerce.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebUI.Areas.Management.Controllers;

public class OrderController : BaseController
{
    public OrderController(DataContext context) : base(context) { }

    public IActionResult Index(string? q)
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var currentUserId);
        var isSeller = User.IsInRole("Seller");

        var itemsQuery = _context.OrderItems
            .Include(oi => oi.Product)
                .ThenInclude(p => p!.User)
            .AsQueryable();

        if (isSeller)
        {
            itemsQuery = itemsQuery.Where(oi => oi.Product != null && oi.Product.SellerId == currentUserId);
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            itemsQuery = itemsQuery.Where(oi => oi.ProductName.Contains(q) || oi.OrderId.ToString().Contains(q));
            ViewBag.SearchTerm = q;
        }

        var orderItems = itemsQuery.ToList();
        var orderIds = orderItems.Select(oi => oi.OrderId).Distinct().ToList();

        var orders = _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderStatu)
            .Where(o => orderIds.Contains(o.Id))
            .OrderByDescending(o => o.CreatedAt)
            .ToList();

        var totalOrders = orders.Count;
        var totalRevenue = orderItems.Sum(x => x.ProductPrice * x.Quantity);
        var totalQuantity = orderItems.Sum(x => x.Quantity);
        var avgOrder = totalOrders > 0 ? (totalRevenue / totalOrders) : 0.0;

        ViewBag.OrderItems = orderItems;
        ViewBag.TotalOrders = totalOrders;
        ViewBag.TotalRevenue = totalRevenue;
        ViewBag.TotalQuantity = totalQuantity;
        ViewBag.AvgOrder = avgOrder;

        var couponUsage = _context.CouponUsages.ToList();

        var walletUsage = _context.WalletTransactions.ToList();

        ViewBag.couponUsage = couponUsage;
        ViewBag.walletUsage = walletUsage;

        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> ChangeStatus(int id)
    {
        if (!User.IsInRole("Seller") && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderStatu)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        var historiesCount = await _context.OrderStatuHistories
            .Where(h => h.OrderId == id)
            .CountAsync();
        ViewBag.CanRollback = historiesCount > 1;

        return PartialView("ChangeStatus", order);
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int orderId, int newStatusId)
    {
        if (!User.IsInRole("Seller") && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        if (User.IsInRole("Seller"))
        {
            if(newStatusId > 3 && newStatusId != 6)
            {
                return BadRequest();
            }
        }

        var order = await _context.Orders
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
        {
            return Json(new { 
                success = false, 
                message = "Sipariş bulunamadı." });
        }

        if (newStatusId == 6 && order.OrderStatuId != 6)
        {
            var orderItems = await _context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();

            foreach (var item in orderItems)
            {
                if (item.Product != null)
                {
                    item.Product.Stock += item.Quantity;
                }
            }

            var alreadyRefunded = await _context.WalletTransactions
                .AnyAsync(w => w.UserId == order.UserId 
                            && w.Amount > 0 
                            && (w.OrderId == order.Id || (w.Description != null && w.Description.Contains($"#{order.Id}"))));

            if (!alreadyRefunded)
            {
                var walletUsedTx = await _context.WalletTransactions
                    .FirstOrDefaultAsync(w => w.UserId == order.UserId 
                                        && w.Amount < 0 
                                        && (w.OrderId == order.Id || (w.Description != null && w.Description.Contains($"#{order.Id}"))));

                if (walletUsedTx != null && order.User != null)
                {
                    var refundAmount = Math.Abs(walletUsedTx.Amount);
                    order.User.Wallet += refundAmount;

                    _context.WalletTransactions.Add(new WalletTransactionEntity
                    {
                        UserId = order.UserId,
                        OrderId = order.Id,
                        Amount = refundAmount,
                        Description = $"#{order.Id} numaralı iptal edilen sipariş için bakiye iadesi.",
                    });
                }
            }

            var couponUsages = await _context.CouponUsages
                .Include(c => c.Coupon)
                .Where(c => c.OrderId == order.Id && c.UserId == order.UserId)
                .ToListAsync();

            if (couponUsages.Any())
            {
                foreach (var usage in couponUsages)
                {
                    if (usage.Coupon != null && usage.Coupon.Quantity.HasValue)
                    {
                        usage.Coupon.Quantity += 1;
                    }
                }
                _context.CouponUsages.RemoveRange(couponUsages);
            }
        }

        order.OrderStatuId = newStatusId;

        var existingHistory = await _context.OrderStatuHistories
            .FirstOrDefaultAsync(h => h.OrderId == order.Id && h.OrderStatuId == newStatusId);

        if (existingHistory != null)
        {
            existingHistory.CreatedAt = DateTime.Now;
        }
        else
        {
            _context.OrderStatuHistories.Add(new OrderStatuHistory
            {
                OrderId = order.Id,
                OrderStatuId = newStatusId,
            });
        }

        await _context.SaveChangesAsync();

        return Json(new { 
            success = true, 
            message = "Sipariş durumu başarıyla güncellendi." });
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderStatu)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        var items = await _context.OrderItems
            .Include(oi => oi.Product)
                .ThenInclude(p => p!.User)
            .Where(oi => oi.OrderId == id)
            .ToListAsync();

        var histories = await _context.OrderStatuHistories
            .Include(h => h.OrderStatu)
            .Where(h => h.OrderId == id)
            .OrderBy(h => h.CreatedAt)
            .ToListAsync();
        
        var couponUsage = await _context.CouponUsages
            .Where(a => a.OrderId == id)
            .ToListAsync();

        var walletUsage = await _context.WalletTransactions
            .Where(a => a.OrderId == id)
            .ToListAsync();

        ViewBag.Items = items;
        ViewBag.Histories = histories;
        ViewBag.couponUsage = couponUsage;
        ViewBag.walletUsage = walletUsage;

        return PartialView("Detail", order);
    }
}
