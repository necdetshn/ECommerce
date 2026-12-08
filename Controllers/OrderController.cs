using System.Security.Claims;
using dotnet_Eticaret.Areas.Admin.Models;
using dotnet_Eticaret.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_Eticaret.Controllers;

public class OrderController : BaseController
{
    public OrderController(DataContext context) : base(context) { }

    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            var orders = _context.Orders
                .Include(s => s.OrderStatu)
                .Include(s => s.PaymentMethod)
                .Where(o => o.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            ViewBag.OrderItems = _context.OrderItems
                .Include(p => p.Product)
                    .ThenInclude(u => u!.User)
                .Include(p => p.Order)
                .Where(o => userId == o.Order!.UserId)
                .ToList();

            ViewBag.OrderStatuHistory = _context.OrderStatuHistories
                .Include(h => h.OrderStatu)
                .Where(h => h.Order != null && h.Order.UserId == userId)
                .ToList();

            ViewBag.WalletUsed = _context.WalletTransactions
                .Where(w => w.UserId == userId && w.OrderId != null)
                .ToList();

            ViewBag.CouponUsage = _context.CouponUsages
                .Where(c => c.UserId == userId)
                .ToList();
            return View(orders);
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> OrderCancel(int orderId)
    {
        if (User.Identity?.IsAuthenticated != true || !int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Json(new { success = false, message = "Lütfen önce giriş yapın." });
        }

        var order = await _context.Orders
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order == null)
        {
            return Json(new { success = false, message = "Sipariş bulunamadı veya size ait değil." });
        }

        if (order.OrderStatuId == 5)
        {
            return Json(new { success = false, message = "Bu sipariş zaten iptal edilmiştir." });
        }

        try
        {
            var orderItems = await _context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == order.Id)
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

            decimal refundAmount = 0;

            if (!alreadyRefunded)
            {
                var walletUsedTx = await _context.WalletTransactions
                    .FirstOrDefaultAsync(w => w.UserId == order.UserId 
                                        && w.Amount < 0 
                                        && (w.OrderId == order.Id || (w.Description != null && w.Description.Contains($"#{order.Id}"))));

                if (walletUsedTx != null)
                {
                    refundAmount = walletUsedTx.Amount*-1;
                    var user = order.User ?? await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                    if (user != null)
                    {
                        user.Wallet += refundAmount;
                    }

                    _context.WalletTransactions.Add(new WalletTransaction
                    {
                        UserId = order.UserId,
                        OrderId = order.Id,
                        Amount = refundAmount,
                        Description = $"#{order.Id} numaralı iptal edilen sipariş iade.",
                    });
                }
            }

            order.OrderStatuId = 5;

            var existingHistory = await _context.OrderStatuHistories
                .FirstOrDefaultAsync(h => h.OrderId == order.Id && h.OrderStatuId == 5);

            if (existingHistory != null)
            {
                existingHistory.CreatedAt = DateTime.Now;
            }
            else
            {
                _context.OrderStatuHistories.Add(new OrderStatuHistory
                {
                    OrderId = order.Id,
                    OrderStatuId = 5,
                });
            }

            var couponUsages = await _context.CouponUsages
                .Include(c => c.Coupon)
                .Where(c => c.OrderId == order.Id && c.UserId == userId)
                .ToListAsync();

            if (couponUsages.Any())
            {
                foreach (var usage in couponUsages)
                {
                    if (usage.Coupon != null)
                    {
                        usage.Coupon.Quantity += 1;
                    }
                }
                _context.CouponUsages.RemoveRange(couponUsages);
            }

            await _context.SaveChangesAsync();

            var message = refundAmount > 0
                ? $"Siparişiniz başarıyla iptal edildi. Kullanılan {refundAmount:N2} TL bakiye cüzdanınıza iade edildi."
                : "Siparişiniz başarıyla iptal edildi.";

            return Json(new { success = true, message = message });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Sipariş iptal edilirken bir hata oluştu: " + ex.Message });
        }
    }
}
