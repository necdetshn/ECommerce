using dotnet_Eticaret.Areas.Admin.Models;
using dotnet_Eticaret.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnet_Eticaret.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourierController : Controller
    {
        protected readonly DataContext _context;
        public CourierController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? q)
        {
            var orders = _context.Orders
                .Include(i => i.OrderStatu)
                .Include(o => o.User)
                .Where(x => x.OrderStatuId >= 3);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var search = q.Trim().ToLower();
                var matchingOrderIds = _context.OrderItems
                    .Where(oi => oi.ProductName.ToLower().Contains(search))
                    .Select(oi => oi.OrderId);

                orders = orders.Where(o =>
                    o.Id.ToString().Contains(search) ||
                    (o.User != null && (o.User.Name.ToLower().Contains(search) || o.User.Email.ToLower().Contains(search))) ||
                    matchingOrderIds.Contains(o.Id)
                );

                ViewBag.SearchTerm = q;
            }

            ViewBag.TotalOrders = _context.Orders.Where(x => x.OrderStatuId >= 3).Count();
            ViewBag.TotalOrderStatu4 = _context.Orders.Where(x => x.OrderStatuId == 3).Count();
            return View(orders.OrderByDescending(c => c.CreatedAt).ToList());
        }

        [HttpGet]
        public async Task<IActionResult> ChangeStatus(int id)
        {
            if (!User.IsInRole("Seller") && !User.IsInRole("Admin") && !User.IsInRole("Courier"))
            {
                return Forbid();
            }

            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderStatu)
                .Where(s => s.OrderStatuId >= 3)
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
            if (!User.IsInRole("Seller") && !User.IsInRole("Admin") && !User.IsInRole("Courier"))
            {
                return Forbid();
            } 

            if (newStatusId < 3)
            {
                return BadRequest();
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

            if (order.OrderStatuId == 5)
            {
                return Json(new { 
                    success = false, 
                    message = "Teslim edilmiş bir siparişin durumu kurye tarafından değiştirilemez veya iptal edilemez." 
                });
            }

            if (order.OrderStatuId == 6)
            {
                return Json(new { 
                    success = false, 
                    message = "İptal edilmiş bir siparişin durumu değiştirilemez." 
                });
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

                        _context.WalletTransactions.Add(new WalletTransaction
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

            ViewBag.Items = items;
            ViewBag.Histories = histories;

            return PartialView("Detail", order);
        }
    }
}